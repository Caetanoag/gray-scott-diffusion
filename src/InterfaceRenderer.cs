using System.Numerics;
using Raylib_cs;

public sealed class InterfaceRenderer : IDisposable
{
    private readonly Font font;

    private readonly Color background = new(24, 24, 27, 255);
    private readonly Color secondary = new(180, 180, 230, 255);

    public int HeaderHeight { get; }
    public int FooterHeight { get; }

    public InterfaceRenderer(
        string fontPath,
        int headerHeight = 80,
        int footerHeight = 60
    )
    {
        HeaderHeight = headerHeight;
        FooterHeight = footerHeight;

        font = Raylib.LoadFontEx(fontPath, 32, null!, 0);

        Raylib.SetTextureFilter(
            font.Texture, TextureFilter.Bilinear
        );
    }

    private void DrawText(
        string text,
        float x,
        float y,
        float size,
        Color color
    )
    {
        Raylib.DrawTextEx(
            font,
            text,
            new Vector2(x, y),
            size,
            1f,
            color
        );
    }
    private void DrawFooter(int width, int height, int rows, int columns, float dt, int stepsPerFrame)
    {
        int footerY = height - FooterHeight;
        Raylib.DrawRectangle(
            0, footerY, width, FooterHeight, background
        );

        DrawText(
            $"Grid: {columns}x{rows} | dt: {dt:F1} | Steps: {stepsPerFrame}",
            20, footerY + 9, 20, secondary
        );

        DrawText(
            "[R] Reset  [LMB] Inject  [LEFT/RIGHT] Preset",
            20, footerY + 34, 16, Color.White
        );
        DrawText("[G] Toggle Gradient | [C] Change Pallete",
            width - 400, footerY + 9, 20, secondary
        );
    }
    private void DrawHeader(int width, GrayScottPreset preset)
    {
        Raylib.DrawRectangle(
            0, 0, width, HeaderHeight, background
        );

        DrawText(
            "Gray-Scott Diffusion",
            20, 14, 26, Color.White
        );

        DrawText(
            $"{preset.Name} | F: {preset.Feed:F4} | K: {preset.Kill:F4}",
            20, 48, 20, secondary
        );

        string fps = $"{Raylib.GetFPS()} FPS";
        float fpsWidth = Raylib.MeasureTextEx(font, fps, 20f, 1f).X;
    

        DrawText(
            fps, width - fpsWidth - 20,
            16, 20, Color.Green
        );
    }
    public void Draw(
        GrayScottPreset preset,
        int rows,
        int columns,
        float dt,
        int stepsPerFrame
    )
    {
        int width = Raylib.GetScreenWidth();
        int height = Raylib.GetScreenHeight();
        DrawHeader(width, preset);
        DrawFooter(width, height, rows, columns, dt, stepsPerFrame);    
    }

    public void Dispose()
    {
        Raylib.UnloadFont(font);
    }
}