public class PointTracker
{
    //attributes
    private int _totalPoints;
    private int _level;

    //behavior
    public void SetTotalPoints()
    {
        //will call the FieldJournal and ChallengeManager points and add them to _totalPoints
    }
    public int GetTotalPoints()
    {
        //return the value of totalPoints
        return _totalPoints;
    }
    public void SetLevel()
    {
        //will determine level based on the points earned
    }
    public int GetLevel()
    {
        //will set the users level and return it so that it can be displayed
        return _level;
    }
}