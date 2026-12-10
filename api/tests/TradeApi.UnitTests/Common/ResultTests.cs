using TradeApi.Application.Common;

namespace TradeApi.UnitTests.Common;

public class ResultTests
{
    private static readonly ResultError SampleError = ResultError.NotFound("Sample.NotFound", "Not here.");

    [Fact]
    public void Success_ExposesValueAndNoError()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_ExposesErrorAndThrowsOnValue()
    {
        var result = Result.Failure<int>(SampleError);

        Assert.False(result.IsSuccess);
        Assert.Same(SampleError, result.Error);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Fact]
    public void Match_CallsTheBranchForTheOutcome()
    {
        Assert.Equal("value 1", Result.Success(1).Match(v => $"value {v}", e => e.Code));
        Assert.Equal("Sample.NotFound", Result.Failure<int>(SampleError).Match(v => $"value {v}", e => e.Code));
    }
}
