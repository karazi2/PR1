using RefactoringExample.Models;

namespace RefactoringExample.Services
{
    public interface IRequestProcessor
    {
        RequestValue Extract(Request req);
        ProcessedValue Process(RequestValue value);
        bool IsApi(Request req);
    }
}
