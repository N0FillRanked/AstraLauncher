using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;

namespace FufuLauncher.Services;

internal static class IslandPainter
{
    public static Bitmap Draw(float scale, float open, DateTime time, int? fps)
    {
        float width = 72 + 228 * open;
        float height = 19 + 17 * open;
        var result = new Bitmap((int)Math.Ceiling(width * scale), (int)Math.Ceiling(height * scale),
            PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(result);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.ScaleTransform(scale, scale);
        using var pill = new GraphicsPath();
        float diameter = height - 2;
        pill.AddArc(1, 1, diameter, diameter, 90, 180);
        pill.AddArc(width - diameter - 1, 1, diameter, diameter, 270, 180);
        pill.CloseFigure();
        using var glass = new LinearGradientBrush(new RectangleF(0,0,width,height),
            Color.FromArgb(173, 32, 25, 42), Color.FromArgb(153, 10, 9, 17), 90f);
        using var rim = new Pen(Color.FromArgb(70, 234, 212, 247), .9f);
        g.FillPath(glass, pill);
        g.DrawPath(rim, pill);
        if (open < .76f) return result;
        int alpha = (int)Math.Clamp((open - .76f) / .24f * 255, 0, 255);
        g.TranslateTransform((width - 300) / 2, (height - 36) / 2);
        using var text = new SolidBrush(Color.FromArgb(alpha, 255, 249, 245));
        using var suffix = new SolidBrush(Color.FromArgb(alpha, 216, 205, 231));
        using var brand = new LinearGradientBrush(new RectangleF(157,0,129,36),
            Color.FromArgb(alpha,255,191,216), Color.FromArgb(alpha,211,189,255), 0f);
        using var divider = new Pen(Color.FromArgb(alpha / 3, 227, 205, 246), .8f);
        using var number = new Font("Segoe UI Semibold", 14.5f, GraphicsUnit.Pixel);
        using var label = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Pixel);
        using var title = new Font("Segoe UI Semibold", 14f, GraphicsUnit.Pixel);
        using var center = new StringFormat {Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center};
        g.DrawString(time.ToString("HH:mm", CultureInfo.InvariantCulture), number, text, 42, 17.5f, center);
        g.DrawString(fps?.ToString(CultureInfo.InvariantCulture) ?? "—", number, text, 98, 17.5f, center);
        g.DrawString("FPS", label, suffix, 132, 18.5f, center);
        g.DrawLine(divider, 158, 11, 158, 25);
        g.DrawString("Astra Launcher", title, brand, 226, 17.5f, center);
        return result;
    }
}

