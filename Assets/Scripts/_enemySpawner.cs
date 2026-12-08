using UnityEngine;
using UnityEngine.SceneManagement;

public class _enemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject[] enemyPrefabs;

    [Header("Spawn Settings")]
    public int enemyCount = 5;
    public float minX = -0.2f;
    public float maxX = 99.6f;
    public float groundY = -5f;
    public float minGap = 4f;

    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (StageBattleState.returningFromBattle && StageBattleState.savedSceneName == currentScene)
        {
            RestoreSurvivingEnemies();
        }
        else
        {
            StageBattleState.ResetForNewStage(currentScene);
            SpawnFreshEnemies();
        }
    }

    void SpawnFreshEnemies()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || enemyCount <= 0) return;

        float segmentWidth = (maxX - minX) / enemyCount;
        float halfGap = Mathf.Min(minGap * 0.5f, segmentWidth * 0.45f);

        for (int i = 0; i < enemyCount; i++)
        {
            float segmentStart = minX + (i * segmentWidth);
            float segmentEnd = segmentStart + segmentWidth;

            float randomX = Random.Range(segmentStart + halfGap, segmentEnd - halfGap);
            int randomIndex = Random.Range(0, enemyPrefabs.Length);

            StageBattleState.stageEnemies.Add(new StageBattleState.SpawnedEnemyData
            {
                prefabIndex = randomIndex,
                xPosition = randomX,
                isDefeated = false
            });

            SpawnSingleEnemy(randomIndex, randomX, i);
        }
    }

    void RestoreSurvivingEnemies()
    {
        for (int i = 0; i < StageBattleState.stageEnemies.Count; i++)
        {
            var data = StageBattleState.stageEnemies[i];
            if (!data.isDefeated)
            {
                SpawnSingleEnemy(data.prefabIndex, data.xPosition, i);
            }
        }
    }

    void SpawnSingleEnemy(int prefabIndex, float xPos, int slotIndex)
    {
        Vector2 spawnPos = new Vector2(xPos, groundY);
        GameObject enemy = Instantiate(enemyPrefabs[prefabIndex], spawnPos, Quaternion.identity);

        _enemyInteractPrompt prompt = enemy.GetComponent<_enemyInteractPrompt>();
        if (prompt != null)
        {
            prompt.slotIndex = slotIndex;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(minX, groundY, 0), new Vector3(maxX, groundY, 0));
    }
}