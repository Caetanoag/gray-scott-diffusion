using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(800, 600, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(60);

int scale = 20;

int rows = Raylib.GetScreenHeight() / scale;
int columns = Raylib.GetScreenWidth() / scale;

float[,] firstFluid = new float[rows, columns];
float[,] secondFluid = new float[rows, columns];

float[,] firstFluidNextIteration = new float[rows, columns];
float[,] secondFluidNextIteration = new float[rows, columns];

void setup()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            firstFluid[r,c] = 1.0f;
            secondFluid[r,c] = 0.0f;
            firstFluidNextIteration[r,c] = secondFluidNextIteration[r,c] = 0.0f;
            if (Random.Shared.Next(0,100) < 5)
            {
                secondFluid[r,c] = 1.0f;
                firstFluid[r,c] = 0.0f;
            }
        }
    }
}
void draw()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            Raylib.DrawRectangle(c * scale, r * scale, scale, scale, new Color(255 * firstFluid[r,c], 255 * secondFluid[r,c], 0));
        }
    }
}
// void update()
// {

// }


setup();
while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    draw();
    Raylib.EndDrawing();
}

Raylib.CloseWindow();