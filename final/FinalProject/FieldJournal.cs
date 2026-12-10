public class FieldJournal
{
    //attributes
    private List<BirdSightings> _birds = new List<BirdSightings>();
    private int _points;
    //behaviors
    public (string name, string location) RecordSightings()
    {
        // will add a users sightings to the list, and award points based on what kind of sighting is recorded
        Console.Write("What kind of bird did you see? (if you don't know the type, type 'unknown') ");
        string name = Console.ReadLine();
        Console.Write("How would you describe the bird? ");
        string description = Console.ReadLine();
        Console.Write("Where did you see this bird? ");
        string location = Console.ReadLine();
        if(name == "unknown")
        {
            UnknownBird unknown = new UnknownBird(description, location);
            _birds.Add(unknown);
            _points += 5;
        }
        else
        {
            KnownBird known = new KnownBird(description, location, name);
            _birds.Add(known);
            _points += 10;
        }
        return (name, location);
    }
    public void DisplayKnownSightings()
    {
        //will filter through the whole list to display the sightings that are a KnownBird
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
    public void MultipleSightings()
    {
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
        }
        else
        {
            KnownBird identifiedKnownBird = new KnownBird(selectedBird.GetDescription(), selectedBird.GetLocation(), newBirdName);
            _birds.Add(identifiedKnownBird);
            _points += 5;
            _birds.Remove(selectedBird);
        }
    }
    public int GetSightingPoints()
    {
        // gets the points from this class to use in PointTracker
        return _points;
    }
    public int GetNumberOfBirds()
    {
        //will return the count of how many sightings are in the list
        return _birds.Count();
    }
}