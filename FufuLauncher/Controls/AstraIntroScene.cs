using System.Numerics;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Brushes;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.Text;
using Windows.Foundation;
using Windows.UI;
using static System.MathF;

namespace FufuLauncher.Controls;

/// <summary>The launch ident is drawn in logical units, independent of refresh rate and DPI.</summary>
internal sealed class AstraIntroScene : IDisposable
{
    public const float RevealAt = 1.48f;
    public const float Duration = 2.06f;

    private const int Rose = 0xffa9cc;
    private const int Ice = 0xbfa6ff;
    private const int Pearl = 0xfff4ee;
    private static readonly Vector2 Focus = new(0, -62);
    private readonly CanvasGeometry _star;
    private readonly CanvasTextFormat _title = Label("Georgia", 59);
    private readonly CanvasTextFormat _caption = Label("Segoe UI Semibold", 12);
    private readonly record struct Spark(Vector2 Position, float Depth, float Phase);
    private readonly Spark[] _dust = new Spark[260];

    public AstraIntroScene(ICanvasResourceCreator device)
    {
        using var path = new CanvasPathBuilder(device);
        path.BeginFigure(0, -1);
        path.AddCubicBezier(new(.1f, -.23f), new(.23f, -.1f), new(1, 0));
        path.AddCubicBezier(new(.23f, .1f), new(.1f, .23f), new(0, 1));
        path.AddCubicBezier(new(-.1f, .23f), new(-.23f, .1f), new(-1, 0));
        path.AddCubicBezier(new(-.23f, -.1f), new(-.1f, -.23f), new(0, -1));
        path.EndFigure(CanvasFigureLoop.Closed);
        _star = CanvasGeometry.CreatePath(path);
        var random = new Random(731);
        for (int i = 0; i < _dust.Length; i++)
        {
            var pos = new Vector2(random.Next(-940, 941), random.Next(-520, 601));
            _dust[i] = new Spark(pos, random.NextSingle(), random.NextSingle() * Tau);
        }
    }

    private static CanvasTextFormat Label(string font, float size) => new()
    {
        FontFamily = font, FontSize = size, HorizontalAlignment = CanvasHorizontalAlignment.Center,
        VerticalAlignment = CanvasVerticalAlignment.Center, WordWrapping = CanvasWordWrapping.NoWrap
    };

    public void Dispose()
    {
        _star.Dispose();
        _title.Dispose();
        _caption.Dispose();
    }

    private static Color Tint(int rgb, float opacity = 1) =>
        Color.FromArgb((byte)(255 * Math.Clamp(opacity, 0, 1)), (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    private static float Smooth(float t, float start, float end)
    {
        float x = Math.Clamp((t - start) / (end - start), 0, 1);
        return x * x * (3 - 2 * x);
    }

    public static float OpacityAt(float t) => 1 - Smooth(t, RevealAt, Duration);

    public void Draw(CanvasDrawingSession ds, float width, float height, float t)
    {
        if (width <= 0 || height <= 0) return;
        float scale = Min(width / 1120, height / 720);
        var previous = ds.Transform;
        ds.Transform = Matrix3x2.CreateScale(scale) * Matrix3x2.CreateTranslation(width / 2, height / 2);
        ds.Clear(Tint(0x0c081d));
        float arrival = Smooth(t, .02f, .65f);
        float flare = Exp(-Pow((t - .65f) / .165f, 2));
        float departure = 1 - OpacityAt(t);
        Glow(ds, new(-405 + 75 * t, -230), 790, 540, 0x6737ac, .36f);
        Glow(ds, new(412 - 50 * t, 174), 680, 580, 0xa13c77, .26f);
        Glow(ds, Focus, 415, 315, 0x9052c3, .21f + .22f * arrival);
        DrawSilk(ds, t);
        DrawDust(ds, t, arrival, departure);
        DrawOrbit(ds, t, arrival, departure, 0);
        DrawOrbit(ds, t, arrival, departure, 1);
        DrawCrest(ds, t, arrival, flare, departure);
        DrawWord(ds, "ASTRA", _title, 101, 60, .42f, t, Pearl, departure);
        DrawWord(ds, "LAUNCHER", _caption, 158, 15, .61f, t, 0xffd4e8, departure);
        float rules = Smooth(t, .68f, 1.11f) * (1 - departure);
        for (int side = -1; side <= 1; side += 2)
        {
            ds.DrawLine(side * 77, 158, side * (77 + 46 * rules), 158, Tint(Rose, .6f * rules), .9f);
            Star(ds, new(side * 131, 158), 4 * rules, 0, Tint(Pearl, rules));
        }
        ds.Transform = previous;
    }

    private static void Glow(CanvasDrawingSession ds, Vector2 center, float rx, float ry, int color, float alpha)
    {
        if (alpha < .005f) return;
        using var gradient = new CanvasRadialGradientBrush(ds, Tint(color, alpha), Tint(color, 0))
        {
            Center = center, RadiusX = rx, RadiusY = ry
        };
        ds.FillEllipse(center, rx, ry, gradient);
    }

    private void Star(CanvasDrawingSession ds, Vector2 center, float size, float radians, Color color)
    {
        if (size < .1f) return;
        var world = ds.Transform;
        ds.Transform = Matrix3x2.CreateScale(size) * Matrix3x2.CreateRotation(radians)
            * Matrix3x2.CreateTranslation(center) * world;
        ds.FillGeometry(_star, color);
        ds.Transform = world;
    }

    private static void DrawSilk(CanvasDrawingSession ds, float t)
    {
        // Two fans of hairline curves drift across the outer field, clear of the lettering.
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 19; i++)
            {
                float k = i / 18f;
                float lift = 50 * Sin(1.65f * t + k + side);
                using var curve = new CanvasPathBuilder(ds);
                curve.BeginFigure(side * 1120, -350 + k * 510);
                curve.AddCubicBezier(new(side * 576, 480 - 650 * k + lift),
                    new(side * 360, -90 + k * 290 - lift), new(side * 63, 560));
                curve.EndFigure(CanvasFigureLoop.Open);
                using var line = CanvasGeometry.CreatePath(curve);
                ds.DrawGeometry(line, Tint(side > 0 ? Rose : Ice, .025f + .11f * Pow(1 - k, 3)), .95f);
            }
        }
    }

