using System;

namespace Calculator
{
    internal class CalculatorView
    {
        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        public string GetInput(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }
    }
}