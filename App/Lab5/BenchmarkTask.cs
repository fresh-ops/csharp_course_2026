using System.Diagnostics;
using System.Text;

using NUnit.Framework;

namespace Experiments;

public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        GC.Collect();                   // Эти две строчки нужны, чтобы уменьшить вероятность того,
        GC.WaitForPendingFinalizers();  // что Garbadge Collector вызовется в середине измерений
                                        // и как-то повлияет на них.

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (var i = 0; i < repetitionCount; i++)
        {
            task.Run();
        }
        stopwatch.Stop();

        // Операции потенциально занимают меньше 1 мс, поэтому
        // stopwatch.ElapsedMilliseconds не подходит
        var elapsed = stopwatch.Elapsed.TotalMilliseconds;
        return elapsed / repetitionCount;
    }

    public BenchmarkResult MeasureDurationInMsWithCollection(ITask task, int repetitionCount)
    {
        GC.Collect();                   // Эти две строчки нужны, чтобы уменьшить вероятность того,
        GC.WaitForPendingFinalizers();  // что Garbadge Collector вызовется в середине измерений
                                        // и как-то повлияет на них.

        var stopwatch = new Stopwatch();
        var collectionsBeforeRun = GC.CollectionCount(0);
        stopwatch.Start();
        for (var i = 0; i < repetitionCount; i++)
        {
            task.Run();
        }
        stopwatch.Stop();
        var collectionsAfterRun = GC.CollectionCount(0);

        return new BenchmarkResult
        {
            RepetitionCount = repetitionCount,
            TotalDuration = stopwatch.Elapsed.TotalMilliseconds,
            CollectionCount = collectionsAfterRun - collectionsBeforeRun,
        };
    }

    public class BenchmarkResult
    {
        public required int RepetitionCount { get; init; }
        public required double TotalDuration { get; init; }
        public required int CollectionCount { get; init; }

        public double MeanDuration => TotalDuration / RepetitionCount;
    }
}

[TestFixture]
public class RealBenchmarkUsageSample
{
    private const int StringLength = 10_000;

    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        var benchmark = new Benchmark();

        var stringConstructorDuration = benchmark.MeasureDurationInMs(new StringConstructorTask(), 2);
        var stringBuilderDuration = benchmark.MeasureDurationInMs(new StringBuilderTask(), 2);

        Assert.Less(stringConstructorDuration, stringBuilderDuration);
    }

    private class StringConstructorTask : ITask
    {
        public void Run()
        {
            new string('a', StringLength);
        }
    }

    private class StringBuilderTask : ITask
    {
        public void Run()
        {
            var builder = new StringBuilder();

            for (var i = 0; i < StringLength; i++)
            {
                builder.Append('a');
            }

            builder.ToString();
        }
    }
}
