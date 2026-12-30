using System.Numerics;
using Raylib_cs;

Raylib.InitWindow(864, 1080, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(0);

InterfaceRenderer hud = new(
    "assets/fonts/michroma/Michroma-Regular.ttf"
);

const float DT = 1.0f;
const int SCALE = 5;
const int MOUSE_RADIUS = 3;
const int STEPS_PER_FRAME = 2;

int presetIndex = 4;
int paletteIndex = 0;
int screenWidth = Raylib.GetScreenWidth();
int screenHeight = Raylib.GetScreenHeight();

int rows = (
    screenHeight - hud.HeaderHeight - hud.FooterHeight
) / SCALE;

int columns = screenWidth / SCALE;

Vector2 simulationOrigin = new(
    (screenWidth - columns * SCALE) / 2f,
    hud.HeaderHeight
);

float[,] kernel =
{
    { 0.04f,  0.21f, 0.04f },
    { 0.21f, -1.00f, 0.21f },
    { 0.04f,  0.21f, 0.04f }
};

SimulationRenderer renderer = new(rows, columns);
renderer.Palette = ColorPalettes.All[paletteIndex];
GrayScott simulation = new(
    rows, columns, GrayScottPresets.All[presetIndex], kernel
);

void ChangePreset(int direction)
{
    int count = GrayScottPresets.All.Length;

    presetIndex = (presetIndex + direction + count) % count;

    simulation = new(
        rows, columns, GrayScottPresets.All[presetIndex], kernel
    );
}
void SwitchPallete()
{
    paletteIndex = (paletteIndex + 1) % ColorPalettes.All.Length;

    renderer.Palette = ColorPalettes.All[paletteIndex];
}
void ToggleGradientRenderingMode()
{
    renderer.Mode = renderer.Mode == RenderMode.Binary
        ? RenderMode.Gradient
        : RenderMode.Binary;
}
void HandleInput()
{
    if (Raylib.IsKeyPressed(KeyboardKey.R))
        simulation.Reset();

    if (Raylib.IsKeyPressed(KeyboardKey.Right))
        ChangePreset(1);

    if (Raylib.IsKeyPressed(KeyboardKey.Left))
        ChangePreset(-1);
    if (Raylib.IsKeyPressed(KeyboardKey.C))
        SwitchPallete();
    if (Raylib.IsKeyPressed(KeyboardKey.G))
        ToggleGradientRenderingMode();
    if (Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        Vector2 center =
            (Raylib.GetMousePosition() - simulationOrigin) / SCALE;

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
}

while (!Raylib.WindowShouldClose())
{
    HandleInput();

    for (int step = 0; step < STEPS_PER_FRAME; step++)
        simulation.Update(DT);

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    renderer.Draw(simulation, simulationOrigin, SCALE);

    hud.Draw(
        GrayScottPresets.All[presetIndex],
        rows,
        columns,
        DT,
        STEPS_PER_FRAME,
        renderer.Palette,
        renderer.Mode
    );

    Raylib.EndDrawing();
}

renderer.Dispose();
hud.Dispose();

Raylib.CloseWindow();