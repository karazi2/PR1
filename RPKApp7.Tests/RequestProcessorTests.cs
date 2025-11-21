using RefactoringExample.Models;
using RefactoringExample.Services;
using Xunit;

public class RequestProcessorTests
{
    [Fact]
    public void Extract_ShouldReturnValue()
    {
        var processor = new RequestProcessor();
        var req = new Request { Path = "/api/test", Method = "GET" };

        var result = processor.Extract(req);

        Assert.Equal("test", result.Value);
    }

    [Fact]
    public void Process_ShouldReturnProcessedValue()
    {
        var processor = new RequestProcessor();
        var value = new RequestValue { Value = "test" };

        var result = processor.Process(value);

        Assert.Equal("processed", result.Result);
    }

    [Fact]
    public void IsApi_ShouldReturnTrue_WhenPathStartsWithApi()
    {
        var processor = new RequestProcessor();
        var req = new Request { Path = "/api/test" };

        Assert.True(processor.IsApi(req));
    }

    [Fact]
    public void IsApi_ShouldReturnFalse_WhenPathDoesNotStartWithApi()
    {
        var processor = new RequestProcessor();
        var req = new Request { Path = "/home" };

        Assert.False(processor.IsApi(req));
    }
}
