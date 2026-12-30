using Raylib_cs;

Raylib.InitWindow(864, 1080, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(60);

Random random = new Random(42);

float fDiffusion = 1.0f;
float sDiffusion = 0.5f;

float f = 0.055f;
float killingFactor = 0.062f;
float dt = 1.0f;
int scale = 3;
int rows = Raylib.GetScreenHeight() / scale;
int columns = Raylib.GetScreenWidth() / scale;


float[,] kernel =
{
    { 0.05f,  0.2f, 0.05f },
    { 0.20f, -1.0f, 0.20f },
    { 0.05f,  0.2f, 0.05f }
};


GrayScott simulation = new GrayScott(rows, columns, killingFactor, f, fDiffusion, sDiffusion, kernel);

void Draw()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            Raylib.DrawRectangle(c * scale, r * scale, scale, scale, new Color(simulation.FluidA[r,c], simulation.FluidB[r,c], 0.0f));
        }
    }
}

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    simulation.Update(dt);
    Draw();
    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        simulation = new GrayScott(rows, columns, killingFactor, f, fDiffusion, sDiffusion, kernel);

    }
    Raylib.EndDrawing();
}

Raylib.CloseWindow();