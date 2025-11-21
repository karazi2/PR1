using System;
using RefactoringExample.Models;
using RefactoringExample.Services;
using RefactoringExample.Handlers;

namespace RefactoringExample
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("starting application...");

            var db = new DatabaseService();
            db.ConnectMySQL();
            db.ConnectMongo();

            var processor = new RequestProcessor();
            var api = new ApiHandler();
            var page = new PageHandler();
            var router = new RequestRouter(processor, api, page);

            var request = new Request { Path = "/api/data", Method = "GET" };
            router.Route(request);

            var deepCopy = new DeepCopyService();
            var original = new Dictionary<string, object>
            {
                { "name", "test" },
                { "nested", new Dictionary<string, object> { { "value", 123 } } }
            };
            var copy = deepCopy.DeepCopy(original);
            Console.WriteLine("Deep copy done.");

            var expr = new ExpressionService();
            Console.WriteLine(expr.Evaluate("2 + 3 * 4"));

            Console.WriteLine("application completed.");
        }
    }
}
