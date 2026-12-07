public abstract class BirdSightings
{
    //attributes
    private string _description;
    private string _location;

    //behaviors
    public BirdSightings(string description, string location)
    {
        _description = description;
        _location = location;
    }
    public string GetDescription()
    {
        return _description;
    }
    public string GetLocation()
    {
        return _location;
    }
    public abstract string GetStringDetails();
    public abstract string GetSaveString();
}