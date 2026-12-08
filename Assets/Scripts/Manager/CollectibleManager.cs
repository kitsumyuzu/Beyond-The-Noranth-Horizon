using UnityEngine;
using TMPro;

public class CollectibleManager : MonoBehaviour
{
    public static CollectibleManager Instance;

    [Header("HUD UI")]
    public TextMeshProUGUI collectibleText;

    private static int totalCollected = 0;

    void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void AddCollectible(int amount)
    {
        totalCollected += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (collectibleText != null)
        {
            collectibleText.text = totalCollected.ToString();
        }
    }
}