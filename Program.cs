using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(864, 1080, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(60);

Random random = new Random(42);

float fDiffusion = 1.0f;
float sDiffusion = 0.5f;

float f = 0.055f;
float killingFactor = 0.062f;
float dt = 1.0f;
int scale = 4;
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
            firstFluid[r, c] = 1;
            secondFluid[r, c] = 0;
            if (random.NextSingle()*100 < 5)
            {
                secondFluid[r,c] = 1;
            }

        }
    }
}
void Draw()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            Raylib.DrawRectangle(c * scale, r * scale, scale, scale, new Color(firstFluid[r, c], secondFluid[r, c], 0));
        }
    }
}
int Wrap(int v, int limit)
{
    return (v + limit) % limit;
}
void Update()
{
    float edgeFactor = 0.05f;
    float sideFactor = 0.2f;

    if(!(Math.Abs((edgeFactor*4 + sideFactor*4) - 1) < 1e-6f))
    {
        Console.WriteLine("The factors must add to 1");
        return;
    }
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            firstFluidNextIteration[r, c] = firstFluid[r, c];
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r - 1, rows), Wrap(c - 1, columns)] * fDiffusion * edgeFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r - 1, rows), Wrap(c + 1, columns)] * fDiffusion * edgeFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r + 1, rows), Wrap(c - 1, columns)] * fDiffusion * edgeFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r + 1, rows), Wrap(c + 1, columns)] * fDiffusion * edgeFactor;

            firstFluidNextIteration[r, c] += firstFluid[Wrap(r - 1, rows), Wrap(c, columns)] * fDiffusion * sideFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r + 1, rows), Wrap(c, columns)] * fDiffusion * sideFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r, rows), Wrap(c - 1, columns)] * fDiffusion * sideFactor;
            firstFluidNextIteration[r, c] += firstFluid[Wrap(r, rows), Wrap(c + 1, columns)] * fDiffusion * sideFactor;

            firstFluidNextIteration[r, c] += -1 * firstFluid[r, c] * fDiffusion;
            firstFluidNextIteration[r, c] -= firstFluid[r, c] * secondFluid[r, c] * secondFluid[r, c];
            firstFluidNextIteration[r, c] += f * (1 - firstFluid[r, c]);
            firstFluidNextIteration[r, c] =
                            firstFluid[r, c] + dt *
                            (firstFluidNextIteration[r, c] - firstFluid[r, c]);
            }
    }
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            secondFluidNextIteration[r, c] = secondFluid[r, c];
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r - 1, rows), Wrap(c - 1, columns)] * sDiffusion * edgeFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r - 1, rows), Wrap(c + 1, columns)] * sDiffusion * edgeFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r + 1, rows), Wrap(c - 1, columns)] * sDiffusion * edgeFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r + 1, rows), Wrap(c + 1, columns)] * sDiffusion * edgeFactor;

            secondFluidNextIteration[r, c] += secondFluid[Wrap(r - 1, rows), Wrap(c, columns)] * sDiffusion * sideFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r + 1, rows), Wrap(c, columns)] * sDiffusion * sideFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r, rows), Wrap(c - 1, columns)] * sDiffusion * sideFactor;
            secondFluidNextIteration[r, c] += secondFluid[Wrap(r, rows), Wrap(c + 1, columns)] * sDiffusion * sideFactor;

            secondFluidNextIteration[r, c] += -1 * secondFluid[r, c] * sDiffusion;
            secondFluidNextIteration[r, c] += firstFluid[r, c] * secondFluid[r, c] * secondFluid[r, c];
            secondFluidNextIteration[r, c] -=(f + killingFactor) * secondFluid[r, c];
            secondFluidNextIteration[r, c] =
    secondFluid[r, c] + dt *
    (secondFluidNextIteration[r, c] - secondFluid[r, c]);
        
        }
    }
    
    (firstFluid, firstFluidNextIteration) =
    (firstFluidNextIteration, firstFluid);

(secondFluid, secondFluidNextIteration) =
    (secondFluidNextIteration, secondFluid);
}


Setup();
while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Update();
    Draw();
    if (Raylib.IsKeyPressed(KeyboardKey.R))
    {
        Setup();
    }
    Raylib.EndDrawing();
}

Raylib.CloseWindow();