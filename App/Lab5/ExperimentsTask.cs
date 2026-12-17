namespace Experiments;

public class Experiments
{
    public static ChartData BuildChartDataForArrayCreation(
        IBenchmark benchmark, int repetitionsCount)
        => BuildChartData(
            "Create array",
            new ClassArrayCreationTaskFactory(),
            new StructArrayCreationTaskFactory(),
            benchmark,
            repetitionsCount);

    public static ChartData BuildChartDataForMethodCall(
        IBenchmark benchmark, int repetitionsCount)
        => BuildChartData(
            "Call method with argument",
            new MethodCallWithClassArgumentTaskFactory(),
            new MethodCallWithStructArgumentTaskFactory(),
            benchmark,
            repetitionsCount);

    private static ChartData BuildChartData(
        string title,
        IBenchmarkTaskFactory classesTaskFactory,
        IBenchmarkTaskFactory structuresTaskFactory,
        IBenchmark benchmark,
        int repetitionsCount)
    {
        var classesTimes = new List<ExperimentResult>();
        var structuresTimes = new List<ExperimentResult>();

        foreach (var fieldCounts in Constants.FieldCounts)
        {
            var classesTask = classesTaskFactory.Create(fieldCounts);
            classesTimes.Add(
                new ExperimentResult(
                    fieldCounts,
                    benchmark.MeasureDurationInMs(classesTask, repetitionsCount)));

            var structuresTask = structuresTaskFactory.Create(fieldCounts);
            structuresTimes.Add(
                new ExperimentResult(
                    fieldCounts,
                    benchmark.MeasureDurationInMs(structuresTask, repetitionsCount)));
        }

        return new ChartData
        {
            Title = title,
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }

    private class ClassArrayCreationTaskFactory : IBenchmarkTaskFactory
    {
        public ITask Create(int fieldCounts) => new ClassArrayCreationTask(fieldCounts);
    }

    private class StructArrayCreationTaskFactory : IBenchmarkTaskFactory
    {
        public ITask Create(int fieldCounts) => new StructArrayCreationTask(fieldCounts);
    }

    private class MethodCallWithClassArgumentTaskFactory : IBenchmarkTaskFactory
    {
        public ITask Create(int fieldCounts) => new MethodCallWithClassArgumentTask(fieldCounts);
    }

    private class MethodCallWithStructArgumentTaskFactory : IBenchmarkTaskFactory
    {
        public ITask Create(int fieldCounts) => new MethodCallWithStructArgumentTask(fieldCounts);
    }
}
