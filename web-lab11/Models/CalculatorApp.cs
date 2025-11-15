namespace CalculatorApp.Models
{
    public class CalculationModel
    {
        public required int Number1 { get; set; }
        public required int Number2 { get; set; }
        public required string Addition { get; set; }
        public required string Subtraction { get; set; }
        public required string Multiplication { get; set; }
        public required string Division { get; set; }
    }
}