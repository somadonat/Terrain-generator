using System;
using System.Collections.Generic;
using System.Numerics;

namespace Terrain;

class Program
{
    public static void Main(string[] args)
    {
        const int WIDTH = 64;
        const int HEIGHT = 48;
        const float GRID_SIZE = 8.0f;
        const float AMPLITUDE = 2.4f;
        const float FREQUENCY = .75f;
        char[] shades = { ' ', '.', ',', ';', 'ł', 'H', '#', '■' };

        List<float> vals = new List<float>();

        for (int i = 0; i < HEIGHT; i++)
        {
            for (int j = 0; j < WIDTH; j++)
            {
                float curr = Perlin((float)i * FREQUENCY / GRID_SIZE, (float)j * FREQUENCY / GRID_SIZE) * AMPLITUDE;
                vals.Add(curr);
                if (curr < -0.75f) Console.Write("\x1b[44m  ");
                else if (curr < -0.5f) Console.Write("\x1b[46m  ");
                else if (curr < -0.25f) Console.Write("\x1b[43m  ");
                else if (curr < 0.2f) Console.Write("\x1b[42m  ");
                else if (curr < 0.5f) Console.Write("\x1b[48;5;71m  ");
                else if (curr < 0.75f) Console.Write("\x1b[100m  ");
                else if (curr < 0.9f) Console.Write("\x1b[47m  ");
                else Console.Write("\x1b[107m  ");


                //  if (curr < -0.75f) Console.Write("  ");
                // else if (curr < -0.5f) Console.Write(". ");
                // else if (curr < -0.25f) Console.Write(", ");
                // else if (curr < 0f) Console.Write("; ");
                // else if (curr < 0.25f) Console.Write("i ");
                // else if (curr < 0.5f) Console.Write("ł ");
                // else if (curr < 0.75f) Console.Write("0 ");
                // else Console.Write("■ ");
            }
            Console.Write("\x1b[0m\n");
        }
    }

    public static float Perlin(float x, float y)
    {
        int x0 = (int)x;
        int y0 = (int)y;
        int x1 = x0 + 1;
        int y1 = y0 + 1;

        float sx = x - (float)x0;
        float sy = y - (float)y0;

        float n0 = GradientDotProduct(x0, y0, x, y);
        float n1 = GradientDotProduct(x1, y0, x, y);
        float ix0 = Interpolate(n0, n1, sx);

        n0 = GradientDotProduct(x0, y1, x, y);
        n1 = GradientDotProduct(x1, y1, x, y);
        float ix1 = Interpolate(n0, n1, sx);

        float value = Interpolate(ix0, ix1, sy);
        return value;

    }

    public static float GradientDotProduct(int ix, int iy, float x, float y)
    {
        Vector2 gradient = RandomGradient(ix, iy, 235982); // That random number is the seed

        float dx = x - (float)ix;
        float dy = y - (float)iy;

        return dx * gradient.X + dy * gradient.Y;
    }

    public static Vector2 RandomGradient(int x, int y, int seed)
    {
        int h = seed;
        h ^= x * 374761393;
        h ^= y * 668265263;
        h ^= h >> 13;
        h *= 1274126177;
        float angle = h * (3.14159265f / ~(~0u >> 1));
        return new Vector2(MathF.Sin(angle), MathF.Cos(angle));
    }

    public static float Interpolate(float a0, float a1, float w)
    {
        return (a1 - a0) * (3.0f - w * 2.0f) * w * w + a0;
    }

}
