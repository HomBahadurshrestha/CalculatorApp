using System;
using CalculatorApp.Models;
using CalculatorApp.BLL;
using CalculatorApp.DAL;

class Program
{
    static void Main(string[] args)
    {
        CalculatorBL calculator = new CalculatorBL();
        LogDAL logger = new LogDAL();

        Console.Write("Enter first number: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second number: ");
        double n2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter operation (+, -, *, /): ");
        string op = Console.ReadLine();

        Calculation calc = new Calculation
        {
            Number1 = n1,
            Number2 = n2,
            Operation = op
        };

        calc.Result = calculator.Calculate(calc);

        Console.WriteLine($"\nResult: {calc.Number1} {calc.Operation} {calc.Number2} = {calc.Result}");

        // Log the operation
        logger.Save($"Calculated {calc.Number1} {calc.Operation} {calc.Number2} = {calc.Result}");

        Console.ReadLine();
    }
}
