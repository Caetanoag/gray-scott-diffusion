using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(800, 600, "Gray-Scott Diffusion");
Raylib.SetTargetFPS(60);

var position = new Vector2(400, 300);

while (!Raylib.WindowShouldClose())
{
    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);

    Raylib.DrawCircleV(position, 50, Color.White);

    Raylib.EndDrawing();
}

Raylib.CloseWindow();