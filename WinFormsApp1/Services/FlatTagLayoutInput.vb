Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>
''' Sprint 4.4A - Address Generation Architecture Refinement: the "Tag Tree
''' Builder" pipeline stage - wraps today's TIA import output (a flat,
''' already-ordered Tag list) as an IMemoryLayoutInput.
''' </summary>
''' <remarks>
''' This is the one place that knows TIA import currently produces a flat
''' sequence rather than a hierarchy - TagAddressGenerationService itself
''' does not.
'''
''' A flat sequence is sufficient here (not a simplification that
''' sacrifices correctness for STRUCT/UDT/array-of-STRUCT members):
''' TiaOpennessHost's existing member walk (TiaEngine.vb, unmodified)
''' already expands STRUCT/UDT and array-of-STRUCT/UDT members into a flat,
''' correctly-ordered sequence of leaf candidates before they ever reach
''' this adapter - one full pass through the element's fields per array
''' index, in declaration order. Because a STRUCT/UDT/Array container
''' consumes no memory of its own beyond its children (Sprint 4.2/4.2A/4.3's
''' own validation), feeding that already-flattened sequence to
''' MemoryLayoutCalculator as flat Primitive nodes reproduces exactly the
''' offsets a hierarchical ForStructure/ForArray tree would. No tree
''' reconstruction from TagName is attempted or needed.
'''
''' Sprint 4.4B - Production Array Detection: a SCALAR array (e.g.
''' "Array[1..22] of Byte") is different from the array-of-STRUCT/UDT case
''' above - TiaOpennessHost's walk does not expand it (no nested
''' &lt;Sections&gt; to recurse into, since Byte has no fields), so it still
''' arrives here as a single Tag whose DataType text names the whole array.
''' This class now recognizes that shape (ArrayDataTypeParser) and builds a
''' real MemoryLayoutNode.ForArray for it instead of a Primitive that could
''' never resolve - MemoryLayoutCalculator's WalkArray (unmodified since
''' Sprint 4.3/4.5A) already knows how to walk it correctly. Everything
''' else (struct/UDT-typed tags, plain primitives) is built exactly as
''' before.
''' </remarks>
Public Class FlatTagLayoutInput
    Implements IMemoryLayoutInput

    Public ReadOnly Property Nodes As IReadOnlyList(Of MemoryLayoutNode) Implements IMemoryLayoutInput.Nodes

    Public Sub New(tags As IReadOnlyList(Of Tag))

        Dim nodes As New List(Of MemoryLayoutNode)

        For Each tag As Tag In tags
            nodes.Add(BuildNode(tag))
        Next

        Me.Nodes = nodes

    End Sub

    ''' <summary>
    ''' One MemoryLayoutNode per Tag: a real MemoryLayoutNode.ForArray if
    ''' <paramref name="tag"/>'s DataType text declares a scalar array,
    ''' otherwise the same MemoryLayoutNode.ForPrimitive as always.
    ''' </summary>
    Private Shared Function BuildNode(tag As Tag) As MemoryLayoutNode

        Dim declaration As ArrayDataTypeParser.Declaration = ArrayDataTypeParser.TryParse(tag.DataType)

        If declaration Is Nothing Then
            Return MemoryLayoutNode.ForPrimitive(tag)
        End If

        ' The element template needs its OWN Tag (a real Tag object's
        ' DataType must stay exactly what TIA import reported - the whole
        ' array's declared text, e.g. "Array[1..22] of Byte" - never
        ' overwritten with just the element type, since TIAProjectService
        ' later reads this same Tag's DataType when adding it to
        ' TagRepository). This element Tag is purely an internal
        ' calculation detail - it is never added to the repository, never
        ' looked up by name, and never leaves this pipeline.
        Dim elementTag As New Tag With {
            .Id = Guid.NewGuid(),
            .Name = $"{tag.Name}[element]",
            .DataType = declaration.ElementType,
            .Address = String.Empty,
            .Group = tag.Group,
            .Enabled = tag.Enabled
        }

        Dim elementTemplate As MemoryLayoutNode = MemoryLayoutNode.ForPrimitive(elementTag)
        Dim arrayNode As MemoryLayoutNode = MemoryLayoutNode.ForArray(tag.Name, declaration.ElementCount, elementTemplate)

        ' Carries the real Tag on the Array node itself, purely so
        ' TagAddressGenerationService (Tag-keyed) can associate the array's
        ' base/first-element address back to the one real repository Tag -
        ' MemoryLayoutCalculator.WalkArray never reads MemoryLayoutNode.Tag
        ' for an Array node (only ElementCount/ElementTemplate), so this
        ' has no effect on calculation.
        arrayNode.Tag = tag

        Return arrayNode

    End Function

    ''' <summary>
    ''' Sprint 4.4B: recognizes Siemens' "Array[lower..upper] of ElementType"
    ''' declared-type text - case-insensitive, whitespace-insensitive
    ''' around the brackets/bounds/"of" keyword.
    ''' </summary>
    Private Class ArrayDataTypeParser

        Private Shared ReadOnly Pattern As New Regex(
            "^\s*ARRAY\s*\[\s*(-?\d+)\s*\.\.\s*(-?\d+)\s*\]\s*OF\s+(.+?)\s*$",
            RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.Compiled)

        Public Class Declaration
            Public ReadOnly Property LowerBound As Integer
            Public ReadOnly Property UpperBound As Integer
            Public ReadOnly Property ElementCount As Integer
            Public ReadOnly Property ElementType As String

            Public Sub New(lowerBound As Integer, upperBound As Integer, elementType As String)
                Me.LowerBound = lowerBound
                Me.UpperBound = upperBound
                Me.ElementCount = upperBound - lowerBound + 1
                Me.ElementType = elementType
            End Sub
        End Class

        ''' <summary>Nothing if <paramref name="dataTypeText"/> does not declare an array.</summary>
        Public Shared Function TryParse(dataTypeText As String) As Declaration

            If String.IsNullOrWhiteSpace(dataTypeText) Then Return Nothing

            Dim match As Match = Pattern.Match(dataTypeText)
            If Not match.Success Then Return Nothing

            Dim lowerBound As Integer
            Dim upperBound As Integer

            If Not Integer.TryParse(match.Groups(1).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, lowerBound) Then Return Nothing
            If Not Integer.TryParse(match.Groups(2).Value, NumberStyles.Integer, CultureInfo.InvariantCulture, upperBound) Then Return Nothing
            If upperBound < lowerBound Then Return Nothing

            Return New Declaration(lowerBound, upperBound, match.Groups(3).Value)

        End Function

    End Class

End Class
