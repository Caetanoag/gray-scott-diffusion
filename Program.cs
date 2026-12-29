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
int scale = 10;
int rows = Raylib.GetScreenHeight() / scale;
int columns = Raylib.GetScreenWidth() / scale;

float[,] firstFluid = new float[rows, columns];
float[,] secondFluid = new float[rows, columns];

float[,] firstFluidNextIteration = new float[rows, columns];
float[,] secondFluidNextIteration = new float[rows, columns];


float[,] kernel =
{
    { 0.05f,  0.2f, 0.05f },
    { 0.20f, -1.0f, 0.20f },
    { 0.05f,  0.2f, 0.05f }
};
float Laplacian(float[,] fluid, int r, int c)
{
    float result = 0f;

    for (int kr = 0; kr < 3; kr++)
    {
        for (int kc = 0; kc < 3; kc++)
        {
            int row = Wrap(r + kr - 1, rows);
            int col = Wrap(c + kc - 1, columns);

            result += fluid[row, col] * kernel[kr, kc];
        }
    }

    return result;
}
void Setup()
{
    for (var r = 0; r < rows; r++)
    {
        for (var c = 0; c < columns; c++)
        {
            firstFluid[r, c] = 1;
            secondFluid[r, c] = 0;
            if (random.NextSingle() * 100 < 5)
            {
                secondFluid[r, c] = 1;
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
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < columns; c++)
        {
            float a = firstFluid[r, c];
            float b = secondFluid[r, c];

            float reaction = a * b * b;

            float diffusionA = fDiffusion * Laplacian(firstFluid, r, c);
            float diffusionB = sDiffusion * Laplacian(secondFluid, r, c);

            firstFluidNextIteration[r, c] = a + dt * (
                diffusionA - reaction + f * (1 - a)
            );

            secondFluidNextIteration[r, c] = b + dt * (
                diffusionB + reaction - (f + killingFactor) * b
            );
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