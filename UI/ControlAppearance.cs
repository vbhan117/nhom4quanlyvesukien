using System.Drawing.Drawing2D;

namespace QuanLyVeSuKien.UI;

internal static class ControlAppearance
{
    public static void Round(Control control, int radius)
    {
        void UpdateShape()
        {
            int scaledRadius = radius * control.DeviceDpi / 96;
            if (control.ClientSize.Width <= 2 * scaledRadius || control.ClientSize.Height <= 2 * scaledRadius)
                return;
            using var shape = RoundedOutline(control.ClientSize.Width, control.ClientSize.Height, scaledRadius);
            control.Region = new Region(shape);
        }

        control.SizeChanged += (_, _) => UpdateShape();
        control.HandleCreated += (_, _) => UpdateShape();
        UpdateShape();
    }

    public static void StyleAction(Button button, bool primary)
    {
        button.FlatAppearance.MouseOverBackColor = primary
            ? Color.FromArgb(9, 85, 83)
            : Color.FromArgb(203, 228, 220);
        button.FlatAppearance.MouseDownBackColor = primary
            ? Color.FromArgb(7, 69, 68)
            : Color.FromArgb(185, 216, 207);
        Round(button, 8);
    }

    public static void StyleInput(Panel frame, TextBox input)
    {
        Round(frame, 9);
        input.GotFocus += (_, _) => frame.Invalidate();
        input.LostFocus += (_, _) => frame.Invalidate();
        frame.Paint += (_, e) =>
        {
            int radius = 9 * frame.DeviceDpi / 96;
            if (frame.ClientSize.Width <= 2 * radius || frame.ClientSize.Height <= 2 * radius)
                return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = RoundedOutline(frame.ClientSize.Width - 1, frame.ClientSize.Height - 1, radius);
            using var pen = new Pen(input.Focused ? Color.FromArgb(14, 104, 103) : Color.FromArgb(180, 198, 190),
                input.Focused ? 2F : 1F);
            e.Graphics.DrawPath(pen, path);
        };
    }

    private static GraphicsPath RoundedOutline(int width, int height, int radius)
    {
        var path = new GraphicsPath();
        int diameter = 2 * radius;
        path.AddArc(0, 0, diameter, diameter, 180, 90);
        path.AddArc(width - diameter, 0, diameter, diameter, 270, 90);
        path.AddArc(width - diameter, height - diameter, diameter, diameter, 0, 90);
        path.AddArc(0, height - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
