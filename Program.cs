using CS2202_Output.Fernandez_Menard_Troy_V.Laboratory_Activities.Laboratory_Activity_1___19_FEB_2026._01___Pentagon_Class;
using CS2202_Output.Fernandez_Menard_Troy_V.Laboratory_Activities.Laboratory_Activity_1___19_FEB_2026._02___Music_Player_Organizer;

using CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Exercise1;
using CS2202_Output.Ferandez_Menard_Troy_V.Exercises.Input_and_Output.Exercise2;

// Uncomment which one to run

//InterestCalculator calculator = new();
//calculator.Run();
//CurrencyConverter converter = new();
//converter.Run();

void testPentagon1()
{
    Pentagon p1 = new();
    Console.WriteLine("Pentagon p1");
    Console.WriteLine("--------------------------");
    p1.Display();
}

void testPentagon2()
{
    Pentagon p2 = new(5);
    Console.WriteLine("Pentagon p2");
    Console.WriteLine("--------------------------");
    p2.Display();
}

void TestSong()
{
    Console.WriteLine("Testing Song...");
    Console.Write("Songs to add: ");
    int playlistSize=int.Parse(Console.ReadLine()!);
    List<Song> playlist= new(playlistSize);
    for (int i=0; i<playlistSize; i++)
    {
        Console.WriteLine($"\nSong #{i + 1}");
        Console.Write("Title: ");
        string title=Console.ReadLine()!;
        Console.Write("Artist: ");
        string artist=Console.ReadLine()!;
        Console.Write("Duration (minues): ");
        string duration=Console.ReadLine()!;
        if (string.IsNullOrEmpty(duration) && string.IsNullOrEmpty(artist) && string.IsNullOrEmpty(title))
        {
            playlist.Add(new());
        } else if (string.IsNullOrEmpty(duration))
        {
            playlist.Add(new(title, artist));
        } else
        {
            playlist.Add(new(title, artist, double.Parse(duration)));
        }
    }

    // Display Playlist
    Console.WriteLine("\n=== || MY PLAYLIST || ===");
    Console.WriteLine($"{"Title",-20}{"Artist",-20}{"Time",-20}");
    Console.WriteLine(new string('-', 60));
    double totalDuration = 0;
    foreach(Song song in playlist)
    {
        song.DisplaySong();
        totalDuration += song.duration;
    }
    double averageDuration = totalDuration / playlist.Count();
    Console.WriteLine($"\nTotal Duration: {totalDuration:N2} mins");
    Console.WriteLine($"Average Duration: {averageDuration:N2} mins");

}

//testPentagon1();
//Console.WriteLine();
//testPentagon2();
//Console.WriteLine();
TestSong();
