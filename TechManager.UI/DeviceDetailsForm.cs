using TechManager.Data;
using TechManager.Domain;

namespace TechManager.UI;

internal sealed class DeviceDetailsForm : Form
{
    private readonly DeviceRepository _devices;
    private readonly SoftwareUpdateRepository _updates;
    private readonly DiagnosticRepository _diagnostics;
    private readonly int _deviceId;
    private readonly Label _name = new() { Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Theme.Ink, AutoEllipsis = true };
    private readonly Label _specs = new() { Font = Theme.Base, ForeColor = Theme.Ink, AutoSize = false };
    private readonly ListView _updateList = CreateList();
    private readonly ListView _diagnosticList = CreateList();
    private readonly TextBox _version = new() { MaxLength = FieldLimits.Version, PlaceholderText = "Version" };
    private readonly DateTimePicker _updateDate = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Width = 140 };
    private readonly ComboBox _updateStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly TextBox _updateDescription = new() { MaxLength = FieldLimits.UpdateDescription, PlaceholderText = "Description" };
    private readonly CheckBox _applyStatus = new() { Text = "Apply this status to the device", Checked = true, AutoSize = true };
    private readonly DateTimePicker _diagnosticDate = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm", Width = 180 };
    private readonly ComboBox _result = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 120 };
    private readonly TextBox _diagnosticDetails = new() { MaxLength = FieldLimits.DiagnosticDetails, PlaceholderText = "Details" };
    private readonly Button _edit;
    private readonly Button _close;
    private readonly Button _addUpdate;
    private readonly Button _addDiagnostic;
    private readonly Panel _updateEditor = new() { Height = 118, Dock = DockStyle.Bottom };
    private readonly Panel _diagnosticEditor = new() { Height = 92, Dock = DockStyle.Bottom };

    public DeviceDetailsForm(
        DeviceRepository devices,
        SoftwareUpdateRepository updates,
        DiagnosticRepository diagnostics,
        int deviceId)
    {
        _devices = devices;
        _updates = updates;
        _diagnostics = diagnostics;
        _deviceId = deviceId;

        Text = "Device";
        Font = Theme.Base;
        BackColor = Theme.Page;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(980, 740);
        MinimumSize = new Size(860, 680);

        _edit = Theme.Secondary("Edit", 90);
        _close = Theme.Secondary("Close", 90);
        _addUpdate = Theme.Primary("Add update", 130);
        _addDiagnostic = Theme.Primary("Add diagnostic", 150);
        _edit.Click += (_, _) => EditDevice();
        _close.Click += (_, _) => Close();
        _addUpdate.Click += (_, _) => AddUpdate();
        _addDiagnostic.Click += (_, _) => AddDiagnostic();
        CancelButton = _close;

        foreach (var status in UpdateStatuses.All)
            _updateStatus.Items.Add(status);
        _updateStatus.SelectedIndex = 0;
        foreach (var result in DiagnosticResults.All)
            _result.Items.Add(result);
        _result.SelectedIndex = 0;

        _updateList.Columns.Add("Date", 110);
        _updateList.Columns.Add("Version", 160);
        _updateList.Columns.Add("Status", 90);
        _updateList.Columns.Add("Description", 360);
        _diagnosticList.Columns.Add("Date", 150);
        _diagnosticList.Columns.Add("Result", 90);
        _diagnosticList.Columns.Add("Details", 420);

        var header = new Panel { Dock = DockStyle.Top, Height = 176, BackColor = Theme.Page };
        _name.Location = new Point(8, 8);
        _name.Height = 36;
        _specs.Location = new Point(8, 52);
        _specs.Height = 110;
        header.Controls.Add(_name);
        header.Controls.Add(_specs);
        header.Controls.Add(_edit);
        header.Controls.Add(_close);
        header.Resize += (_, _) => LayoutHeader(header);

        var updatesBox = new GroupBox
        {
            Text = "Software updates",
            Dock = DockStyle.Top,
            Height = 280,
            BackColor = Theme.Card,
            ForeColor = Theme.Ink,
            Padding = new Padding(12)
        };
        _updateList.Dock = DockStyle.Fill;
        updatesBox.Controls.Add(_updateList);
        updatesBox.Controls.Add(_updateEditor);
        _updateEditor.Controls.AddRange([_version, _updateDate, _updateStatus, _updateDescription, _applyStatus, _addUpdate]);
        _updateEditor.Resize += (_, _) => LayoutUpdateEditor();

        var diagnosticsBox = new GroupBox
        {
            Text = "Diagnostic history",
            Dock = DockStyle.Fill,
            BackColor = Theme.Card,
            ForeColor = Theme.Ink,
            Padding = new Padding(12)
        };
        _diagnosticList.Dock = DockStyle.Fill;
        diagnosticsBox.Controls.Add(_diagnosticList);
        diagnosticsBox.Controls.Add(_diagnosticEditor);
        _diagnosticEditor.Controls.AddRange([_diagnosticDate, _result, _diagnosticDetails, _addDiagnostic]);
        _diagnosticEditor.Resize += (_, _) => LayoutDiagnosticEditor();

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BackColor = Theme.Page };
        body.Controls.Add(diagnosticsBox);
        body.Controls.Add(updatesBox);
        body.Controls.Add(header);
        Controls.Add(body);

        Load += (_, _) => Reload();
    }

    private static ListView CreateList() => new()
    {
        View = View.Details,
        FullRowSelect = true,
        GridLines = true,
        HeaderStyle = ColumnHeaderStyle.Nonclickable,
        BorderStyle = BorderStyle.FixedSingle,
        Font = Theme.Base
    };

    private void LayoutHeader(Panel header)
    {
        _close.Location = new Point(header.Width - _close.Width - 8, 12);
        _edit.Location = new Point(_close.Left - 12 - _edit.Width, 12);
        var textWidth = Math.Max(120, _edit.Left - 20);
        _name.Width = textWidth;
        _specs.Width = header.Width - 16;
    }

    private void LayoutUpdateEditor()
    {
        _addUpdate.Location = new Point(_updateEditor.Width - _addUpdate.Width - 4, 8);
        _updateStatus.Location = new Point(_addUpdate.Left - 12 - _updateStatus.Width, 12);
        _updateDate.Location = new Point(_updateStatus.Left - 12 - _updateDate.Width, 10);
        _version.Location = new Point(4, 12);
        _version.Width = Math.Max(80, _updateDate.Left - 16);
        _updateDescription.Location = new Point(4, 50);
        _updateDescription.Width = _updateEditor.Width - 8;
        _applyStatus.Location = new Point(4, 84);
    }

    private void LayoutDiagnosticEditor()
    {
        _addDiagnostic.Location = new Point(_diagnosticEditor.Width - _addDiagnostic.Width - 4, 8);
        _result.Location = new Point(_addDiagnostic.Left - 12 - _result.Width, 12);
        _diagnosticDate.Location = new Point(4, 10);
        _diagnosticDetails.Location = new Point(4, 50);
        _diagnosticDetails.Width = _diagnosticEditor.Width - 8;
    }

    private void Reload()
    {
        Device device;
        try
        {
            device = _devices.GetById(_deviceId) ?? throw new InvalidOperationException("This device is no longer in the database.");
            var updates = _updates.GetByDevice(_deviceId);
            var diagnostics = _diagnostics.GetByDevice(_deviceId);
            Bind(device, updates, diagnostics);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            BeginInvoke(Close);
        }
    }

    private void Bind(Device device, IReadOnlyList<SoftwareUpdate> updates, IReadOnlyList<DiagnosticRecord> diagnostics)
    {
        Text = device.Name;
        _name.Text = device.Name;
        var notes = string.IsNullOrWhiteSpace(device.Notes) ? "—" : device.Notes;
        _specs.Text =
            $"{device.DeviceType}   ·   {device.OperatingSystem}   ·   {device.UpdateStatus}" + Environment.NewLine +
            $"Processor: {Show(device.Processor)}" + Environment.NewLine +
            $"RAM: {device.RamGb:0.#} GB" + Environment.NewLine +
            $"Storage: {device.StorageGb} GB" + Environment.NewLine +
            $"Notes: {notes}";

        _updateList.Items.Clear();
        foreach (var update in updates)
        {
            var item = new ListViewItem(update.UpdateDate.ToString("yyyy-MM-dd"));
            item.SubItems.Add(update.Version);
            item.SubItems.Add(update.Status);
            item.SubItems.Add(update.Description);
            _updateList.Items.Add(item);
        }

        _diagnosticList.Items.Clear();
        foreach (var diagnostic in diagnostics)
        {
            var item = new ListViewItem(diagnostic.DiagnosticDate.ToString("yyyy-MM-dd HH:mm"));
            item.SubItems.Add(diagnostic.Result);
            item.SubItems.Add(diagnostic.Details);
            _diagnosticList.Items.Add(item);
        }
    }

    private void EditDevice()
    {
        Device? current;
        try
        {
            current = _devices.GetById(_deviceId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (current == null)
        {
            MessageBox.Show(this, "This device is no longer in the database.", "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
            return;
        }

        using var dialog = new DeviceForm(current);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _devices.Update(dialog.Device);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddUpdate()
    {
        var update = new SoftwareUpdate
        {
            DeviceId = _deviceId,
            Version = _version.Text,
            UpdateDate = _updateDate.Value.Date,
            Status = _updateStatus.Text,
            Description = _updateDescription.Text
        };
        update.Normalize();
        var errors = SoftwareUpdateValidator.Validate(update);
        if (errors.Count > 0)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, errors), "Check the update", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _updates.Add(update, _applyStatus.Checked);
            _version.Clear();
            _updateDescription.Clear();
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddDiagnostic()
    {
        var diagnostic = new DiagnosticRecord
        {
            DeviceId = _deviceId,
            DiagnosticDate = _diagnosticDate.Value,
            Result = _result.Text,
            Details = _diagnosticDetails.Text
        };
        diagnostic.Normalize();
        var errors = DiagnosticValidator.Validate(diagnostic);
        if (errors.Count > 0)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, errors), "Check the diagnostic", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _diagnostics.Add(diagnostic);
            _diagnosticDetails.Clear();
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string Show(string value) => string.IsNullOrWhiteSpace(value) ? "—" : value;
}