    private void DrawDust(CanvasDrawingSession ds, float t, float arrival, float departure)
    {
        for (int i = 0; i < _dust.Length; i++)
        {
            var s = _dust[i];
            float z = s.Depth;
            Vector2 p = Focus + s.Position * (1 + z * (.48f * (1 - arrival) + .07f * t + departure));
            p.Y -= z * t * 10;
            float shine = .59f + .37f * Sin(4 * t + s.Phase);
            float alpha = shine * (.33f + .67f * z) * Smooth(s.Position.Length(), 125, 265);
            int tint = i % 3 == 0 ? Rose : Pearl;
            if (i % 11 == 0)
            {
                Glow(ds, p, 14, 14, tint, alpha * .32f);
                Star(ds, p, 2 + 5 * shine, .1f, Tint(tint, alpha));
            }
            else ds.FillCircle(p, .45f + z * .95f, Tint(tint, alpha));
        }
    }

    private void DrawOrbit(CanvasDrawingSession ds, float t, float arrival, float departure, int index)
    {
        float side = index == 0 ? 1 : -1;
        int tint = index == 0 ? Rose : Ice;
        float spin = 1 - Pow(1 - Min(t / 1.65f, 1), 3);
        float angle = .4f + 6.5f * spin + index * PI + t * .35f;
        float radius = 155 + 540 * (1 - arrival) + 560 * departure * departure;
        var orbit = Matrix3x2.CreateRotation(-.32f * side + .1f * (t - 1));
        Vector2 Position(float a) => Focus + Vector2.Transform(
            new Vector2(radius * Cos(a), radius * .315f * Sin(a)), orbit);
        var head = Position(angle);
        var last = head;
        for (int i = 1; i <= 90; i++)
        {
            float k = i / 90f;
            var next = Position(angle - 5.98f * k);
            float energy = (1 - k) * (1 - k);
            ds.DrawLine(last, next, Tint(tint, .095f * energy), 1 + 5 * energy);
            ds.DrawLine(last, next, Tint(tint, .12f + .82f * energy), .75f + 1.15f * energy);
            if (i % 4 == 1)
            {
                float distance = 10 * Sin(i * 48) * k;
                ds.FillCircle(next + new Vector2(distance, distance * side), 1.35f * (1 - k), Tint(Pearl, energy));
            }
            last = next;
        }
        Glow(ds, head, 32, 32, tint, .43f);
        Glow(ds, head, 11, 11, tint, .8f);
        Star(ds, head, 9, 0, Tint(Pearl));
    }

    private void DrawCrest(CanvasDrawingSession ds, float t, float arrival, float flare, float departure)
    {
        float r = 99 * (.5f + .5f * arrival + departure * 4);
        ds.DrawCircle(Focus, r, Tint(Rose, .42f * arrival), .9f);
        ds.DrawCircle(Focus, r + 6, Tint(Ice, .21f * arrival), .8f);
        for (int i = 0; i < 72; i++)
        {
            float a = i * Tau / 72 + .38f * (1 - arrival);
            var v = new Vector2(Cos(a), Sin(a));
            ds.DrawLine(Focus + v * (r + 10), Focus + v * (r + (i % 9 == 0 ? 19 : 12)),
                Tint(Pearl, arrival * (i % 9 == 0 ? .78f : .35f)), 1);
        }
        Glow(ds, Focus, 166, 166, Rose, .15f + .27f * arrival);
        Glow(ds, Focus, 92, 92, Rose, .26f + .38f * arrival);
        Glow(ds, Focus, 285 + flare * 375, 2 + flare * 6, 0xffc3e9, .19f + .72f * flare);
        Glow(ds, Focus, 490, 39, 0xffaedc, .39f * flare);
        float size = (5 + 63 * arrival + 14 * flare) * (1 + 2.8f * departure * departure);
        float rotation = -1.32f * (1 - arrival) + .45f * departure;
        Star(ds, Focus, size * .76f, PI / 4 - rotation, Tint(0xffc4db, .75f * arrival));
        Star(ds, Focus, size * 1.15f, rotation, Tint(Rose, .52f));
        Star(ds, Focus, size, rotation, Tint(Pearl));
        Glow(ds, Focus, 54, 54, Pearl, .98f);
        Star(ds, Focus, size * .34f, rotation, Tint(0xb35693, .88f * arrival));
        Star(ds, Focus, size * .18f, rotation, Tint(Pearl));
    }

    private static void DrawWord(CanvasDrawingSession ds, string text, CanvasTextFormat format,
        float y, float spacing, float start, float t, int color, float departure)
    {
        for (int i = 0; i < text.Length; i++)
        {
            float delay = start + .029f * i;
            float reveal = Smooth(t, delay, delay + .35f);
            if (reveal <= 0) continue;
            float x = (i - (text.Length - 1) / 2f) * spacing * (1.13f - .13f * reveal + .3f * departure);
            float top = y - 50 + (1 - reveal) * 19;
            ds.DrawText(text[i].ToString(), new Rect(x - 50, top, 100, 100),
                Tint(color, reveal * (1 - departure)), format);
        }
    }
}
