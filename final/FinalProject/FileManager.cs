using System.IO;
public class FileManager
{
    //attributes
    private string _filename;

    //behavior
    public void LoadFile(FieldJournal j, ChallengeManager c)
    {
        //load file from txt file into the program
        Console.Write("What is the name of the file you want to load? ");
        _filename = Console.ReadLine();
        string[] lines = System.IO.File.ReadAllLines(_filename);
        j.SetSightingPoints(int.Parse(lines[0]));
        c.SetChallengePoint(int.Parse(lines[1]));
        for(int i = 2; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split("|");
            string objectType = parts[0];
            if(objectType == "KnownBird")
            {
                KnownBird k = new KnownBird(parts[3], parts[2], parts[1]);
                j.SetJournalList(k);
            }
            else if(objectType == "UnknownBird")
            {
                UnknownBird u = new UnknownBird(parts[2], parts[1]);
                j.SetJournalList(u);
            }
            else if(objectType == "FindSpecificChallenge")
            {
                FindSpecificChallenge f = new FindSpecificChallenge(parts[1]);
                c.SetChallengeList(f);
            }
            else if(objectType == "BirdNumberChallenge")
            {
                BirdNumberChallenge b = new BirdNumberChallenge(parts[1]);
                c.SetChallengeList(b);
            }
            else if(objectType == "GoToPlaceChallenge")
            {
                GoToPlaceChallenge g = new GoToPlaceChallenge(parts[1]);
                c.SetChallengeList(g);
            }
        }
    }  
    public void SaveFile(int challengePoints, int sightingPoints, List<BirdSightings> birds, List<BirdingChallenges> challenges)
    {
        //will combine the save strings of both the FieldJournal list and the ChallengeManager 
        //list into one file to save for later
        Console.Write("What do you want to call this file? (make sure it is a txt file) ");
        _filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            outputFile.WriteLine(sightingPoints);
            outputFile.WriteLine(challengePoints);
            foreach(BirdSightings bird in birds)
            {
                outputFile.WriteLine(bird.GetSaveString());
            }
            foreach(BirdingChallenges challenge in challenges)
            {
                outputFile.WriteLine(challenge.GetSaveString());
            }
        }
    }

}