using TechManager.Data;
using TechManager.Domain;

namespace TechManager.UI;

internal sealed class MainForm : Form
{
    private readonly DeviceRepository _devices;
    private readonly SoftwareUpdateRepository _updates;
    private readonly DiagnosticRepository _diagnostics;
    private readonly StatCard _totalCard = new("Total", Theme.Ink);
    private readonly StatCard _updatedCard = new("Updated", Theme.Updated);
    private readonly StatCard _pendingCard = new("Pending", Theme.Pending);
    private readonly TextBox _search = new() { PlaceholderText = "Search by name", Font = Theme.Base };
    private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Base };
    private readonly TextBox _os = new() { PlaceholderText = "Android, Windows...", Font = Theme.Base };
    private readonly Label _statusCaption = new() { Text = "Status", AutoSize = true, ForeColor = Theme.Muted, Font = Theme.Base };
    private readonly Label _osCaption = new() { Text = "OS", AutoSize = true, ForeColor = Theme.Muted, Font = Theme.Base };
    private readonly Button _add;
    private readonly Button _details;
    private readonly Button _edit;
    private readonly Button _delete;
    private readonly Panel _list = new() { AutoScroll = true, BackColor = Theme.Page };
    private readonly List<Device> _all = [];
    private IReadOnlyList<Device> _visible = Array.Empty<Device>();
    private int? _selectedId;
    private bool _arranging;

    public MainForm(string connectionString)
    {
        _devices = new DeviceRepository(connectionString);
        _updates = new SoftwareUpdateRepository(connectionString);
        _diagnostics = new DiagnosticRepository(connectionString);

        Text = "TechManager";
        Font = Theme.Base;
        BackColor = Theme.Page;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1080, 740);
        MinimumSize = new Size(980, 680);
        DoubleBuffered = true;

        _add = Theme.Primary("+ Add device", 150);
        _details = Theme.Secondary("Details", 100);
        _edit = Theme.Secondary("Edit", 90);
        _delete = Theme.DangerButton("Delete", 100);
        _add.Click += (_, _) => AddDevice();
        _details.Click += (_, _) => OpenSelected();
        _edit.Click += (_, _) => EditSelected();
        _delete.Click += (_, _) => DeleteSelected();

        _status.Items.AddRange(["All", UpdateStatuses.Updated, UpdateStatuses.Pending]);
        _status.SelectedIndex = 0;
        _status.Width = 140;
        _os.Width = 180;

        var header = new Panel { Dock = DockStyle.Top, Height = 308, BackColor = Theme.Page };
        var title = new Label
        {
            Text = "Dashboard",
            Font = Theme.Title,
            ForeColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(28, 16)
        };
        var section = new Label
        {
            Text = "Devices",
            Font = Theme.Section,
            ForeColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(28, 64)
        };
        var myDevices = new Label
        {
            Text = "My devices",
            Font = Theme.Section,
            ForeColor = Theme.Ink,
            AutoSize = true,
            Location = new Point(28, 214)
        };

        _totalCard.Location = new Point(28, 96);
        _updatedCard.Location = new Point(244, 96);
        _pendingCard.Location = new Point(460, 96);

        header.Controls.AddRange([
            title, section, myDevices,
            _totalCard, _updatedCard, _pendingCard,
            _add, _details, _edit, _delete,
            _search, _statusCaption, _status, _osCaption, _os
        ]);

        var listHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Page, Padding = new Padding(28, 0, 28, 20) };
        _list.Dock = DockStyle.Fill;
        listHost.Controls.Add(_list);

        Controls.Add(listHost);
        Controls.Add(header);

        _status.SelectedIndexChanged += (_, _) => ApplyFilter();
        _search.TextChanged += (_, _) => ApplyFilter();
        _os.TextChanged += (_, _) => ApplyFilter();
        _list.Resize += (_, _) => ResizeCards();
        Resize += (_, _) => LayoutChrome();
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete && _delete.Enabled)
            {
                DeleteSelected();
                e.Handled = true;
            }
        };
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        LayoutChrome();
        Reload();
    }

    private void LayoutChrome()
    {
        var right = ClientSize.Width - 28;
        _delete.Location = new Point(right - _delete.Width, 208);
        _edit.Location = new Point(_delete.Left - 12 - _edit.Width, 208);
        _details.Location = new Point(_edit.Left - 12 - _details.Width, 208);
        _add.Location = new Point(_details.Left - 12 - _add.Width, 208);

        _os.Location = new Point(right - _os.Width, 256);
        _osCaption.Location = new Point(_os.Left - 8 - _osCaption.Width, 260);
        _status.Location = new Point(_osCaption.Left - 16 - _status.Width, 256);
        _statusCaption.Location = new Point(_status.Left - 8 - _statusCaption.Width, 260);
        _search.Location = new Point(28, 256);
        _search.Width = Math.Max(140, _statusCaption.Left - 16 - _search.Left);
        _search.Height = 27;
    }

    private void Reload()
    {
        try
        {
            _all.Clear();
            _all.AddRange(_devices.GetAll());
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _all.Clear();
        }

        var counts = DeviceCatalog.Count(_all);
        _totalCard.Value = counts.Total.ToString();
        _updatedCard.Value = counts.Updated.ToString();
        _pendingCard.Value = counts.Pending.ToString();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        _visible = DeviceCatalog.Filter(_all, _search.Text, _status.Text, _os.Text);
        if (_selectedId is int selected && _visible.All(device => device.Id != selected))
            _selectedId = null;
        LayoutCards(_visible);
        UpdateButtons();
    }

    private void LayoutCards(IReadOnlyList<Device> devices)
    {
        if (_arranging || _list.ClientSize.Width <= 0)
            return;

        _arranging = true;
        try
        {
            _list.SuspendLayout();
            _list.AutoScrollPosition = new Point(0, 0);
            foreach (Control control in _list.Controls.Cast<Control>().ToArray())
            {
                _list.Controls.Remove(control);
                control.Dispose();
            }

            var width = Math.Max(280, _list.ClientSize.Width - 4);
            if (devices.Count == 0)
            {
                _list.Controls.Add(new Label
                {
                    Text = _all.Count == 0
                        ? "No devices yet. Add your first device."
                        : "No devices match your search.",
                    ForeColor = Theme.Muted,
                    AutoSize = true,
                    Location = new Point(4, 12)
                });
            }
            else
            {
                var top = 0;
                foreach (var device in devices)
                {
                    var card = new DeviceCard(device, device.Id == _selectedId)
                    {
                        Width = width,
                        Location = new Point(0, top)
                    };
                    var id = device.Id;
                    card.CardSelected += (_, _) => Select(id);
                    card.CardOpen += (_, _) => Open(id);
                    _list.Controls.Add(card);
                    top += card.Height + 10;
                }
            }

            _list.ResumeLayout();
        }
        finally
        {
            _arranging = false;
        }
    }

    private void ResizeCards()
    {
        if (_arranging || _list.ClientSize.Width <= 0)
            return;

        if (_list.Controls.OfType<DeviceCard>().Count() != _visible.Count)
        {
            LayoutCards(_visible);
            return;
        }

        var width = Math.Max(280, _list.ClientSize.Width - 4);
        foreach (var card in _list.Controls.OfType<DeviceCard>())
            card.Width = width;
    }

    private void Select(int id)
    {
        _selectedId = id;
        foreach (var card in _list.Controls.OfType<DeviceCard>())
            card.SetSelected(card.Device.Id == id);
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        var enabled = Selected() != null;
        _details.Enabled = enabled;
        _edit.Enabled = enabled;
        _delete.Enabled = enabled;
    }

    private Device? Selected() =>
        _selectedId is int id ? _all.FirstOrDefault(device => device.Id == id) : null;

    private void AddDevice()
    {
        using var dialog = new DeviceForm(new Device
        {
            DeviceType = DeviceTypes.Phone,
            UpdateStatus = UpdateStatuses.Updated
        });
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _selectedId = _devices.Add(dialog.Device);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void EditSelected()
    {
        var current = Selected();
        if (current == null)
            return;

        using var dialog = new DeviceForm(Copy(current));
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

    private void DeleteSelected()
    {
        var current = Selected();
        if (current == null)
            return;

        var answer = MessageBox.Show(
            this,
            $"Delete {current.Name}? Its software updates and diagnostics will be removed too.",
            "Delete device",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            _devices.Delete(current.Id);
            _selectedId = null;
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "TechManager", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenSelected()
    {
        if (_selectedId is int id)
            Open(id);
    }

    private void Open(int id)
    {
        _selectedId = id;
        using var details = new DeviceDetailsForm(_devices, _updates, _diagnostics, id);
        details.ShowDialog(this);
        Reload();
    }

    private static Device Copy(Device device) => new()
    {
        Id = device.Id,
        Name = device.Name,
        DeviceType = device.DeviceType,
        OperatingSystem = device.OperatingSystem,
        Processor = device.Processor,
        RamGb = device.RamGb,
        StorageGb = device.StorageGb,
        UpdateStatus = device.UpdateStatus,
        Notes = device.Notes
    };
}
