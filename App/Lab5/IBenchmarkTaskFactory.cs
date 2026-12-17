namespace Experiments;

public interface IBenchmarkTaskFactory
{
    ITask Create(int fieldCounts);
}
