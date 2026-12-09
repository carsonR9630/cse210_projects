using System.ComponentModel;

public abstract class BirdingChallenges
{
    //attributes
    private string _challengeName;
    private string _description;
    private string _goal;
    private bool _isCompleted;
    // constructor
    public BirdingChallenges(string challengeName, string description, string goal)
    {
        _challengeName = challengeName;
        _description = description;
        _goal = goal;
        _isCompleted = false;
    }
    //behaviors
    public bool GetCompleted()
    {
        return _isCompleted;
    }
    public string GetDescription()
    {
        return _description;
    }
    public string GetSaveString()
    {
        return $"{_challengeName},{_description},{_goal}";
    }
    public void CompleteChallenge(string userInput)
    {
        if(userInput == _goal)
        {
            _isCompleted = true;
        }
    }
}
