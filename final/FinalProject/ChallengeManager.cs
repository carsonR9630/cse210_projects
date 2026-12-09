using System.Runtime.InteropServices;

public class ChallengeManager
{
   //abstracts
   private int _points;
   private List<BirdingChallenges> _challenges = new List<BirdingChallenges>();
   //behaviors
   public void DisplayActiveChallenges()
    {
        //will display the list of challenges the user has started
    }
    public void StartChallenge()
    {
        //will add challenges to the list
    }
    public void CheckChallengeComplete()
    {
        //will check the FieldJournal list to see whether it should be completed
        //will be called after every entry to the journal, to check, and award points if criteria is met
    }
    public int GetChallengePoints()
    {
        // gets points from this class for PointTracker
        return _points;
    }
}