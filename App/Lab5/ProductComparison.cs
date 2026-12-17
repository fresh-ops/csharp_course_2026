using Experiments.Products;

namespace Experiments;

public class ProductComparison
{
    public static void CompareDiscount(int repetitionCount, int entitiesCount)
    {
        var benchmark = new Benchmark();
        var tasks = new ITask[]
        {
            new ProductClassDiscountTask(entitiesCount),
            new ProductStructDiscountTask(entitiesCount),
            new ProductRecordDiscountTask(entitiesCount),
            new ProductRecordStructDiscountTask(entitiesCount),
        };

        foreach (var task in tasks)
        {
            var result = benchmark.MeasureDurationInMsWithCollection(task, repetitionCount);

            Console.WriteLine($"{task.GetType().Name}:");
            Console.WriteLine($"\tRuns: {result.RepetitionCount}");
            Console.WriteLine($"\tMean duration: {result.MeanDuration}");
            Console.WriteLine($"\tTotal collections: {result.CollectionCount}");
        }
    }

    public static void CompareEquality(int repetitionCount, int entitiesCount)
    {
        var benchmark = new Benchmark();
        var tasks = new ITask[]
        {
            new ProductClassEqualityTask(entitiesCount),
            new ProductStructEqualityTask(entitiesCount),
            new ProductRecordEqualityTask(entitiesCount),
            new ProductRecordStructEqualityTask(entitiesCount),
        };

        foreach (var task in tasks)
        {
            var result = benchmark.MeasureDurationInMsWithCollection(task, repetitionCount);

            Console.WriteLine($"{task.GetType().Name}:");
            Console.WriteLine($"\tRuns: {result.RepetitionCount}");
            Console.WriteLine($"\tMean duration: {result.MeanDuration}");
            Console.WriteLine($"\tTotal collections: {result.CollectionCount}");
        }
    }
}
