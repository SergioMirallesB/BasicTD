using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventsManager
{
    // ROUND RELATED EVENTS
    public static event Action RoundStarted;
    public static void InvokeRoundStarted() { RoundStarted?.Invoke(); }


    public static event Action RoundFinished;
    public static void InvokeRoundFinished() { RoundFinished?.Invoke(); }

    public static event Action<bool> FinishGame;
    public static void InvokeFinishGame(bool victory) { FinishGame?.Invoke(victory); }


    // ENEMY EVENTS
    public static event Action<int> EnemyReachedEnd;
    public static void InvokeEnemyReachedEnd (int damage) { EnemyReachedEnd?.Invoke(damage); }


    public static event Action<int> EnemyCountModified;
    public static void InvokeEnemyCountModified (int modifier) { EnemyCountModified?.Invoke(modifier); }
    
    public static event Action<Dictionary<LootEnum, int>> ReceiveLoot;
    public static void InvokeReceiveLoot(Dictionary<LootEnum,int> loot) { ReceiveLoot?.Invoke(loot); }


    // TURRET PLACEMENT EVENTS
    public static event Action<Base> BaseSelected;
    public static void InvokeBaseSelected(Base selectedBase) { BaseSelected?.Invoke(selectedBase); }


    public static event Action<GameObject,bool> DisplayInfoTurret;
    public static void InvokeDisplayInfoTurret(GameObject turret, bool fromShop) { DisplayInfoTurret?.Invoke(turret, fromShop); }


    public static event Action<GameObject> BuyTurret;
    public static void InvokeBuyTurret(GameObject turret) { BuyTurret?.Invoke(turret); }

    public static event Action<GameObject> SellTurret;
    public static void InvokeSellTurret(GameObject turret) { SellTurret?.Invoke(turret); }


    // UI RELATED EVENTS
    public static event Action UpdateUI;
    public static void InvokeUpdateUI() { UpdateUI?.Invoke(); }




}
