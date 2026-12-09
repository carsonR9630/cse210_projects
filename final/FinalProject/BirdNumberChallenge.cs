public class BirdNumberChallenge : BirdingChallenges
{
    //attribute
    private string _numberSightings;
    //constructor
    public BirdNumberChallenge(string challengeName, string description, string numberSightings) : base(challengeName, description, numberSightings)
    {
        challengeName = "BirdNumberChallenge";
        description = $"Your goal is to see {_numberSightings} birds";
        _numberSightings = numberSightings;
    }
}