using System;
using System.Text.Json;
using RefactoringExample.Models;

namespace RefactoringExample.Handlers
{
    public class ApiHandler : IApiHandler
    {
        public void Handle(RequestValue value, ProcessedValue result)
        {
            Console.WriteLine("handling API request");
            Console.WriteLine(JsonSerializer.Serialize(value));
            Console.WriteLine(JsonSerializer.Serialize(result));
        }
    }
}
