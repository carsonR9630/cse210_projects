public class KnownBird : BirdSightings
{
    //atributes
    private string _birdName;
    
    //behaviors
    public KnownBird(string description, string location, string birdName) : base(description, location)
    {
        _birdName = birdName;
    }
    public override string GetStringDetails()
    {
        return $"{_birdName}: {GetLocation()}  ~ {GetDescription()}";
    }
    public override string GetSaveString()
    {
        return $"KnownBird,{_birdName},{GetLocation()},{GetDescription()}";
    }
}