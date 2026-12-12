using System;

class Program
{
    static void Main(string[] args)
    {
        FieldJournal journal = new FieldJournal();
        ChallengeManager challenge = new ChallengeManager();
        PointTracker points = new PointTracker();
        FileManager file = new FileManager();
        int userMenuChoice = 0;
        Console.Clear();
        Console.WriteLine("Welcome to the Bird Watching program!");
        Thread.Sleep(2000);
        do
        {
            Console.Clear();
            Console.WriteLine($"Total Points: {points.GetTotalPoints()}");
            Console.WriteLine($"Level: {points.GetLevel()}");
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
                //part of the tuple, allows me to take its values and that it returns and seperate them out 
                //into two different varaible to check against challenges
                var sightingsInfo = journal.RecordSightings();
                string bird = sightingsInfo.name;
                string place = sightingsInfo.location;
                string number = journal.GetNumberOfBirds().ToString();
                //checking each object to see if it completes a challenge
                challenge.CheckChallengeComplete(bird);
                challenge.CheckChallengeComplete(place);
                challenge.CheckChallengeComplete(number);
                // adds it's points to the total
                points.ComputeTotalPoints(journal.GetSightingPoints(), challenge.GetChallengePoints());
                points.SetLevel();
            }
            else if(userMenuChoice == 2)
            {
                journal.DisplayKnownSightings();
                Thread.Sleep(3000);
            }
            else if(userMenuChoice == 3)
            {
                journal.IdentifyUnknownBird();
                //also needs to add it's point to the total
                points.ComputeTotalPoints(journal.GetSightingPoints(), challenge.GetChallengePoints());
                points.SetLevel();
            }
            else if(userMenuChoice == 4)
            {
                journal.MultipleSightings();
                Thread.Sleep(3000);
            }
            else if(userMenuChoice == 5)
            {
                challenge.StartChallenge(numberOfBirds);
            }
            else if(userMenuChoice == 6)
            {
                challenge.DisplayActiveChallenges();
                Thread.Sleep(3000);
            }
            else if(userMenuChoice == 7)
            {
                file.SaveFile(journal.GetSightingPoints(), challenge.GetChallengePoints(), journal.GetBirdSightings(), challenge.GetBirdingChallenges());
            }
            else if(userMenuChoice == 8)
            {
                file.LoadFile(journal, challenge);
                //needs to compute points with the information it gathered
                points.ComputeTotalPoints(journal.GetSightingPoints(), challenge.GetChallengePoints());
                points.SetLevel();
            }
            else if(userMenuChoice == 9)
            {
                Console.WriteLine("");
                Console.Write("Ending ");
                for(int i = 0; i < 3; i++)
                {
                    Console.Write(".");
                    Thread.Sleep(1000);
                }
            }
            else
            {
                Console.WriteLine("That's not an option");
                Thread.Sleep(2000);
            }
        }while(userMenuChoice != 9);
    }
}