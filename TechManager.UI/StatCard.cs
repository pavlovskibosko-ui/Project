namespace TechManager.UI;

internal sealed class StatCard : Panel
{
    private readonly Label _value;

    public StatCard(string caption, Color valueColor)
    {
        Size = new Size(200, 100);
        BackColor = Theme.Card;
        Padding = new Padding(18, 12, 18, 10);

        var captionLabel = new Label
        {
            Text = caption,
            Dock = DockStyle.Top,
            Height = 26,
            ForeColor = Theme.Muted,
            Font = Theme.Base,
            TextAlign = ContentAlignment.BottomLeft
        };
        _value = new Label
        {
            Text = "0",
            Dock = DockStyle.Fill,
            ForeColor = valueColor,
            Font = Theme.Number,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Controls.Add(_value);
        Controls.Add(captionLabel);
    }

    public string Value
    {
        get => _value.Text;
        set => _value.Text = value;
    }
}
