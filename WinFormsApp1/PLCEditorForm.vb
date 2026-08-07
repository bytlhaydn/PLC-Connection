' Generic PLC configuration editor dialog. Supports two modes without any
' duplicated controls, layout, or Save logic:
'   - Add mode (default): the constructor leaves the form exactly as
'     designed - "Add New PLC" title, default field values - and Save
'     builds a brand new PLCConfiguration (its Id comes from
'     PLCConfiguration's own default initializer).
'   - Edit mode (Sprint 14.3): PLCManagerControl calls
'     LoadConfiguration(existingConfig) before ShowDialog(), which
'     pre-fills every field and switches the title to "Edit PLC". Save
'     still runs through the exact same code path; the only difference is
'     _editingId is set, so the Id from the configuration being edited is
'     reapplied instead of a new one being generated.
Public Class PLCEditorForm

    ' Populated only when the user clicks Save (DialogResult.OK). Not a
    ' designer-serialized property, hence DesignerSerializationVisibility.
    ' Hidden (WinForms' designer analyzer otherwise errors on an
    ' undecorated public property on a Form).
    <System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property ResultConfiguration As PLCConfiguration

    ' Needed only so PLCConfigurationValidator can check for duplicate
    ' Names against the rest of the repository - this form never calls
    ' Add/Update itself.
    Private ReadOnly _repository As PLCConfigurationRepository

    ' Nothing = Add mode. Set by LoadConfiguration() to switch into Edit
    ' mode.
    Private _editingId As Guid?

    Public Sub New(repository As PLCConfigurationRepository)

        InitializeComponent()

        _repository = repository

        cmbCpuType.Items.AddRange({"S7-1200", "S7-1500"})
        cmbCpuType.SelectedIndex = 0

        ' Defaults per Sprint 14.2: Rack 0, Slot 1, CPU Type S7-1200,
        ' Enabled True. chkEnabled is already Checked=True at design time.
        numRack.Value = 0
        numSlot.Value = 1

    End Sub

    ' Switches this dialog into Edit mode: pre-fills every field from the
    ' given configuration and changes the title. Add mode (the default
    ' constructor state) is untouched if this is never called.
    Public Sub LoadConfiguration(configuration As PLCConfiguration)

        _editingId = configuration.Id

        Text = "Edit PLC"

        txtPlcName.Text = configuration.Name
        txtIpAddress.Text = configuration.IPAddress
        numRack.Value = configuration.Rack
        numSlot.Value = configuration.Slot

        Dim displayCpuType As String = DenormalizeCpuType(configuration.CpuType)
        Dim itemIndex As Integer = cmbCpuType.Items.IndexOf(displayCpuType)
        cmbCpuType.SelectedIndex = If(itemIndex >= 0, itemIndex, 0)

        txtDescription.Text = configuration.Description
        chkEnabled.Checked = configuration.Enabled

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        Dim config As New PLCConfiguration With {
            .Name = txtPlcName.Text.Trim(),
            .IPAddress = txtIpAddress.Text.Trim(),
            .Rack = CInt(numRack.Value),
            .Slot = CInt(numSlot.Value),
            .CpuType = NormalizeCpuType(CStr(cmbCpuType.SelectedItem)),
            .Description = txtDescription.Text,
            .Enabled = chkEnabled.Checked
        }

        ' Edit mode: reapply the original Id so
        ' PLCConfigurationRepository.Update() updates the existing
        ' configuration instead of Add() being asked to create one with a
        ' fresh Id. Also passed to the validator below so the
        ' configuration being edited is excluded from its own duplicate-
        ' Name check.
        If _editingId.HasValue Then
            config.Id = _editingId.Value
        End If

        ' Same validation call, same failure handling, regardless of
        ' whether this is Add or Edit mode - only _editingId differs.
        Dim validation As ValidationResult = PLCConfigurationValidator.Validate(config, _repository, _editingId)

        If Not validation.IsValid Then

            LoggingService.Instance.LogWarning($"Configuration validation failed: {validation.ErrorMessage}", "PLCConfigurationRepository")

            MessageBox.Show(validation.ErrorMessage, LocalizationService.Instance.Translate(StringKeys.ValidationErrorTitle), MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return

        End If

        ResultConfiguration = config

        DialogResult = DialogResult.OK
        Close()

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click

        DialogResult = DialogResult.Cancel
        Close()

    End Sub

    ' cmbCpuType displays the user-friendly "S7-1200"/"S7-1500" (matching
    ' SettingsControl's existing combo box text), but PLCConfiguration.
    ' CpuType is stored without the hyphen ("S71200"/"S71500") to match
    ' exactly what PLCService.ParseCpuType already expects - no second
    ' CPU-type mapping is introduced.
    Private Function NormalizeCpuType(displayText As String) As String

        Return If(displayText, "").Replace("-", "")

    End Function

    ' The inverse of NormalizeCpuType, needed only to reselect the right
    ' combo box item when loading an existing configuration for editing.
    Private Function DenormalizeCpuType(storedType As String) As String

        If String.IsNullOrEmpty(storedType) OrElse Not storedType.StartsWith("S7", StringComparison.OrdinalIgnoreCase) Then
            Return storedType
        End If

        Return "S7-" & storedType.Substring(2)

    End Function

End Class
