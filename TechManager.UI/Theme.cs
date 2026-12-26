using TechManager.Domain;

namespace TechManager.UI;

internal static class Theme
{
    public static readonly Color Page = Color.FromArgb(243, 245, 248);
    public static readonly Color Card = Color.White;
    public static readonly Color Ink = Color.FromArgb(27, 36, 48);
    public static readonly Color Muted = Color.FromArgb(107, 114, 128);
    public static readonly Color Border = Color.FromArgb(226, 230, 236);
    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    public static readonly Color Danger = Color.FromArgb(185, 28, 28);
    public static readonly Color Updated = Color.FromArgb(21, 128, 61);
    public static readonly Color UpdatedBack = Color.FromArgb(220, 242, 228);
    public static readonly Color Pending = Color.FromArgb(180, 83, 9);
    public static readonly Color PendingBack = Color.FromArgb(255, 237, 213);

    public static readonly Font Base = new("Segoe UI", 10F);
    public static readonly Font Title = new("Segoe UI", 22F, FontStyle.Bold);
    public static readonly Font Section = new("Segoe UI", 12F, FontStyle.Bold);
    public static readonly Font Number = new("Segoe UI", 26F, FontStyle.Bold);
    public static readonly Font Name = new("Segoe UI", 11F, FontStyle.Bold);
    public static readonly Font Pill = new("Segoe UI", 9F, FontStyle.Bold);

    public static Color StatusBack(string status) =>
        status == UpdateStatuses.Updated ? UpdatedBack : PendingBack;

    public static Color StatusFore(string status) =>
        status == UpdateStatuses.Updated ? Updated : Pending;

    public static Button Primary(string text, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = Accent,
            ForeColor = Color.White,
            Cursor = Cursors.Hand,
            Font = Base
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    public static Button Secondary(string text, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, 36),
            FlatStyle = FlatStyle.Flat,
            BackColor = Card,
            ForeColor = Ink,
            Cursor = Cursors.Hand,
            Font = Base
        };
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    public static Button DangerButton(string text, int width)
    {
        var button = Secondary(text, width);
        button.ForeColor = Danger;
        return button;
    }
}
