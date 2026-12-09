public class GoToPlaceChallenge : BirdingChallenges
{
    //attribute
    private string _targetLocation;
    //constructor
    public GoToPlaceChallenge(string challengeName, string description, string targetLocation) : base(challengeName, description, targetLocation)
    {
        challengeName = "GoToPlaceChallenge";
        description = $"You are planning on going to {_targetLocation}";
        _targetLocation = targetLocation;
    }
}