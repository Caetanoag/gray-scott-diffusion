using System.Numerics;
using Raylib_cs;

public enum RenderMode
{
    Binary,
    Gradient
}
public readonly record struct ColorPalette(
    string Name,
    Color Background,
    Color Foreground
);
public static class ColorPalettes
{
    public static readonly ColorPalette[] All =
    {
        new("Monochrome", Color.Black, Color.White),
        new("Inverted", Color.White, Color.Black),
        new("Ocean", new(8, 18, 35, 255), new(56, 189, 248, 255)),
        new("Amber", new(25, 15, 5, 255), new(255, 180, 50, 255)),
        new("Violet", new(20, 10, 35, 255), new(180, 140, 255, 255)),
        new("Green & Red", new(255, 0, 0), new(0, 255, 0))
    };
}

public class SimulationRenderer
{
    private readonly Color[] pixels;
    private readonly Texture2D texture;
    private readonly int rows;
    private readonly int columns;
    public float Threshold { get; set; } = 0.2f;
    public ColorPalette Palette { get; set; } = ColorPalettes.All[0];
    public RenderMode Mode { get; set; } = RenderMode.Binary;
    public SimulationRenderer(int rows, int columns)
    {
        this.rows = rows;
        this.columns = columns;
        pixels = new Color[rows * columns];

        Image image = Raylib.GenImageColor(columns, rows, Color.Black);
        texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.SetTextureFilter(texture, TextureFilter.Point);
    }

    public void Draw(GrayScott simulation, Vector2 origin, float scale)
    {
        for (var r = 0; r < rows; r++)
        {
            for (var c = 0; c < columns; c++)
            {

                float b = simulation.FluidB[r, c];

                float intensity = Mode switch
                {
                    RenderMode.Binary => b > Threshold ? 1f : 0f,
                    RenderMode.Gradient => Math.Clamp(b * 2.5f, 0f, 1f),
                    _ => 0f
                };

                pixels[r * columns + c] = Raylib.ColorLerp(
                    Palette.Background,
                    Palette.Foreground,
                    intensity
                );
            }
        }
        Raylib.UpdateTexture(this.texture, pixels);
        Raylib.DrawTextureEx(
            this.texture,
            origin,
            0f,
            scale,
            Color.White
        );
    }
    public void Dispose()
    {
        Raylib.UnloadTexture(texture);
    }
}