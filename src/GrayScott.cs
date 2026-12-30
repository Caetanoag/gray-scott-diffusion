public readonly record struct GrayScottPreset(
    string Name,
    float Feed,
    float Kill,
    float DiffusionA = 1.0f,
    float DiffusionB = 0.5f,
    int SeedRadius = 10,
    int SeedCount = 1
);
public static class GrayScottPresets
{
    public static readonly GrayScottPreset[] All =
    {
        new("Mitosis", 0.0300f, 0.0620f,
            SeedRadius: 5),

        new("Coral", 0.0545f, 0.0620f),

        new("Labyrinth", 0.0290f, 0.0570f,
            SeedRadius: 5, SeedCount: 16),

        new("Worms", 0.0580f, 0.0650f,
            SeedRadius: 5, SeedCount: 16),

        new("Chaotic Spots", 0.0180f, 0.0550f)
    };
}
public enum SeedMode
{
    Empty,
    Random,
    Center,
    Preset
}
public class GrayScott
{
    private readonly int seedCount;
    private readonly int seedRadius;
    public int Rows { get; }
    public int Columns { get; }

    public float[,] FluidA { get; private set; }
    public float[,] FluidB { get; private set; }
    public float[,] FluidANext { get; set; }
    public float[,] FluidBNext { get; set; }

    public readonly float k, f, fluidADiffusion, fluidBDiffusion;

    public readonly float[,] kernel;
    public GrayScott(int rows, int columns, float k, float f, float fluidADiffusion, float fluidBDiffusion, float[,] kernel, int seedRadius = 10, int seedCount = 1)
    {
        this.Rows = rows;
        this.Columns = columns;

        this.k = k;
        this.f = f;
        this.fluidADiffusion = fluidADiffusion;
        this.fluidBDiffusion = fluidBDiffusion;
        this.kernel = kernel;

        this.FluidA = new float[Rows, Columns];
        this.FluidB = new float[Rows, Columns];
        this.FluidANext = new float[Rows, Columns];
        this.FluidBNext = new float[Rows, Columns];
        this.seedRadius = seedRadius;
        this.seedCount = seedCount;
        Reset();
    }
    public GrayScott(int rows, int columns, GrayScottPreset preset, float[,] kernel) : this(
        rows, columns, preset.Kill, preset.Feed, preset.DiffusionA, preset.DiffusionB, kernel, preset.SeedRadius, preset.SeedCount)
    {

    }
    public void Reset(SeedMode mode = SeedMode.Preset, int seed = 42)
    {
        Random random = new(seed);

        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Columns; c++)
            {
                FluidA[r, c] = 1f;
                FluidB[r, c] = 0f;
            }
        }

        if (mode == SeedMode.Preset)
        {
            mode = seedCount > 1
                ? SeedMode.Random
                : SeedMode.Center;
        }

        switch (mode)
        {
            case SeedMode.Center:
                Inject(Columns / 2, Rows / 2, seedRadius);
                break;

            case SeedMode.Random:
                for (int i = 0; i < seedCount; i++)
                {
                    Inject(
                        random.Next(Columns),
                        random.Next(Rows),
                        seedRadius
                    );
                }
                break;
        }
    }
    public void Update(float dt)
    {
        for (int r = 0; r < this.Rows; r++)
        {
            for (int c = 0; c < this.Columns; c++)
            {
                float a = this.FluidA[r, c];
                float b = this.FluidB[r, c];

                float reaction = a * b * b;

                float diffusionA = this.fluidADiffusion * Laplacian(this.FluidA, r, c);
                float diffusionB = this.fluidBDiffusion * Laplacian(this.FluidB, r, c);

                this.FluidANext[r, c] = a + dt * (
                    diffusionA - reaction + f * (1 - a)
                );

                this.FluidBNext[r, c] = b + dt * (
                    diffusionB + reaction - (f + k) * b
                );
            }
        }
        (FluidA, FluidANext) = (FluidANext, FluidA);
        (FluidB, FluidBNext) = (FluidBNext, FluidB);
    }
    public void Inject(int cx, int cy, int radius)
    {
        for (int y = cy - radius; y <= cy + radius; y++)
        {
            for (int x = cx - radius; x <= cx + radius; x++)
            {
                if (x < 0 || x >= this.Columns || y < 0 || y >= this.Rows)
                    continue;
                int dx = x - cx;
                int dy = y - cy;

                if (dx * dx + dy * dy > radius * radius)
                    continue;
                this.FluidA[y, x] = 0;
                this.FluidB[y, x] = 1;
            }
        }
    }
    private int Wrap(int v, int limit)
    {
        return (v + limit) % limit;
    }
    private float Laplacian(float[,] fluid, int r, int c)
    {
        float result = 0f;

        for (int kr = 0; kr < 3; kr++)
        {
            for (int kc = 0; kc < 3; kc++)
            {
                int row = Wrap(r + kr - 1, this.Rows);
                int col = Wrap(c + kc - 1, this.Columns);

                result += fluid[row, col] * kernel[kr, kc];
            }
        }

        return result;
    }
}