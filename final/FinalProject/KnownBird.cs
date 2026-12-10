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
        return $"Bird: {_birdName} - Location: {GetLocation()}  ~ Description: '{GetDescription()}'";
    }
    public override string GetSaveString()
    {
        return $"KnownBird,{_birdName},{GetLocation()},{GetDescription()}";
    }
}