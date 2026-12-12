public class BirdNumberChallenge : BirdingChallenges
{
    //attribute
    private string _numberSightings;
    //constructor
    public BirdNumberChallenge(string numberSightings) : base("BirdNumberChallenge", $"Your goal is to see {numberSightings} birds", numberSightings)
    {
        _numberSightings = numberSightings;
    }
    // BirdNumberChallenge is looking for a number of sightings
    public override string GetGoal()
    {
        return _numberSightings;
    }
}