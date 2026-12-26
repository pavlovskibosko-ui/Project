using TechManager.Domain;

namespace TechManager.UI;

internal sealed class DeviceForm : Form
{
    private readonly Device _device;
    private readonly TextBox _name = new() { MaxLength = FieldLimits.Name };
    private readonly ComboBox _type = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _os = new() { MaxLength = FieldLimits.OperatingSystem };
    private readonly TextBox _processor = new() { MaxLength = FieldLimits.Processor };
    private readonly NumericUpDown _ram = new() { DecimalPlaces = 1, Increment = 1, Maximum = 99999.9m, ThousandsSeparator = false };
    private readonly NumericUpDown _storage = new() { Maximum = 999999, ThousandsSeparator = false };
    private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _notes = new() { MaxLength = FieldLimits.Notes, Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 80 };

    public DeviceForm(Device device)
    {
        _device = device;
        Text = device.Id == 0 ? "Add device" : "Edit device";
        Font = Theme.Base;
        BackColor = Theme.Page;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(488, 640);

        foreach (var type in DeviceTypes.All)
            _type.Items.Add(type);
        foreach (var status in UpdateStatuses.All)
            _status.Items.Add(status);
        _name.Text = device.Name;
        _os.Text = device.OperatingSystem;
        _processor.Text = device.Processor;
        _notes.Text = device.Notes;
        _ram.Value = Clamp(_ram, device.RamGb);
        _storage.Value = Clamp(_storage, device.StorageGb);
        _type.SelectedItem = DeviceTypes.IsAllowed(device.DeviceType) ? device.DeviceType : DeviceTypes.Phone;
        _status.SelectedItem = UpdateStatuses.IsAllowed(device.UpdateStatus) ? device.UpdateStatus : UpdateStatuses.Updated;

        var y = 20;
        AddField("Name", _name, ref y);
        AddField("Type", _type, ref y);
        AddField("Operating system", _os, ref y);
        AddField("Processor", _processor, ref y);
        AddPair("RAM (GB)", _ram, "Storage (GB)", _storage, ref y);
        AddField("Update status", _status, ref y);
        AddField("Notes", _notes, ref y);

        var cancel = Theme.Secondary("Cancel", 100);
        var save = Theme.Primary("Save", 100);
        cancel.DialogResult = DialogResult.Cancel;
        save.Click += (_, _) => SaveDevice();
        cancel.Location = new Point(ClientSize.Width - 24 - cancel.Width, y + 6);
        save.Location = new Point(cancel.Left - 12 - save.Width, y + 6);
        Controls.Add(save);
        Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
        ClientSize = new Size(488, save.Bottom + 24);
    }

    public Device Device => _device;

    private void AddField(string caption, Control input, ref int y)
    {
        var label = new Label
        {
            Text = caption,
            AutoSize = true,
            ForeColor = Theme.Muted,
            Location = new Point(24, y)
        };
        y += 22;
        input.Location = new Point(24, y);
        input.Width = 440;
        y += input.Height + 14;
        Controls.Add(label);
        Controls.Add(input);
    }

    private void AddPair(string leftCaption, Control left, string rightCaption, Control right, ref int y)
    {
        var leftLabel = new Label { Text = leftCaption, AutoSize = true, ForeColor = Theme.Muted, Location = new Point(24, y) };
        var rightLabel = new Label { Text = rightCaption, AutoSize = true, ForeColor = Theme.Muted, Location = new Point(252, y) };
        y += 22;
        left.Location = new Point(24, y);
        left.Width = 200;
        right.Location = new Point(252, y);
        right.Width = 212;
        y += left.Height + 14;
        Controls.Add(leftLabel);
        Controls.Add(rightLabel);
        Controls.Add(left);
        Controls.Add(right);
    }

    private void SaveDevice()
    {
        _device.Name = _name.Text;
        _device.DeviceType = _type.Text;
        _device.OperatingSystem = _os.Text;
        _device.Processor = _processor.Text;
        _device.RamGb = _ram.Value;
        _device.StorageGb = (int)_storage.Value;
        _device.UpdateStatus = _status.Text;
        _device.Notes = _notes.Text;
        _device.Normalize();

        var errors = DeviceValidator.Validate(_device);
        if (errors.Count > 0)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, errors), "Check the device", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private static decimal Clamp(NumericUpDown input, decimal value)
    {
        if (value < input.Minimum)
            return input.Minimum;
        if (value > input.Maximum)
            return input.Maximum;
        return value;
    }
}
