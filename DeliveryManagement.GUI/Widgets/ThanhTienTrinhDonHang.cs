using System.Drawing.Drawing2D;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Widgets;

/// <summary>
/// Thanh tiến trình đơn hàng: Chờ xác nhận → Đã gán tài xế → Đã lấy hàng → Đang giao → Giao thành công.
/// Giao thất bại / Hoàn hàng hiển thị ở bước cuối màu đỏ; Đã hủy hiển thị ở bước đầu.
/// </summary>
public class OrderProgressBar : Control
{
    private enum StepState { Done, Current, Future, Problem }

    private static readonly string[] StepNames =
        { "Chờ xác nhận", "Đã gán tài xế", "Đã lấy hàng", "Đang giao", "Giao thành công" };

    private static readonly Font GlyphFont = new("Segoe UI Symbol", 10F, FontStyle.Bold, GraphicsUnit.Point);

    private OrderStatus _status = OrderStatus.Pending;

    public OrderProgressBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
        Font = FlatTheme.SmallFont;
        Height = 92;
    }

    public OrderStatus Status
    {
        get => _status;
        set { _status = value; Invalidate(); }
    }

    private StepState[] ComputeStates(out string[] labels)
    {
        labels = (string[])StepNames.Clone();
        var states = new StepState[StepNames.Length];

        switch (_status)
        {
            case OrderStatus.Cancelled:
                Array.Fill(states, StepState.Future);
                states[0] = StepState.Problem;
                labels[0] = "Đã hủy";
                break;

            case OrderStatus.Failed:
            case OrderStatus.Returned:
                for (var i = 0; i < 4; i++) states[i] = StepState.Done;
                states[4] = StepState.Problem;
                labels[4] = _status.ToDisplayName();
                break;

            case OrderStatus.Delivered:
                Array.Fill(states, StepState.Done);
                break;

            default:
                var current = _status switch
                {
                    OrderStatus.Pending => 0,
                    OrderStatus.Assigned => 1,
                    OrderStatus.PickedUp => 2,
                    _ => 3
                };
                for (var i = 0; i < states.Length; i++)
                    states[i] = i < current ? StepState.Done : i == current ? StepState.Current : StepState.Future;
                break;
        }

        return states;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var states = ComputeStates(out var labels);
        const float margin = 70f;
        const float radius = 13f;
        const float lineY = 30f;
        var spacing = (Width - margin * 2) / (states.Length - 1);

        // Đường nối giữa các bước
        for (var i = 0; i < states.Length - 1; i++)
        {
            var passed = states[i] == StepState.Done && states[i + 1] != StepState.Future;
            var color = passed ? (states[i + 1] == StepState.Problem ? FlatTheme.Danger : FlatTheme.Primary) : FlatTheme.Border;
            using var pen = new Pen(color, 4f);
            g.DrawLine(pen, margin + spacing * i + radius, lineY, margin + spacing * (i + 1) - radius, lineY);
        }

        using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

        for (var i = 0; i < states.Length; i++)
        {
            var x = margin + spacing * i;
            var (fill, glyph, textColor) = states[i] switch
            {
                StepState.Done => (i == 4 ? FlatTheme.Success : FlatTheme.Primary, "✓", FlatTheme.TextPrimary),
                StepState.Current => (FlatTheme.Primary, "●", FlatTheme.Primary),
                StepState.Problem => (FlatTheme.Danger, "✕", FlatTheme.Danger),
                _ => (FlatTheme.Border, "", FlatTheme.TextMuted)
            };

            if (states[i] == StepState.Current)
            {
                using var halo = new SolidBrush(Color.FromArgb(60, FlatTheme.Primary));
                g.FillEllipse(halo, x - radius - 6, lineY - radius - 6, (radius + 6) * 2, (radius + 6) * 2);
            }

            using (var brush = new SolidBrush(fill))
                g.FillEllipse(brush, x - radius, lineY - radius, radius * 2, radius * 2);

            if (glyph.Length > 0)
                g.DrawString(glyph, GlyphFont, Brushes.White, new RectangleF(x - radius, lineY - radius, radius * 2, radius * 2), centered);

            using var textBrush = new SolidBrush(textColor);
            var font = states[i] is StepState.Current or StepState.Problem ? FlatTheme.BoldFont : Font;
            g.DrawString(labels[i], font, textBrush, new RectangleF(x - spacing / 2, lineY + radius + 8, spacing, 24), centered);
        }
    }
}
