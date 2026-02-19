using System;
using System.Collections.Generic;
using System.Text;

namespace CS2202_Output.Fernandez_Menard_Troy_V.Laboratory_Activities.Laboratory_Activity_1___19_FEB_2026._02___Music_Player_Organizer
{
    internal class Song(string t, string a, double d)
    {
        public string title { get; } = t;
        public string artist { get; } = a;
        public double duration { get; } = d;

        public Song() : this("Unknown", "Unknown", 0) { }

        public Song(string t, string a) : this(t, a, 0) { }

        public void DisplaySong()
        {
            Console.WriteLine($"{title,-20}{artist,-20}{duration,-20:N2}");
        }
    }
}
