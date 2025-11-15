namespace CalculatorApp.Services
{
    public interface ICalculationService
    {
        (int num1, int num2, int add, int sub, int mult, double div) GenerateCalculations();
    }
}