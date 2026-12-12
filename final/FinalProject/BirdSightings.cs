public abstract class BirdSightings
{
    //attributes
    private string _description;
    private string _location;

    //behaviors
    public BirdSightings(string description, string location)
    {
        //I did not include name because Unknown bird doesn't have a name
        _description = description;
        _location = location;
    }
    //found I needed both just description and just location for other classes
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