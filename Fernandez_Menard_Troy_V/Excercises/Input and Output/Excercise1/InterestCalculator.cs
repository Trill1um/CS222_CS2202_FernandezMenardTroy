using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Excercise1
{
    internal class InterestCalculator
    {
        public void Run()
        {
            try
            {
                Console.Write("Enter principal amount: ");
                double principle_amount = double.Parse(Console.ReadLine()!);
                Console.Write("Enter rate of interest: ");
                double rate_of_interest = double.Parse(Console.ReadLine()!);
                Console.Write("Enter time in years: ");
                int years = int.Parse(Console.ReadLine()!);
                double interest = (principle_amount * rate_of_interest * years) / 100;
                Console.WriteLine($"Simple Interest: {interest:N2}");
            } catch {
                Console.WriteLine("Invalid Input! Ending Program...");
            }
        }
    }
}

