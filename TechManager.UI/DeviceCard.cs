using TechManager.Domain;

namespace TechManager.UI;

internal sealed class DeviceCard : Panel
{
    private readonly Panel _border;
    private readonly Label _name;
    private readonly Label _os;
    private readonly Panel _pill;

    public DeviceCard(Device device, bool selected)
    {
        Device = device;
        Height = 78;
        BackColor = Theme.Page;

        _border = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(1),
            BackColor = Theme.Border
        };
        var inner = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Card, Cursor = Cursors.Hand };

        _name = new Label
        {
            Text = device.Name,
            Font = Theme.Name,
            ForeColor = Theme.Ink,
            AutoEllipsis = true,
            Location = new Point(16, 14),
            Size = new Size(400, 24),
            Cursor = Cursors.Hand
        };
        _os = new Label
        {
            Text = device.OperatingSystem,
            Font = Theme.Base,
            ForeColor = Theme.Muted,
            AutoEllipsis = true,
            Location = new Point(16, 40),
            Size = new Size(400, 22),
            Cursor = Cursors.Hand
        };

        _pill = new Panel
        {
            Size = new Size(96, 28),
            BackColor = Theme.StatusBack(device.UpdateStatus),
            Cursor = Cursors.Hand
        };
        var pillText = new Label
        {
            Text = device.UpdateStatus,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Theme.StatusFore(device.UpdateStatus),
            Font = Theme.Pill,
            BackColor = _pill.BackColor,
            Cursor = Cursors.Hand
        };
        _pill.Controls.Add(pillText);

        inner.Controls.Add(_name);
        inner.Controls.Add(_os);
        inner.Controls.Add(_pill);
        inner.Resize += (_, _) => PlacePill(inner);

        _border.Controls.Add(inner);
        Controls.Add(_border);
        SetSelected(selected);
        Wire(this);
        PlacePill(inner);
    }

    public Device Device { get; }

    public event EventHandler? CardSelected;

    public event EventHandler? CardOpen;

    public void SetSelected(bool selected)
    {
        _border.BackColor = selected ? Theme.Accent : Theme.Border;
        _border.Padding = new Padding(selected ? 2 : 1);
    }

    private void PlacePill(Control inner)
    {
        _pill.Left = Math.Max(16, inner.Width - _pill.Width - 16);
        _pill.Top = 24;
        var textWidth = Math.Max(80, _pill.Left - 24);
        _name.Width = textWidth;
        _os.Width = textWidth;
    }

    private void Wire(Control control)
    {
        control.Click += (_, _) => CardSelected?.Invoke(this, EventArgs.Empty);
        control.DoubleClick += (_, _) => CardOpen?.Invoke(this, EventArgs.Empty);
        foreach (Control child in control.Controls)
            Wire(child);
    }
}
