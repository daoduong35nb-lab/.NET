using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>Nút điều hướng ngang trên thanh header (giao diện khách hàng): chữ + vạch nhấn bên dưới khi được chọn.</summary>
public class TopNavButton : Control
{
    private bool _hover;
    private bool _selected;

    public TopNavButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        BackColor = Color.White;
        Cursor = Cursors.Hand;
        Height = 72;
    }

    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    private void FitWidth()
    {
        if (string.IsNullOrEmpty(Text)) return;
        Width = TextRenderer.MeasureText(Text, Font).Width + 44;
    }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); FitWidth(); Invalidate(); }
    protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); FitWidth(); Invalidate(); }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);

        var color = _selected ? FlatTheme.Primary : _hover ? FlatTheme.TextPrimary : FlatTheme.TextMuted;
        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height - 4), color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        if (_selected)
        {
            using var brush = new SolidBrush(FlatTheme.Primary);
            g.FillRectangle(brush, 16, Height - 4, Width - 32, 4);
        }
        else if (_hover)
        {
            using var brush = new SolidBrush(FlatTheme.Border);
            g.FillRectangle(brush, 16, Height - 4, Width - 32, 4);
        }
    }
}
