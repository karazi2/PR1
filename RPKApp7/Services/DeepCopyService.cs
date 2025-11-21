using System.Collections.Generic;

namespace RefactoringExample.Services
{
    public class DeepCopyService : IDeepCopyService
    {
        public Dictionary<string, object> DeepCopy(Dictionary<string, object> obj)
        {
            var result = new Dictionary<string, object>();
            foreach (var key in obj.Keys)
            {
                if (obj[key] is Dictionary<string, object> nested)
                {
                    result[key] = DeepCopy(nested);
                }
                else
                {
                    result[key] = obj[key];
                }
            }
            return result;
        }
    }
}
