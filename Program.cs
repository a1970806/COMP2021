// See https://aka.ms/new-console-template for more information

using System;

namespace PayrollCalculator
{
    class Program
    {
        const double TAX_RATE = 0.2;

        static double CalculatePay(double hours, double rate)
        {
            if (hours < 0 || rate < 0)
            {
                Console.WriteLine("Hours and rate must be positive.");
            }
            double gross = hours * rate;
            double tax = gross * TAX_RATE;
            double net = gross - tax;
            return net;
        }

        static void Main()
        {
            try
            {
                var person1 = new Person("Geoff", "Ree", 18);
                var person2 = new Person("Ein", "Stein", 2);

                Console.WriteLine($"{person1.FullName()} is Adult: {person1.IsAdult()}.");

                Console.WriteLine($"{person2.FullName()} is Adult: {person2.IsAdult()}.");

                // Prompt the user for input
                Console.WriteLine("Enter employee name:");
                // Read the user's input and store it in a string variable
                string name = Console.ReadLine();

                Console.WriteLine("Hours worked: ");
                double hours = double.Parse(Console.ReadLine());

                Console.WriteLine("Hourly rate: ");
                double rate = double.Parse(Console.ReadLine());

                double netPay = CalculatePay(hours, rate);
                Console.WriteLine($"{name} earned ${netPay:F2} after tax.");
            }

            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter numeric values for hours and rate.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }

        }
    }
}