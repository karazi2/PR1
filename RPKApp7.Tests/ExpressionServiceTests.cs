using RefactoringExample.Services;
using Xunit;

public class ExpressionServiceTests
{
    [Fact]
    public void Evaluate_ShouldReturnCorrectExpressionValue()
    {
        var service = new ExpressionService();
        var result = service.Evaluate("2 + 3 * 4");

        Assert.Equal(14, result);
    }

    [Fact]  
    public void Evaluate_ShouldReturnNull_ForInvalidExpression()
    {
        var service = new ExpressionService();
        var result = service.Evaluate("invalid expression");

        Assert.Null(result);
    }
}
