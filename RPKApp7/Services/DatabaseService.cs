using System;

namespace RefactoringExample.Services
{
    public class DatabaseService : IDatabaseService
    {
        public void ConnectMySQL()
        {
            Console.WriteLine("connecting to MySQL database...");
            var connectionString = "Server=localhost;Database=test;User=root;Password=12345;";
            Console.WriteLine($"using connection string: {connectionString}");
        }

        public void ConnectMongo()
        {
            Console.WriteLine("connecting to MongoDB database...");
            var connectionString = "mongodb://localhost:27017/test";
            Console.WriteLine($"using connection string: {connectionString}");
        }
    }
}
