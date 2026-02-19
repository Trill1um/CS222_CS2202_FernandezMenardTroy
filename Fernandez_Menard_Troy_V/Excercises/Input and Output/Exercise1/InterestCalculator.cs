using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Exercise1
{
    internal class InterestCalculator
    {
        public void Run()
        {
            double principle_amount = TryRead<double>("Enter principal amount: ");
            double rate_of_interest = TryRead<double>("Enter rate of interest: ");
            int years = TryRead<int>("Enter time in years: ");
            double interest = (principle_amount * rate_of_interest * years) / 100;
            Console.WriteLine($"Simple Interest: {interest:N2}");
        }

        private T TryRead<T>(string msg) where T : IParsable<T>
        {
            T value;
            Console.Write(msg);
            while (!T.TryParse(Console.ReadLine()!, null, out value!))
            {
                Console.WriteLine("Invalid Input!!!");
                Console.Write(msg);
            }
            return value;
        }
    }
}

