public class FieldJournal
{
    // FieldJournal contains the lists of bird sightings, and is used to do the things you might do
    //with a log of bird sightings
    //attributes
    private List<BirdSightings> _birds = new List<BirdSightings>();
    private int _points;
    //behaviors
    public (string name, string location) RecordSightings()
    {
        // looked up a way to get a method to be able to return two things, found out how to make a tuple
        // adds a users sightings to the list, award points based on what kind of sighting is recorded,
        // and returns the values the user input to use them in ChallengeManager later
        Console.Write("What kind of bird did you see? (if you don't know the type, type 'unknown') ");
        string name = Console.ReadLine();
        Console.Write("How would you describe the bird? ");
        string description = Console.ReadLine();
        Console.Write("Where did you see this bird? ");
        string location = Console.ReadLine();
        if(name == "unknown")
        {
            //creates an Unknown bird object and puts it in the list
            UnknownBird unknown = new UnknownBird(description, location);
            _birds.Add(unknown);
            _points += 5;
        }
        else
        {
            //creates a known bird object and puts it in the list
            KnownBird known = new KnownBird(description, location, name);
            _birds.Add(known);
            _points += 10;
        }
        // I needed to return these two things so that my ChallangeManager could check the info the user
        // puts in to see if it matches the information a challenge is looking for
        return (name, location);
    }
    public void DisplayKnownSightings()
    {
        //filters through the whole list to display the sightings that are a KnownBird so the user can see
        // all the birds they know they've seen
        if(_birds.Count == 0)
        {
            Console.WriteLine("You don't have any birds in your list yet.");
        }
        else
        {
            int numberDisplay = 1;
            foreach(BirdSightings bird in _birds)
            {
                if(bird is KnownBird)
                {
                    Console.WriteLine($"{numberDisplay}. {bird.GetStringDetails()}");
                    numberDisplay++;
                }
            }
        }
    }
    public void MultipleSightings()
    {
        // creates a temporary list of all the known birds so it can search through and count repeats 
        // on sightings. Repeats are okay, if your list gets large enough you'll be able to see how many times you've
        // seen a bird
        List<KnownBird> temporaryKnownBirds = new List<KnownBird>();
        Console.Write("What birds do you want to see the count on? ");
        string birdName = Console.ReadLine();
        int count = 0;
        foreach(BirdSightings bird in _birds)
        {
            if(bird is KnownBird known)
            {
                temporaryKnownBirds.Add(known);
            }
        }
        foreach(KnownBird bird in temporaryKnownBirds)
        {
            if(bird.GetBirdName() == birdName)
            {
                count++;
            }
        }
        Console.WriteLine($"You have seen {count} {birdName}(s) so far.");
        //clears the list so that it doesn't stack on top of each other
        temporaryKnownBirds.Clear();
    }
    public void IdentifyUnknownBird()
    {
        //will display the unidentified birds, let the user choose one to identify
        //then it will provide a website to a bird guide to help, and from there allow the user to replace the unknown
        //bird for a known one, and award more points. The program will delete the old unknown bird after creating the new known bird
        List<UnknownBird> temporaryUnknownBirds = new List<UnknownBird>();
        int numberDisplay = 1;
        foreach(BirdSightings bird in _birds)
        {
            if(bird is UnknownBird unknown)
            {
                Console.WriteLine($"{numberDisplay}. {bird.GetStringDetails()}");
                temporaryUnknownBirds.Add(unknown);
                numberDisplay++;
            }
        }
        if(temporaryUnknownBirds.Count() == 0)
        {
            Console.WriteLine("You have no Unidentified birds");
            Thread.Sleep(2000);
        }
        else
        {
            Console.Write("Which of these would you like to try to identify? ");
            int choice = int.Parse(Console.ReadLine());
            UnknownBird selectedBird = temporaryUnknownBirds[choice - 1];
            Console.Clear();
            Console.WriteLine("");
            Console.WriteLine($"Description: {selectedBird.GetDescription()}, Location: {selectedBird.GetLocation()}");
            Console.WriteLine("Use this online guide to research what bird it could be: ");
            Console.WriteLine("https://www.audubon.org/bird-guide (ctrl click on the link)");
            Console.Write("Press enter when you are ready to identify the bird ");
            Console.ReadLine();
            Console.Write("What bird did you identify it as? (Type 'end' if you couldn't find it) ");
            string newBirdName = Console.ReadLine();
            if(newBirdName == "end")
            {
                Console.WriteLine("Keep researching what it might be!");
                Thread.Sleep(2000);
            }
            else
            {
                //removes the bird from the overall BirdSighting list because a new KnownBird exists
                KnownBird identifiedKnownBird = new KnownBird(selectedBird.GetDescription(), selectedBird.GetLocation(), newBirdName);
                _birds.Add(identifiedKnownBird);
                _points += 5;
                _birds.Remove(selectedBird);
            }
        }
    }
    public int GetSightingPoints()
    {
        // gets the points from this class to use in PointTracker
        return _points;
    }
    public void SetSightingPoints(int points)
    {
        // gives the FileManager the ability to set points when it loads in a file
        _points = points;
    }
    
    public int GetNumberOfBirds()
    {
        //will return the count of how many sightings are in the list
        return _birds.Count();
    }
    public List<BirdSightings> GetBirdSightings()
    {
        //returns the list object for use in FileManager
        return _birds;
    }
    public void SetJournalList(BirdSightings info)
    {
        // used to add to the list from FileManager
        _birds.Add(info);
    }
}