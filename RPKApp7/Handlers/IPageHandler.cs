using RefactoringExample.Models;

namespace RefactoringExample.Handlers
{
    public interface IPageHandler
    {
        void Handle(RequestValue value, ProcessedValue result);
    }
}
