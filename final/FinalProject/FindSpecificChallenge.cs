public class FindSpecificChallenge : BirdingChallenges
{
    //attribute
    private string _targetBird;
    //constructor
    public FindSpecificChallenge(string challengeName, string description, string targetBird) : base(challengeName, description, targetBird)
    {
        challengeName = "FindSpecificChallenge";
        description = $"You are looking for a {_targetBird}";
        _targetBird = targetBird;
    }
}