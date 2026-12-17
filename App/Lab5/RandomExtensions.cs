namespace Experiments;

public static class RandomExtensions
{
    public static int NextInclusive(this Random random, int min, int max) => random.Next(min, max + 1);

    public static double NextDoubleInclusive(this Random random, double min, double max)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(max, min);

        // Тут используется трюк для генерации double от 0 до 1 включительно
        // https://stackoverflow.com/questions/66680283/how-to-generate-a-random-double-number-in-the-inclusive-0-1-range
        var baseValue = random.Next() * (1.0 / (int.MaxValue - 1));
        var interval = max - min;

        return min + baseValue * interval;
    }
}
