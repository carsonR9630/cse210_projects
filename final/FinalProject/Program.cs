using System;

class Program
{
    static void Main(string[] args)
    {
        FieldJournal journal = new FieldJournal();
        journal.RecordSightings();
        journal.RecordSightings();
        journal.RecordSightings();
        journal.DisplayKnownSightings();
        Console.WriteLine(journal.GetNumberOfBirds());
        journal.IdentifyUnknownBird();
        journal.DisplayKnownSightings();
        Console.WriteLine(journal.GetNumberOfBirds());
    }
}