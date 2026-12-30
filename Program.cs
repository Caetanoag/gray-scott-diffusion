using System.Numerics;
using Raylib_cs;

Raylib.InitWindow(864, 1080, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(0);


float dt = 1.0f;
int scale = 5;
int rows = Raylib.GetScreenHeight() / scale;
int columns = Raylib.GetScreenWidth() / scale;


float[,] kernel =
{
    { 0.05f,  0.2f, 0.05f },
    { 0.20f, -1.0f, 0.20f },
    { 0.05f,  0.2f, 0.05f }
};


const int MOUSE_RADIUS = 3;
const int STEPS_PER_FRAME = 1;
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
        Vector2.Zero,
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
        simulation.Reset(SeedMode.Center);
    }
    if (Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        Vector2 center = Raylib.GetMousePosition() / scale;
        int cx = (int)center.X;
        int cy = (int)center.Y;
        simulation.Inject(cx, cy, MOUSE_RADIUS);
    }
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Draw();
    Raylib.DrawFPS(10, 10);
    Raylib.EndDrawing();
}

Raylib.UnloadTexture(fluidRendering);
Raylib.CloseWindow();