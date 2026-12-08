using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class _collectibleSpawner : MonoBehaviour
{
    [Header("Collectible Prefabs")]
    public GameObject[] collectiblePrefabs;

    [Header("Spawn Settings")]
    public int collectibleCount = 10;
    public float minX = 2f;
    public float maxX = 95f;
    public float groundY = -4.5f;
    public float minGap = 2f;

    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (StageBattleState.collectiblesByScene.ContainsKey(currentScene))
        {
            RestoreUncollectedItems(currentScene);
        }
        else
        {
            SpawnFreshCollectibles(currentScene);
        }
    }

    void SpawnFreshCollectibles(string sceneName)
    {
        if (collectiblePrefabs == null || collectiblePrefabs.Length == 0 || collectibleCount <= 0) return;

        var newList = new List<StageBattleState.SpawnedCollectibleData>();
        float segmentWidth = (maxX - minX) / collectibleCount;
        float halfGap = Mathf.Min(minGap * 0.5f, segmentWidth * 0.45f);

        for (int i = 0; i < collectibleCount; i++)
        {
            float segmentStart = minX + (i * segmentWidth);
            float segmentEnd = segmentStart + segmentWidth;

            float randomX = Random.Range(segmentStart + halfGap, segmentEnd - halfGap);
            int randomIndex = Random.Range(0, collectiblePrefabs.Length);

            newList.Add(new StageBattleState.SpawnedCollectibleData
            {
                prefabIndex = randomIndex,
                xPosition = randomX,
                isCollected = false
            });

            SpawnSingleCollectible(randomIndex, randomX, i);
        }

        StageBattleState.collectiblesByScene[sceneName] = newList;
    }

    void RestoreUncollectedItems(string sceneName)
    {
        var list = StageBattleState.collectiblesByScene[sceneName];
        for (int i = 0; i < list.Count; i++)
        {
            if (!list[i].isCollected)
            {
                SpawnSingleCollectible(list[i].prefabIndex, list[i].xPosition, i);
            }
        }
    }

    void SpawnSingleCollectible(int prefabIndex, float xPos, int slotIndex)
    {
        Vector2 spawnPos = new Vector2(xPos, groundY);
        GameObject item = Instantiate(collectiblePrefabs[prefabIndex], spawnPos, Quaternion.identity);

        Collectibles script = item.GetComponent<Collectibles>();
        if (script != null)
        {
            script.slotIndex = slotIndex;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(minX, groundY, 0), new Vector3(maxX, groundY, 0));
    }
}