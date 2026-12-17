namespace Experiments;

public class Experiments
{
    public static ChartData BuildChartDataForArrayCreation(
        IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        foreach (var fieldCounts in Constants.FieldCounts)
        {
            var classesTask = new ClassArrayCreationTask(fieldCounts);
            classesTimes.Add(
                new ExperimentResult(
                    fieldCounts,
                    benchmark.MeasureDurationInMs(classesTask, repetitionsCount)));

            var structuresTask = new StructArrayCreationTask(fieldCounts);
            structuresTimes.Add(
                new ExperimentResult(
                    fieldCounts,
                    benchmark.MeasureDurationInMs(structuresTask, repetitionsCount)));
        }

        return new ChartData
        {
            Title = "Create array",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }

    public static ChartData BuildChartDataForMethodCall(
        IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        //...

        return new ChartData
        {
            Title = "Call method with argument",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }
}
