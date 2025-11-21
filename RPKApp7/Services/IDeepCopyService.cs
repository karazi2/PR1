using System.Collections.Generic;

namespace RefactoringExample.Services
{
    public interface IDeepCopyService
    {
        Dictionary<string, object> DeepCopy(Dictionary<string, object> source);
    }
}
