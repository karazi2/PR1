using System.Collections.Generic;
using RefactoringExample.Services;
using Xunit;

public class DeepCopyServiceTests
{
    [Fact]
    public void DeepCopy_ShouldCopyNestedDictionary()
    {
        var service = new DeepCopyService();
        
        var original = new Dictionary<string, object>
        {
            { "name", "test" },
            { "nested", new Dictionary<string, object> { { "value", 123 } } }
        };

        var copy = service.DeepCopy(original);

        Assert.Equal(original["name"], copy["name"]);
        Assert.NotSame(original["nested"], copy["nested"]); 
    }
}
