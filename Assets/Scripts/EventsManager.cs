using System;

public static class EventsManager
{
    public static event Action<int> EnemyReachedEnd;

    public static void InvokeEnemyReachedEnd (int damage) { EnemyReachedEnd?.Invoke(damage); }

}
