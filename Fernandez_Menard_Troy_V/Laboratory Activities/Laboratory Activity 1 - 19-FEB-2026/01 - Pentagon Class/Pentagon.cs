using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Fernandez_Menard_Troy_V.Laboratory_Activities.Laboratory_Activity_1___19_FEB_2026._01___Pentagon_Class
{
    internal class Pentagon(int s)
    {
        private double side=s;
        public Pentagon() : this(0) { }

        public double GetPerimeter()
        {
            return 5 * side;
        }

        public double GetArea()
        {
            return Math.Sqrt(5 * (5 + (2 * Math.Sqrt(5)))) * Math.Pow(side, 2) / 4;
        }
        public void Display()
        {
            Console.WriteLine($"Side length: {side}");
            Console.WriteLine($"Perimeter: {GetPerimeter():N3}");
            Console.WriteLine($"Area: {GetArea():N3}");
        }
    }
}
