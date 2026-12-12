using System.ComponentModel;

public abstract class BirdingChallenges
{
    //attributes
    private string _challengeName;
    private string _description;
    private string _goal;
    // constructor
    public BirdingChallenges(string challengeName, string description, string goal)
    {
        _challengeName = challengeName;
        _description = description;
        _goal = goal;
    }
    //behaviors
    public string GetDescription()
    {
        return _description;
    }
    // all the child classes have the same save string
    public string GetSaveString()
    {
        return $"{_challengeName}|{_goal}";
    }
    // Each challenge has a goal its looking for and GetGoal gets the goal
    public abstract string GetGoal();
}
