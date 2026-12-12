public class UnknownBird : BirdSightings
{
    //no attributes of it's own, it shares all of BirdSightings attributes

    //behaviors
    public UnknownBird(string description, string location) : base(description, location)
    {
        
    }
    //Gets the string for displaying this objects information
    public override string GetStringDetails()
    {
        return $"Unidentified bird - Location: {GetLocation()}  ~  Description: '{GetDescription()}'";
    }
    // the string we save
    public override string GetSaveString()
    {
        return $"UnknownBird|{GetLocation()}|{GetDescription()}";
    }
}