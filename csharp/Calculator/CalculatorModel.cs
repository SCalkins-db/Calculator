namespace Calculator
{
    internal class CalculatorModel
    {
        public double Num1 { get; set; }
        public double Num2 { get; set; }

        public double DoOperation(string op)
        {
            switch (op)
            {
                case "a":
                    return Num1 + Num2;

                case "s":
                    return Num1 - Num2;

                case "m":
                    return Num1 * Num2;

                case "d":
                    if (Num2 != 0)
                    {
                        return Num1 / Num2;
                    }
                    return double.NaN;

                default:
                    return double.NaN;
            }
        }
    }
}