using System.Numerics;
using Raylib_cs;

Raylib.InitWindow(864, 1080, "Gray-Scott Diffusion");
Font michroma = Raylib.LoadFontEx(
    "assets/fonts/michroma/Michroma-Regular.ttf",
    32,
    null!,
    0
);

Raylib.SetTextureFilter(michroma.Texture, TextureFilter.Bilinear);
Raylib.SetTargetFPS(0);


float dt = 1.0f;
int scale = 5;
const int HEADER_HEIGHT = 80;
const int FOOTER_HEIGHT = 60;

int screenWidth = Raylib.GetScreenWidth();
int screenHeight = Raylib.GetScreenHeight();

int rows = (screenHeight - HEADER_HEIGHT - FOOTER_HEIGHT) / scale;
int columns = screenWidth / scale;

Vector2 simulationOrigin = new(
    (screenWidth - columns * scale) / 2f,
    HEADER_HEIGHT
);

float[,] kernel =
{
    { 0.04f,  0.21f, 0.04f },
    { 0.21f, -1.0f, 0.21f },
    { 0.04f,  0.21f, 0.04f }
};


const int MOUSE_RADIUS = 3;
const int STEPS_PER_FRAME = 2;
int presetIndex = 4;


Color[] pixels = new Color[rows * columns];

Image image = Raylib.GenImageColor(columns, rows, Color.Black);
Texture2D fluidRendering = Raylib.LoadTextureFromImage(image);

Raylib.UnloadImage(image);

Raylib.SetTextureFilter(fluidRendering, TextureFilter.Point);
GrayScott simulation = new(
    rows,
    columns,
    GrayScottPresets.All[presetIndex],
    kernel
);
void DrawText(string text, float x, float y, float size, Color color)
{
    Raylib.DrawTextEx(
        michroma,
        text,
        new Vector2(x, y),
        size,
        1f,
        color
    );
}
void DrawInterface()
{
    GrayScottPreset preset = GrayScottPresets.All[presetIndex];

    Color background = new(24, 24, 27, 255);
    Color secondary = new(160, 160, 170, 255);

    int footerY = screenHeight - FOOTER_HEIGHT;

    Raylib.DrawRectangle(
        0, 0, screenWidth, HEADER_HEIGHT, background
    );

    DrawText(
        "Gray-Scott Diffusion",
        20, 14, 26, Color.White
    );

    DrawText(
        $"{preset.Name} | F: {preset.Feed:F4} | K: {preset.Kill:F4}",
        20, 48, 16, secondary
    );

    string fps = $"{Raylib.GetFPS()} FPS";
    float fpsWidth = Raylib.MeasureTextEx(michroma, fps, 20f, 1f).X;

    DrawText(
        fps,
        screenWidth - fpsWidth - 20,
        16, 20, Color.Green
    );

    Raylib.DrawRectangle(
        0, footerY, screenWidth, FOOTER_HEIGHT, background
    );

    DrawText(
        $"Grid: {columns}x{rows} | dt: {dt:F1} | Steps: {STEPS_PER_FRAME}",
        20, footerY + 9, 16, secondary
    );

    DrawText(
        "[R] Reset    [LMB] Inject",
        20, footerY + 34, 16, Color.White
    );
}
void Draw()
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
    Raylib.UpdateTexture(fluidRendering, pixels);
    Raylib.DrawTextureEx(
        fluidRendering,
        simulationOrigin,
        0f,
        scale,
        Color.White
    );
}

while (!Raylib.WindowShouldClose())
{
    for (int step = 0; step < STEPS_PER_FRAME; step++)
    {
        simulation.Update(dt);

    }

    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        simulation.Reset(SeedMode.Random);
    }
    if (Raylib.IsKeyPressed(KeyboardKey.Right))
    {
        presetIndex = (presetIndex + 1)
            % GrayScottPresets.All.Length;

        simulation = new(
            rows,
            columns,
            GrayScottPresets.All[presetIndex],
            kernel
        );
    }
    if (Raylib.IsKeyPressed(KeyboardKey.Left))
    {
        presetIndex = (presetIndex - 1 + GrayScottPresets.All.Length)
            % GrayScottPresets.All.Length;

        simulation = new(
            rows,
            columns,
            GrayScottPresets.All[presetIndex],
            kernel
        );
    }
    if (Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        Vector2 center =
            (Raylib.GetMousePosition() - simulationOrigin) / scale;

        if (center.X >= 0 && center.X < columns &&
            center.Y >= 0 && center.Y < rows)
        {
            simulation.Inject(
                (int)center.X,
                (int)center.Y,
                MOUSE_RADIUS
            );
        }
    }
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Draw();
    DrawInterface();
    Raylib.EndDrawing();
}

Raylib.UnloadTexture(fluidRendering);
Raylib.UnloadFont(michroma);
Raylib.CloseWindow();