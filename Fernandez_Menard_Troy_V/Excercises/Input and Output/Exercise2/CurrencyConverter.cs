using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Exercise2
{
    internal class CurrencyConverter
    {
        public void Run()
        {
            Console.Write("Enter amount in USD: ");
            double amount = TryRead<double>("Enter amount in USD: ");
            double rate = TryRead<double>("Enter exchange rate from USD to EUR: ");
            Console.WriteLine($"Amount in EUR: {(amount * rate):N2}");
        }

        private T TryRead<T>(string msg) where T: IParsable<T>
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
