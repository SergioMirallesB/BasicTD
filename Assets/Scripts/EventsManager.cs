using System;

public static class EventsManager
{
    public static event Action<int> EnemyReachedEnd;
    public static void InvokeEnemyReachedEnd (int damage) { EnemyReachedEnd?.Invoke(damage); }


    public static event Action<int> EnemyCountModified;
    public static void InvokeEnemyCountModified (int modifier) { EnemyCountModified?.Invoke(modifier); }







    public static event Action RoundStarted;
    public static void InvokeRoundStarted() { RoundStarted?.Invoke(); }



    public static event Action RoundFinished;
    public static void InvokeRoundFinished() { RoundFinished?.Invoke(); }

}
