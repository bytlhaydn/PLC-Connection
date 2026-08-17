#If DEBUG Then
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Xml.Linq

''' <summary>
''' Sprint 4.5 - Production Validation Against Real TIA Data Blocks:
''' validation-only infrastructure that reads a real TIA Portal Openness
''' export XML (WithDefaults) and builds the MemoryLayoutNode tree
''' MemoryLayoutCalculator.Calculate (unmodified) expects.
''' </summary>
''' <remarks>
''' This is a separate, independent reader written purely for offline
''' validation - it does not call, share code with, or modify
''' TiaEngine.vb's WalkExportedMembers/ExpandArrayOfStructMembers (the real
''' production import path), which cannot be exercised here since it
''' requires a live TIA Portal connection with the exact project open. Both
''' independently recognize the same real export shape (STRUCT/UDT members
''' carry one nested &lt;Sections&gt;&lt;Section Name="None"&gt;; declaration order
''' is preserved), which this project's own real db310_pc_haberlesme1
''' export confirms.
'''
''' Unlike today's live import (which only expands array-of-STRUCT/UDT, per
''' Sprint 4.4A's own documented gap), this parser builds a proper
''' MemoryLayoutNode.ForArray for EVERY array declaration it finds -
''' including arrays of a plain primitive (e.g. "Array[1..502] of Byte") -
''' because MemoryLayoutCalculator has fully supported array-of-primitive
''' since Sprint 4.3. This sprint validates the engine's real capability
''' against real data shapes; it is not a re-test of the live import
''' pipeline's own flattening limitation (already documented in Sprint
''' 4.4A).
'''
''' One real Siemens concept this parser deliberately does NOT attempt to
''' model: a "multi-instance FB call" member (e.g. ONAYLI_GECIS, an
''' instance of FB "ONAYLI_ISLEM_FB" embedded in db310's Static section).
''' Its nested &lt;Sections&gt; contains Input/Output/InOut/Static sections (an
''' FB's own interface), not a single "None" section describing plain
''' fields - a genuinely different Siemens layout concept than STRUCT/UDT/
''' ARRAY, which the Memory Layout Engine was never designed or asked to
''' model (BOOL/BYTE/WORD/INT/DWORD/DINT/REAL/LREAL/STRING primitives plus
''' STRUCT/UDT/ARRAY containers only). Per this sprint's "no new layout
''' rules" constraint, such members are excluded from the calculated tree
''' entirely and reported separately (RealDataBlockXmlParseResult.
''' ExcludedMembers) - never silently dropped, never guessed.
''' </remarks>
Public Class RealDataBlockXmlParser

    Private Shared ReadOnly InterfaceNs As XNamespace = "http://www.siemens.com/automation/Openness/SW/Interface/v5"

    ' Same "Array[lower..upper] of ElementType" shape TiaEngine.vb's own
    ' TryParseArrayBounds recognizes in the same real export format - a
    ' separate, independent regex (this file calls no TiaEngine.vb code),
    ' written only to read this validation fixture.
    Private Shared ReadOnly ArrayDeclarationPattern As New Regex(
        "^Array\[(\d+)\.\.(\d+)\] of (.+)$",
        RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    ''' <summary>
    ''' Parses <paramref name="xmlPath"/> (a TIA Openness WithDefaults
    ''' export) into a Root MemoryLayoutNode covering the Input/Output/
    ''' InOut/Static sections, in that declared order. Temp is deliberately
    ''' skipped - an FB's Temp interface is local (L-stack) memory, never
    ''' part of the block's persistent DB image, so it has no PLC address
    ''' to calculate.
    ''' </summary>
    Public Shared Function Parse(xmlPath As String) As RealDataBlockXmlParseResult

        Dim doc As XDocument = XDocument.Load(xmlPath)

        ' The block's own declared interface is the one <Sections> element
        ' in the document that is not nested inside a <Member> - since XML
        ' document order always visits a parent before its descendants,
        ' that is always the first <Sections> found (matches TiaEngine.vb's
        ' own documented convention for this same export format - every
        ' other <Sections> anywhere else belongs to some <Member>'s own
        ' nested fields).
        Dim interfaceSections As XElement = doc.Descendants(InterfaceNs + "Sections").First()

        Dim excludedMembers As New List(Of ExcludedRealMember)
        Dim rootChildren As New List(Of MemoryLayoutNode)
        Dim hatNoTag As Tag = Nothing
        Dim istNoTag As Tag = Nothing

        For Each sectionName As String In {"Input", "Output", "InOut", "Static"}

            Dim sectionElement As XElement = interfaceSections.Elements(InterfaceNs + "Section").
                FirstOrDefault(Function(s) String.Equals(CStr(s.Attribute("Name")), sectionName, StringComparison.Ordinal))

            If sectionElement Is Nothing Then Continue For

            For Each memberElement As XElement In sectionElement.Elements(InterfaceNs + "Member")

                Dim node As MemoryLayoutNode = ParseMember(memberElement, excludedMembers)
                If node Is Nothing Then Continue For

                rootChildren.Add(node)

                ' Sprint 4.5's only independently-corroborated real address
                ' ground truth (see delivered report) - captured here by
                ' direct Tag reference, at the exact Root/Input depth they
                ' were actually observed at, specifically to avoid
                ' colliding with the unrelated same-named "HatNo" nested
                ' inside Koltuk_Bilgileri deeper in this same real DB.
                If String.Equals(sectionName, "Input", StringComparison.Ordinal) AndAlso node.NodeType = MemoryLayoutNodeType.Primitive Then
                    If String.Equals(node.Tag.Name, "HatNo", StringComparison.Ordinal) Then hatNoTag = node.Tag
                    If String.Equals(node.Tag.Name, "IstNo", StringComparison.Ordinal) Then istNoTag = node.Tag
                End If

            Next

        Next

        Dim root As MemoryLayoutNode = MemoryLayoutNode.ForRoot("db310_pc_haberlesme1", rootChildren)

        Return New RealDataBlockXmlParseResult(root, excludedMembers, hatNoTag, istNoTag)

    End Function

    Private Shared Function ParseMember(memberElement As XElement, excludedMembers As List(Of ExcludedRealMember)) As MemoryLayoutNode

        Dim name As String = memberElement.Attribute("Name").Value
        Dim rawDataType As String = memberElement.Attribute("Datatype").Value
        Dim isUdtReference As Boolean = rawDataType.StartsWith("""", StringComparison.Ordinal)
        Dim dataType As String = rawDataType.Trim(""""c)

        Dim arrayDeclaration = TryParseArrayDeclaration(dataType)

        ' This real export uses two different shapes for a STRUCT/UDT-typed
        ' member's fields, confirmed by direct inspection of this exact
        ' file: a quoted UDT reference (e.g. "Udt_PC_Panel") wraps its
        ' fields in <Sections><Section Name="None">...</Section></Sections>,
        ' while a generic Datatype="Struct" member (e.g. Aktif_Sıkıcı_No,
        ' Desoutter) instead lists its fields as direct <Member> children
        ' with no <Sections> wrapper at all. No member in this file uses
        ' both shapes at once. Both are handled the same way once found -
        ' MemoryLayoutCalculator does not distinguish them either (STRUCT
        ' and UDT are walked identically since Sprint 4.2).
        Dim directChildMembers As List(Of XElement) = memberElement.Elements(InterfaceNs + "Member").ToList()
        Dim sectionsElement As XElement = memberElement.Element(InterfaceNs + "Sections")

        Dim fieldElements As IEnumerable(Of XElement) = Nothing

        If directChildMembers.Count > 0 Then

            fieldElements = directChildMembers

        ElseIf sectionsElement IsNot Nothing Then

            Dim childSections As List(Of XElement) = sectionsElement.Elements(InterfaceNs + "Section").ToList()
            Dim isMultiInstanceFbCall As Boolean = childSections.Any(Function(s) Not String.Equals(CStr(s.Attribute("Name")), "None", StringComparison.Ordinal))

            If isMultiInstanceFbCall Then
                excludedMembers.Add(New ExcludedRealMember(name, dataType, "Multi-instance FB call interface (Input/Output/InOut/Static) - a different Siemens concept than STRUCT/UDT/ARRAY, out of the Memory Layout Engine's validated scope."))
                Return Nothing
            End If

            fieldElements = childSections.Single().Elements(InterfaceNs + "Member")

        End If

        If fieldElements Is Nothing Then

            ' A scalar array (e.g. "Array[1..502] of Byte") has neither
            ' shape above - its element type is a plain primitive text, not
            ' a UDT/STRUCT to recurse into.
            If arrayDeclaration.HasValue Then
                Dim elementTemplate As MemoryLayoutNode = MemoryLayoutNode.ForPrimitive(NewTag($"{name}[element]", arrayDeclaration.Value.ElementType))
                Return MemoryLayoutNode.ForArray(name, arrayDeclaration.Value.ElementCount, elementTemplate)
            End If

            Return MemoryLayoutNode.ForPrimitive(NewTag(name, dataType))

        End If

        Dim children As New List(Of MemoryLayoutNode)

        For Each childElement As XElement In fieldElements
            Dim child As MemoryLayoutNode = ParseMember(childElement, excludedMembers)
            If child IsNot Nothing Then children.Add(child)
        Next

        Dim structureNode As MemoryLayoutNode = If(isUdtReference,
            MemoryLayoutNode.ForUdt(name, children),
            MemoryLayoutNode.ForStructure(name, children))

        If arrayDeclaration.HasValue Then
            Return MemoryLayoutNode.ForArray(name, arrayDeclaration.Value.ElementCount, structureNode)
        End If

        Return structureNode

    End Function

    Private Shared Function TryParseArrayDeclaration(dataType As String) As (ElementCount As Integer, ElementType As String)?

        Dim match As Match = ArrayDeclarationPattern.Match(dataType)
        If Not match.Success Then Return Nothing

        Dim lower As Integer = Integer.Parse(match.Groups(1).Value, CultureInfo.InvariantCulture)
        Dim upper As Integer = Integer.Parse(match.Groups(2).Value, CultureInfo.InvariantCulture)

        Return (upper - lower + 1, match.Groups(3).Value.Trim(""""c))

    End Function

    Private Shared Function NewTag(name As String, dataType As String) As Tag
        Return New Tag With {.Id = Guid.NewGuid(), .Name = name, .DataType = dataType, .Address = String.Empty, .Group = "db310_pc_haberlesme1", .Enabled = True}
    End Function

End Class

''' <summary>A top-level member RealDataBlockXmlParser could not map onto STRUCT/UDT/ARRAY and excluded from the calculated tree, with why.</summary>
Public Class ExcludedRealMember

    Public ReadOnly Property Name As String
    Public ReadOnly Property DataType As String
    Public ReadOnly Property Reason As String

    Public Sub New(name As String, dataType As String, reason As String)
        Me.Name = name
        Me.DataType = dataType
        Me.Reason = reason
    End Sub

End Class

''' <summary>RealDataBlockXmlParser.Parse's result: the calculable tree, what was excluded, and (when found at their real Root/Input position) the two independently-corroborated ground-truth Tag references.</summary>
Public Class RealDataBlockXmlParseResult

    Public ReadOnly Property Root As MemoryLayoutNode
    Public ReadOnly Property ExcludedMembers As IReadOnlyList(Of ExcludedRealMember)
    Public ReadOnly Property HatNoTag As Tag
    Public ReadOnly Property IstNoTag As Tag

    Public Sub New(root As MemoryLayoutNode, excludedMembers As IReadOnlyList(Of ExcludedRealMember), hatNoTag As Tag, istNoTag As Tag)
        Me.Root = root
        Me.ExcludedMembers = excludedMembers
        Me.HatNoTag = hatNoTag
        Me.IstNoTag = istNoTag
    End Sub

End Class
#End If
