public class UnknownBird : BirdSightings
{
    //no attributes of it's own

    //behaviors
    public UnknownBird(string description, string location) : base(description, location)
    {
        
    }
    public override string GetStringDetails()
    {
        return $"Unidentified bird - Location: {GetLocation()}  ~  Description: '{GetDescription()}'";
    }
    public override string GetSaveString()
    {
        return $"UnknownBird,{GetLocation()},{GetDescription()}";
    }
}