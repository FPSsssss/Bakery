using System.Drawing.Drawing2D;

namespace Bakery.WinForms;

/// <summary>Отрисовка меню и строки состояния в тёплой палитре (работа №1).</summary>
internal sealed class WarmMenuRenderer : ToolStripProfessionalRenderer
{
    public WarmMenuRenderer() : base(new WarmColorTable())
    {
        RoundedEdges = false;
    }

    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        var bounds = new Rectangle(0, 0, e.ToolStrip.Width, e.ToolStrip.Height);
        if (e.ToolStrip is MenuStrip)
        {
            using var brush = new SolidBrush(WarmTheme.PrimaryDark);
            e.Graphics.FillRectangle(brush, bounds);
            return;
        }

        if (e.ToolStrip is StatusStrip)
        {
            using var brush = new SolidBrush(WarmTheme.PrimaryDark);
            e.Graphics.FillRectangle(brush, bounds);
            return;
        }

        if (e.ToolStrip is ToolStripDropDown)
        {
            using var brush = new SolidBrush(WarmTheme.Surface);
            e.Graphics.FillRectangle(brush, bounds);
            return;
        }

        base.OnRenderToolStripBackground(e);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
        if (e.ToolStrip is MenuStrip or StatusStrip)
            return;
        if (e.ToolStrip is ToolStripDropDown)
        {
            using var pen = new Pen(WarmTheme.Border, 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            return;
        }

        base.OnRenderToolStripBorder(e);
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (e.Item.IsOnDropDown)
        {
            if (e.Item.Selected && e.Item.Enabled)
            {
                var rect = new Rectangle(3, 1, e.Item.Width - 6, e.Item.Height - 2);
                using var path = WarmTheme.RoundRect(rect, 6);
                using var brush = new SolidBrush(WarmTheme.SurfaceAlt);
                g.FillPath(brush, path);
            }

            return;
        }

        if (e.Item.Selected || e.Item.Pressed)
        {
            var rect = new Rectangle(2, 4, e.Item.Width - 4, e.Item.Height - 8);
            using var path = WarmTheme.RoundRect(rect, 8);
            using var brush = new SolidBrush(e.Item.Pressed ? WarmTheme.Primary : Color.FromArgb(124, 73, 35));
            g.FillPath(brush, path);
        }
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (e.Item.IsOnDropDown)
            e.TextColor = e.Item.Enabled ? WarmTheme.Text : WarmTheme.Muted;
        else if (e.ToolStrip is MenuStrip)
            e.TextColor = WarmTheme.OnHeader;

        base.OnRenderItemText(e);
    }

    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
    {
        e.ArrowColor = e.Item?.IsOnDropDown == true ? WarmTheme.Primary : WarmTheme.OnHeader;
        base.OnRenderArrow(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        using var pen = new Pen(WarmTheme.Border, 1f);
        var y = Math.Max(2, e.Item.Height / 2);
        e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
    }

    private sealed class WarmColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => WarmTheme.SurfaceAlt;
        public override Color MenuItemSelectedGradientBegin => WarmTheme.SurfaceAlt;
        public override Color MenuItemSelectedGradientEnd => WarmTheme.SurfaceAlt;
        public override Color MenuItemPressedGradientBegin => WarmTheme.Primary;
        public override Color MenuItemPressedGradientEnd => WarmTheme.Primary;
        public override Color MenuItemBorder => WarmTheme.Accent;
        public override Color MenuBorder => WarmTheme.Border;
        public override Color ToolStripDropDownBackground => WarmTheme.Surface;
        public override Color ImageMarginGradientBegin => WarmTheme.SurfaceAlt;
        public override Color ImageMarginGradientMiddle => WarmTheme.SurfaceAlt;
        public override Color ImageMarginGradientEnd => WarmTheme.SurfaceAlt;
        public override Color SeparatorDark => WarmTheme.Border;
        public override Color SeparatorLight => WarmTheme.Border;
        public override Color StatusStripGradientBegin => WarmTheme.PrimaryDark;
        public override Color StatusStripGradientEnd => WarmTheme.PrimaryDark;
        public override Color ToolStripBorder => WarmTheme.Border;
        public override Color MenuStripGradientBegin => WarmTheme.PrimaryDark;
        public override Color MenuStripGradientEnd => WarmTheme.PrimaryDark;
    }
}
