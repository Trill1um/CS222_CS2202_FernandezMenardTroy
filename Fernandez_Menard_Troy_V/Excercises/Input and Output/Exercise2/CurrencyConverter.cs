using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Exercise2
{
    internal class CurrencyConverter
    {
        public void Run()
        {
            try
            {
                Console.Write("Enter amount in USD: ");
                double amount = double.Parse(Console.ReadLine()!);
                Console.Write("Enter exchange reate from USD to EUR: ");
                double rate = double.Parse(Console.ReadLine()!);
                Console.WriteLine($"Amount in EUR: {(amount * rate):N2}");
            } catch
            {
                Console.WriteLine("Invalid Input!!! Ending Program...");
            }
        }
    }
}
