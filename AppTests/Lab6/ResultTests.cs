using App.Lab6;

namespace AppTests.Lab6;

public class ResultTests
{
    [TestCaseSource(nameof(SuccessfullResultValue))]
    public static void ValuedSuccess_ShouldProduceResultWithValue(Object value)
    {
        var result = Result<Object>.Success(value);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(value));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public static void VoidSuccess_ShouldProduceVoidResult()
    {
        var result = Result.Success();

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(new VoidResult()));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public static void Failure_ShouldProduceResultWithNullValue()
    {
        var errorMessage = "TestError";
        var result = Result<Object>.Failure(errorMessage);

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Value, Is.Null);
        Assert.That(result.Error, Is.EqualTo(errorMessage));
    }

    private static IEnumerable<TestCaseData> SuccessfullResultValue()
        => [
            new TestCaseData(null)
                .SetName("{m} -> null result"),
            new TestCaseData("Hello World")
                .SetName("{m} -> string result"),
            new TestCaseData(42)
                .SetName("{m} -> integer result"),
        ];
}
