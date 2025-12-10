using CalculatorApp.Models;
namespace CalculatorApp.BLL
{
 public class CalculatorBL
    {
        public double Calculate(Calculation calc)
        {
            switch (calc.Operation)
            {
                case "+":
                    return calc.Number1 + calc.Number2;

                case "-":
                    return calc.Number1 - calc.Number2;

                case "*":
                    return calc.Number1 * calc.Number2;

                case "/":
                    return calc.Number2 != 0 ? (calc.Number1 / calc.Number2) : 0;

                default:
                    return 0;
            }
        }
    }
}
