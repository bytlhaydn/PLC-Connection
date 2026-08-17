Imports System.Globalization
Imports System.Text.RegularExpressions

''' <summary>
''' Distinguishes an S7.Net exception caused by the PLC actually replying
''' with an application-level error (the socket is fine; the requested
''' item was rejected) from a genuine communication failure (timeout,
''' socket reset, no reply at all).
''' </summary>
''' <remarks>
''' Root cause (confirmed against this application's own real connection
''' logs): S7.Net's "Received N bytes: '&lt;hex&gt;', expected M bytes."
''' message fires whenever the reply is shorter than a successful read
''' would produce - including when the PLC returns a complete, well-formed
''' S7COMM error acknowledgement instead of data. That acknowledgement
''' always starts with Protocol ID 0x32 followed by ROSCTR 0x02 ("Ack",
''' reserved for an error-only reply with no data) - a byte pattern a
''' genuinely truncated/corrupted network read would not reliably produce.
''' Seeing exactly this pattern is proof the PLC received the request and
''' replied - reconnecting cannot fix a rejected address/DB (e.g. "Object
''' does not exist"), and treating it as a dropped connection only produces
''' a Connected/Reconnecting flapping loop that never resolves anything.
'''
''' A second, separate shape covers the exact same situation: S7.Net's
''' PlcException already decodes some application-level PLC rejections
''' into plain text of its own instead of leaving the caller to parse raw
''' bytes - confirmed present verbatim in the installed S7netplus 0.20.0
''' assembly's string table (Plc.dll, not guessed): "Received error from
''' PLC: Accessing object not allowed.", "...Address out of range.",
''' "...Data type inconsistent.", "...Data type not supported.",
''' "...Hardware fault.", "...Object does not exist." Every one of these
''' is, exactly like the byte-dump shape above, the PLC replying and
''' rejecting the specific request - not a dropped connection - so it must
''' be classified the same way for the same reason.
''' </remarks>
Public Class S7ErrorResponseClassifier

    Private Shared ReadOnly ReceivedBytesPattern As New Regex(
        "Received\s+\d+\s+bytes\s*:\s*'?([0-9A-Fa-f]{2}(?:-[0-9A-Fa-f]{2})*)'?\s*,?\s*expected\s+\d+\s+bytes",
        RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant Or RegexOptions.Compiled)

    Private Const S7ProtocolId As Byte = &H32
    Private Const S7RosctrAckError As Byte = &H2

    ' S7.Net's own pre-decoded application-error prefix - see this class's
    ' remarks for the exact strings confirmed present in S7netplus 0.20.0.
    Private Const PlcDecodedErrorPrefix As String = "Received error from PLC:"

    ''' <summary>
    ''' True if <paramref name="exceptionMessage"/> is either shape S7.Net
    ''' uses to report that the PLC itself received the request and
    ''' rejected it - the raw "Received N bytes... expected M bytes" byte
    ''' dump (verified as a complete S7COMM acknowledgement, Protocol ID
    ''' 0x32 / ROSCTR 0x02) or S7.Net's own already-decoded "Received error
    ''' from PLC: ..." text.
    ''' </summary>
    Public Shared Function IsApplicationErrorResponse(exceptionMessage As String) As Boolean

        If String.IsNullOrEmpty(exceptionMessage) Then Return False

        ' Contains, not StartsWith: PLCService.ReadAllTags (the legacy
        ' fixed-tag-list read used for alarm checking) wraps a failed tag's
        ' exception as $"Tag: {tag.Name} -> {ex.Message}" before rethrowing
        ' - confirmed against a real captured log/dialog ("Tag: HatNo ->
        ' Received error from PLC: Object does not exist.") that reached
        ' Form1.ReadPLCData's classifier check and was missed by StartsWith,
        ' misclassifying a genuine PLC rejection as a dropped connection and
        ' reproducing the exact Connected/Reconnecting flapping this
        ' classifier exists to prevent. The prefix can appear anywhere the
        ' message was wrapped, by this caller or a future one - matching
        ' anywhere is the fix, not special-casing "Tag: {name} -> ".
        If exceptionMessage.IndexOf(PlcDecodedErrorPrefix, StringComparison.OrdinalIgnoreCase) >= 0 Then
            Return True
        End If

        Dim match As Match = ReceivedBytesPattern.Match(exceptionMessage)
        If Not match.Success Then Return False

        Dim hexBytes() As String = match.Groups(1).Value.Split("-"c)
        If hexBytes.Length < 2 Then Return False

        Dim protocolId As Byte
        Dim rosctr As Byte

        If Not Byte.TryParse(hexBytes(0), NumberStyles.HexNumber, CultureInfo.InvariantCulture, protocolId) Then Return False
        If Not Byte.TryParse(hexBytes(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, rosctr) Then Return False

        Return protocolId = S7ProtocolId AndAlso rosctr = S7RosctrAckError

    End Function

End Class
