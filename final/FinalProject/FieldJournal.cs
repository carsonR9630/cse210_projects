public class FieldJournal
{
    //attributes
    private List<BirdSightings> _birds = new List<BirdSightings>();
    private int _points;
    //behaviors
    public void RecordSightings()
    {
        // will add a users sightings to the list, and award points based on what kind of sighting is recorded 
    }
    public void DisplayKnownSightings()
    {
        //will filter through the whole list to display the sightings that are a KnownBird
    }
    public void IdentifyUnknownBird()
    {
        //will display the unidentified birds, let the user choose one to identify
        //then it will provide a website to a bird guide to help, and from there allow the user to replace the unknown
        //bird for a known one, and award more points. The program will delete the old unknown bird after creating the new known bird
    }
    public int GetPoints()
    {
        // gets the points from this class to use in other classes
        return _points;
    }
    public int GetNumberOfBirds()
    {
        //will return the count of how many sightings are in the list
        return 0;
    }
}