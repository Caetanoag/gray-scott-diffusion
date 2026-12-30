using System.Numerics;
using Raylib_cs;

public class SimulationRenderer
{
    private readonly Color[] pixels;
    private readonly Texture2D texture;
    private readonly int rows;
    private readonly int columns;
    public float Threshold { get; set; } = 0.2f;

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
                float intensity =
        b > 0.2f ? 1f : 0f;
                Color color = new(intensity, intensity, intensity);
                int index = r * columns + c;

                pixels[index] = color;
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