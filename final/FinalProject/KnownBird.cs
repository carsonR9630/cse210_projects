public class KnownBird : BirdSightings
{
    //atributes
    private string _birdName;
    
    //behaviors
    public KnownBird(string description, string location, string birdName) : base(description, location)
    {
        _birdName = birdName;
    }
    public string GetBirdName()
    {
        return _birdName;
    }
    public override string GetStringDetails()
    {
        //this makes the format for when we display the information the class holds
        return $"Bird: {_birdName} - Location: {GetLocation()}  ~ Description: '{GetDescription()}'";
    }
    public override string GetSaveString()
    {
        //the string that gets saved by FileManager
        return $"KnownBird|{_birdName}|{GetLocation()}|{GetDescription()}";
    }
}