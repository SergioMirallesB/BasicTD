using System;
using UnityEngine;

public static class EventsManager
{
    public static event Action<int> EnemyReachedEnd;
    public static void InvokeEnemyReachedEnd (int damage) { EnemyReachedEnd?.Invoke(damage); }


    public static event Action<int> EnemyCountModified;
    public static void InvokeEnemyCountModified (int modifier) { EnemyCountModified?.Invoke(modifier); }




    public static event Action<Base> BaseSelected;
    public static void InvokeBaseSelected(Base selectedBase) { BaseSelected?.Invoke(selectedBase); }



    public static event Action<GameObject> BuyTurret;
    public static void InvokeBuyTurret(GameObject turret) { BuyTurret?.Invoke(turret); }





    public static event Action RoundStarted;
    public static void InvokeRoundStarted() { RoundStarted?.Invoke(); }



    public static event Action RoundFinished;
    public static void InvokeRoundFinished() { RoundFinished?.Invoke(); }

}
