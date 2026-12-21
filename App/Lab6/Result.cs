namespace App.Lab6;

public class Result<T>
{
    public bool IsSuccess { get; init; }
    public T Value { get; init; }
    public string Error { get; init; }

    public static Result<T> Success(T value) => new Result<T>
    {
        IsSuccess = true,
        Value = value,
    };

    public static Result<T> Failure(string errorMessage) => new Result<T>
    {
        IsSuccess = false,
        Error = errorMessage,
    };

    internal Result()
    {
    }
}

public readonly struct VoidResult { }

public class Result : Result<VoidResult>
{
    public static Result Success() => new Result
    {
        IsSuccess = true,
        Value = new VoidResult(),
    };

    internal Result()
    {
    }
}
