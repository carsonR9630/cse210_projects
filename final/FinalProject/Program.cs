using System;

class Program
{
    static void Main(string[] args)
    {
        FieldJournal journal = new FieldJournal();
        ChallengeManager challenge = new ChallengeManager();
        int userMenuChoice = 0;
        Console.Clear();
        Console.WriteLine("Welcome to the Bird Watching program!");
        Thread.Sleep(2000);
        Console.Clear();
        do
        {
            int numberOfBirds = journal.GetNumberOfBirds();
            Console.WriteLine($"Sightings: {numberOfBirds}");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("   1. Record a bird sighting");
            Console.WriteLine("   2. See the list of your identified birds");
            Console.WriteLine("   3. Identify an Unknown bird");
            Console.WriteLine("   4. See how many repeat sightings of a specific bird you've had");
            Console.WriteLine("   5. Start a bird watching challenge");
            Console.WriteLine("   6. See your active bird watching challenge");
            Console.WriteLine("   7. Save your information");
            Console.WriteLine("   8. Load your information");
            Console.WriteLine("   9. Quit");
            Console.Write("Select a choice from the menu: ");
            userMenuChoice = int.Parse(Console.ReadLine());
            if(userMenuChoice == 1)
            {
                var sightingsInfo = journal.RecordSightings();
                string bird = sightingsInfo.name;
                string place = sightingsInfo.location;
                string number = journal.GetNumberOfBirds().ToString();
                challenge.CheckChallengeComplete(bird);
                challenge.CheckChallengeComplete(place);
                challenge.CheckChallengeComplete(number);
            }
            if(userMenuChoice == 2)
            {
                journal.DisplayKnownSightings();
                Thread.Sleep(3000);
            }
            if(userMenuChoice == 3)
            {
                journal.IdentifyUnknownBird();
            }
            if(userMenuChoice == 4)
            {
                journal.MultipleSightings();
                Thread.Sleep(3000);
            }
            if(userMenuChoice == 5)
            {
                challenge.StartChallenge(numberOfBirds);
            }
            if(userMenuChoice == 6)
            {
                challenge.DisplayActiveChallenges();
                Thread.Sleep(3000);
            }
        }while(userMenuChoice != 9);
    }
}