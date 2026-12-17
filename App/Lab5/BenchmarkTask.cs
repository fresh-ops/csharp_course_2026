using NUnit.Framework;
using System.Diagnostics;
using System.Text;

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
}

[TestFixture]
public class RealBenchmarkUsageSample
{
    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        throw new NotImplementedException();
    }
}
