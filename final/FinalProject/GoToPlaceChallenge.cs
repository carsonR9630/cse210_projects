public class GoToPlaceChallenge : BirdingChallenges
{
    //attribute
    private string _targetLocation;
    //constructor
    public GoToPlaceChallenge(string targetLocation) : base("GoToPlaceChallenge", $"You are planning on going to {targetLocation}", targetLocation)
    {
        _targetLocation = targetLocation;
    }
    //GoToPlaceChallenge is looking for a location
    public override string GetGoal()
    {
        return _targetLocation;
    }
}