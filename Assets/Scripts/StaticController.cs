public static class StaticController
{
    public static int totalLevels = 4;
    private static GameData persistentData;

    public static GameData GetPersistentData() {return persistentData; }
    public static void SetPersistentData(GameData gd) { persistentData = gd; }



}

