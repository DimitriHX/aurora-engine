namespace Aurora.Core.Math;

public static class MathHelper
{
    public static int Clamp(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public static float Clamp(float value, float min, float max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public static int SnapToGrid(float value, int tileSize)
    {
        if (tileSize <= 0)
            return (int)value;

        return ((int)value / tileSize) * tileSize;
    }
}
