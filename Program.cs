using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(800, 600, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(60);

Random random = new Random(42);

int scale = 20;
int rows = Raylib.GetScreenHeight() / scale;
int columns = Raylib.GetScreenWidth() / scale;

float[,] firstFluid = new float[rows, columns];
float[,] secondFluid = new float[rows, columns];

float[,] firstFluidNextIteration = new float[rows, columns];
float[,] secondFluidNextIteration = new float[rows, columns];

void Setup()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            firstFluid[r,c] = random.NextSingle();
            secondFluid[r,c] = random.NextSingle();
            
        }
    }
}
void Draw()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            Raylib.DrawRectangle(c * scale, r * scale, scale, scale, new Color(firstFluid[r,c],secondFluid[r,c], 0));
        }
    }
}
// void Update()
// {

// }


Setup();
while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    Draw();
    Raylib.EndDrawing();
}

Raylib.CloseWindow();