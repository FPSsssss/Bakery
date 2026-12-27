using System.Drawing.Drawing2D;

namespace Bakery.WinForms;

/// <summary>Тёплая палитра и шрифты оформления «пекарни» (работа №1).</summary>
internal static class WarmTheme
{
    public static readonly Color Bg = Color.FromArgb(247, 238, 220);
    public static readonly Color Surface = Color.FromArgb(255, 252, 246);
    public static readonly Color SurfaceAlt = Color.FromArgb(243, 229, 203);
    public static readonly Color Primary = Color.FromArgb(107, 62, 29);
    public static readonly Color PrimaryDark = Color.FromArgb(60, 33, 14);
    public static readonly Color Accent = Color.FromArgb(224, 160, 48);
    public static readonly Color AccentDark = Color.FromArgb(178, 116, 22);
    public static readonly Color Text = Color.FromArgb(58, 36, 21);
    public static readonly Color Muted = Color.FromArgb(138, 111, 88);
    public static readonly Color Border = Color.FromArgb(230, 213, 184);
    public static readonly Color Fresh = Color.FromArgb(47, 125, 79);
    public static readonly Color FreshBg = Color.FromArgb(227, 243, 232);
    public static readonly Color Danger = Color.FromArgb(179, 64, 46);
    public static readonly Color DangerBg = Color.FromArgb(251, 231, 226);
    public static readonly Color HeaderFrom = Color.FromArgb(92, 49, 21);
    public static readonly Color HeaderTo = Color.FromArgb(191, 112, 42);
    public static readonly Color OnHeader = Color.FromArgb(255, 246, 229);
    public static readonly Color OnHeaderMuted = Color.FromArgb(245, 214, 166);

    public static readonly Font Body = new("Segoe UI", 9.75f);
    public static readonly Font BodyBold = new("Segoe UI", 9.75f, FontStyle.Bold);
    public static readonly Font Small = new("Segoe UI", 8.25f);
    public static readonly Font SmallBold = new("Segoe UI", 8.25f, FontStyle.Bold);
    public static readonly Font Button = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font Title = new("Georgia", 21f, FontStyle.Bold);
    public static readonly Font DialogTitle = new("Georgia", 15f, FontStyle.Bold);
    public static readonly Font SectionTitle = new("Georgia", 12f, FontStyle.Bold);
    public static readonly Font Value = new("Segoe UI", 19f, FontStyle.Bold);
    public static readonly Font ValueSmall = new("Segoe UI", 13f, FontStyle.Bold);
    public static readonly Font Symbol = new("Segoe UI Symbol", 12f, FontStyle.Bold);
    public static readonly Font Glyph = new("Segoe UI Symbol", 10f, FontStyle.Bold);
    public static readonly Font Monogram = new("Georgia", 13f, FontStyle.Bold);

    public static GraphicsPath RoundRect(RectangleF rect, float radius)
    {
        var path = new GraphicsPath();
        if (rect.Width <= 0 || rect.Height <= 0)
            return path;

        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f));
        if (radius <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }

        var diameter = radius * 2f;
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
