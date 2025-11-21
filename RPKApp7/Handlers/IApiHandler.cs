using RefactoringExample.Models;

namespace RefactoringExample.Handlers
{
    public interface IApiHandler
    {
        void Handle(RequestValue value, ProcessedValue result);
    }
}
