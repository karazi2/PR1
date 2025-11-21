using System;
using System.Data;

namespace RefactoringExample.Services
{
    public class ExpressionService : IExpressionService
    {
        public object Evaluate(string expression)
        {
            try
            {
                var table = new DataTable();
                return table.Compute(expression, "");
            }
            catch
            {
                return null;
            }
        }
    }
}
