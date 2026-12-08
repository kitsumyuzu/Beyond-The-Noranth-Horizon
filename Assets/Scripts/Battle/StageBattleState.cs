using System.Collections.Generic;
using UnityEngine;

public static class StageBattleState
{
    public struct SpawnedEnemyData
    {
        public int prefabIndex;
        public float xPosition;
        public bool isDefeated;
    }

    public static string savedSceneName = "";
    public static bool returningFromBattle = false;
    public static float savedPlayerX = 0f;
    public static int currentEnemySlotIndex = -1;

    public static List<SpawnedEnemyData> stageEnemies = new List<SpawnedEnemyData>();

    public static void ResetForNewStage(string sceneName)
    {
        savedSceneName = sceneName;
        returningFromBattle = false;
        currentEnemySlotIndex = -1;
        stageEnemies.Clear();
    }

    public struct SpawnedCollectibleData
    {
        public int prefabIndex;
        public float xPosition;
        public bool isCollected;
    }

    // Saves collectible state separately for each scene name
    public static Dictionary<string, List<SpawnedCollectibleData>> collectiblesByScene
        = new Dictionary<string, List<SpawnedCollectibleData>>();

    public static bool usedTeleporter = false;
    public static string targetSpawnPointName = "";

    public static bool AreAllEnemiesDefeated()
    {
        if (stageEnemies == null || stageEnemies.Count == 0) return true;

        for (int i = 0; i < stageEnemies.Count; i++)
        {
            if (!stageEnemies[i].isDefeated)
            {
                return false;
            }
        }

        return true;
    }
}