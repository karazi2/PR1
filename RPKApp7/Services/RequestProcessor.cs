using RefactoringExample.Models;

namespace RefactoringExample.Services
{
    public class RequestProcessor : IRequestProcessor
    {
        public RequestValue Extract(Request req)
        {
            return new RequestValue { Value = "test" };
        }

        public ProcessedValue Process(RequestValue value)
        {
            return new ProcessedValue { Result = "processed" };
        }

        public bool IsApi(Request req)
        {
            return req.Path.StartsWith("/api");
        }
    }
}
