using System;

namespace CargoCostCalculator.Infrastructure.Logging
{
    public class ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"[{DateTime.Now}] {message}");
        }
    }
}
