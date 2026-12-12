public class FindSpecificChallenge : BirdingChallenges
{
    //attribute
    private string _targetBird;
    //constructor
    public FindSpecificChallenge(string targetBird) : base("FindSpecificChallenge", $"You are looking for a {targetBird}", targetBird)
    {
        _targetBird = targetBird;
    }
    //FindSpecificChallenge is looking for a specific bird
    public override string GetGoal()
    {
        return _targetBird;
    }
}