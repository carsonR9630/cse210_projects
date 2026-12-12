using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;

public class ChallengeManager
{
   //attributes
   private int _points;
   private List<BirdingChallenges> _challenges = new List<BirdingChallenges>();
   //behaviors
   public void DisplayActiveChallenges()
    {
        //Displays the list of challenges the user has started
        if(_challenges.Count == 0)
        {
            Console.WriteLine("No active challenges.");
        }
        else
        {
            int displayNumber = 1;
            foreach(BirdingChallenges challenge in _challenges)
            {
                Console.WriteLine($"{displayNumber}. {challenge.GetDescription()}");
                displayNumber++;
            }
        }
    }
    public void StartChallenge(int birds)
    {
        //adds challenges to the list, meaning they are now active
        Console.Clear();
        Console.WriteLine(" Challenges:");
        Console.WriteLine("      1. Find a specific Bird (worth 100 points)");
        Console.WriteLine("      2. Raise your sightings to a higher number (worth 50 points)");
        Console.WriteLine("      3. Go to a specific place to bird watch (worht 100 points)");
        Console.WriteLine("");
        Console.Write("Which challenge would you like to start? ");
        string choice = Console.ReadLine();
        if(choice == "1")
        {
            Console.Write("What kind of bird would you like to look for? ");
            string bird = Console.ReadLine();
            FindSpecificChallenge find = new FindSpecificChallenge(bird);
            _challenges.Add(find);
        }
        else if(choice == "2")
        {
            Console.WriteLine($"Your list currently has {birds} birds in it."); 
            //needed a way that I could put GetNumberBird in here so I made birds
            Console.Write("What number would you like that to be after completing this challenge? ");
            string number = Console.ReadLine();
            BirdNumberChallenge goal = new BirdNumberChallenge(number);
            _challenges.Add(goal);
        }
        else if(choice == "3")
        {
            Console.Write("Where would you like to go to look for birds? ");
            string location = Console.ReadLine();
            GoToPlaceChallenge place = new GoToPlaceChallenge(location);
            _challenges.Add(place);
        }
    }
    public void CheckChallengeComplete(string userInput)
    {
        //checks if the user has input the goal information the challenges are looking for
        List<BirdingChallenges> completedChallenges = new List<BirdingChallenges>();
        //made this list so that challenges that are completed can be deleted from the main list
        foreach(BirdingChallenges challenge in _challenges)
        {
            if(challenge is FindSpecificChallenge)
            {
                if(userInput == challenge.GetGoal())
                {
                    Console.WriteLine("Congratulations! You found the bird you were looking for!");
                    Thread.Sleep(3000);
                    _points += 100;
                    completedChallenges.Add(challenge);
                }
            }
            else if(challenge is GoToPlaceChallenge)
            {
                if(userInput == challenge.GetGoal())
                {
                    Console.WriteLine("Congratulations! You went to your challenge location!");
                    Thread.Sleep(3000);
                    _points += 100;
                    completedChallenges.Add(challenge);
                }
            }
            else if(challenge is BirdNumberChallenge)
            {
                if(userInput == challenge.GetGoal())
                {
                    Console.WriteLine("Congratulations! You met your target number of bird sightings!");
                    Thread.Sleep(3000);
                    _points += 50;
                    completedChallenges.Add(challenge);
                }
            }
        }
        foreach(BirdingChallenges challenge in completedChallenges)
        {
            _challenges.Remove(challenge);
        }
    }
    public int GetChallengePoints()
    {
        // gets points from this class for PointTracker, and for FileManager
        return _points;
    }
    public void SetChallengePoint(int points)
    {
        //sets points so that FileManager can write the points from the loaded file
        _points = points;
    }
    //needed a way to talk to the active lists in FileManager, made both this and the Set version
    public List<BirdingChallenges> GetBirdingChallenges()
    {
        return _challenges;
    }
    public void SetChallengeList(BirdingChallenges info)
    {
        _challenges.Add(info);
    }
}