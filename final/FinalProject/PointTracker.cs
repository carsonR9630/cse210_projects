public class PointTracker
{
    //attributes
    private int _totalPoints;
    private int _level = 1;

    //behavior
    public void ComputeTotalPoints(int sighting, int challenge)
    {
        //calls the FieldJournal and ChallengeManager points and add them to _totalPoints
        _totalPoints = sighting + challenge;
    }
    public int GetTotalPoints()
    {
        //return the value of totalPoints
        return _totalPoints;
    }

    public void SetLevel()
    {
        //users start at level 1
        _level = 1;
        //determines level based on the points earned
        int pointsNeeded = 100;
        while(_totalPoints >= pointsNeeded)
        {
            _level++;
            // increases the pointsNeeded so that users can level up indefintely
            pointsNeeded += 100;
        }
    }
    public int GetLevel()
    {
        //returns the users level so it can get displayed
        return _level;
    }
}