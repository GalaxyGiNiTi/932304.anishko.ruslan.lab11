namespace CalculatorApp.Services
{
    public class CalculationService : ICalculationService
    {
        private readonly Random _random = new Random();

        public (int num1, int num2, int add, int sub, int mult, double div) GenerateCalculations()
        {
            int num1 = _random.Next(1, 100);
            int num2 = _random.Next(1, 100);

            int addition = num1 + num2;
            int subtraction = num1 - num2;
            int multiplication = num1 * num2;
            double division = (double)num1 / num2;

            return (num1, num2, addition, subtraction, multiplication, division);
        }
    }
}