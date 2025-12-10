using System;

namespace CalculatorApp.DAL
{
    public class LogDAL
    {
        public void Save(string message)
        {
            // In real apps → save to DB / file
            Console.WriteLine("LOG: " + message);
        }
    }
}
