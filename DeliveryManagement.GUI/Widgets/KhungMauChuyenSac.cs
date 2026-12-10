using System.Drawing.Drawing2D;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>Panel nền chuyển màu (dùng cho banner chào mừng).</summary>
public class GradientPanel : Panel
{
    public Color ColorStart { get; set; } = FlatTheme.PrimaryDark;
    public Color ColorEnd { get; set; } = Color.FromArgb(14, 165, 233);
    public float Angle { get; set; } = 20f;

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;

        using var brush = new LinearGradientBrush(ClientRectangle, ColorStart, ColorEnd, Angle);
        e.Graphics.FillRectangle(brush, ClientRectangle);

        // Vài hình tròn mờ cho banner bớt phẳng.
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var soft = new SolidBrush(Color.FromArgb(28, Color.White));
        e.Graphics.FillEllipse(soft, Width - 220, -80, 280, 280);
        e.Graphics.FillEllipse(soft, Width - 330, Height - 70, 160, 160);
    }
}
