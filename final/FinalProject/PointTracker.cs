public class PointTracker
{
    //attributes
    private int _totalPoints;
    private int _level;

    //behavior
    public int GetTotalPoints()
    {
        //will get the points from ChallengeManager and FieldJournal and add them to _totalPoints, and return the value
        return _totalPoints;
    }
    public int GetLevel()
    {
        //will set the users level and return it so that it can be displayed
        return _level;
    }
}