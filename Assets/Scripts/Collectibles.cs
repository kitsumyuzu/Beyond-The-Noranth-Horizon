using UnityEngine;
using UnityEngine.SceneManagement;

public class Collectibles : MonoBehaviour
{
    [Header("Collectible Settings")]
    public int value = 1;
    [HideInInspector] public int slotIndex = -1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        string currentScene = SceneManager.GetActiveScene().name;

        if (StageBattleState.collectiblesByScene.TryGetValue(currentScene, out var list))
        {
            if (slotIndex >= 0 && slotIndex < list.Count)
            {
                var data = list[slotIndex];
                data.isCollected = true;
                list[slotIndex] = data;
            }
        }

        if (CollectibleManager.Instance != null)
        {
            CollectibleManager.Instance.AddCollectible(value);
        }

        Destroy(gameObject);
    }
}