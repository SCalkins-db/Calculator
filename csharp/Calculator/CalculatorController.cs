using System;

namespace Calculator
{
    internal class CalculatorController
    {
        private CalculatorModel model;
        private CalculatorView view;

        public CalculatorController()
        {
            model = new CalculatorModel();
            view = new CalculatorView();
        }

        public void Run()
        {
            bool endApp = false;

            view.DisplayMessage("Console Calculator in C#");
            view.DisplayMessage("------------------------\n");

            while (!endApp)
            {
                model.Num1 = GetValidDouble("Type a number, and then press Enter: ");
                model.Num2 = GetValidDouble("Type another number, and then press Enter: ");

                view.DisplayMessage("Choose an operator from the following list:");
                view.DisplayMessage("\ta - Add");
                view.DisplayMessage("\ts - Subtract");
                view.DisplayMessage("\tm - Multiply");
                view.DisplayMessage("\td - Divide");

                string op = view.GetInput("Your option? ");

                double result = model.DoOperation(op);

                if (double.IsNaN(result))
                {
                    view.DisplayMessage("This operation will result in a mathematical error.\n");
                }
                else
                {
                    view.DisplayMessage($"Your result: {result:0.##}\n");
                }

                view.DisplayMessage("------------------------\n");

                string continueChoice = view.GetInput(
                    "Press 'n' and Enter to close the app, or press any other key and Enter to continue: "
                );

                if (continueChoice == "n")
                {
                    endApp = true;
                }

                view.DisplayMessage("\n");
            }
        }

        private double GetValidDouble(string message)
        {
            string input = view.GetInput(message);
            double number;

            while (!double.TryParse(input, out number))
            {
                input = view.GetInput("This is not valid input. Please enter a number: ");
            }

            return number;
        }
    }
}