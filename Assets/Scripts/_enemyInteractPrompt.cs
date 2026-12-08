using UnityEngine;

public class _enemyInteractPrompt : MonoBehaviour
{
    [HideInInspector] public int slotIndex = -1;

    [Header("Enemy Identity")]
    [SerializeField] public string enemyId = "Enemy_1"; // Set to Enemy_1, Enemy_2, Enemy_3, or Enemy_4 on each prefab
    [SerializeField] public string encounterMessage = "A wild slime blocks your path! Engage in battle?";

    [Header("UI Prompt")]
    public GameObject interactPrompt;
    private bool playerInRange = false;

    void Start()
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (BattleDialogueManager.Instance != null && !BattleDialogueManager.Instance.battleDialoguePanel.activeSelf)
            {
                if (interactPrompt != null)
                {
                    interactPrompt.SetActive(false);
                }
                BattleDialogueManager.Instance.OpenBattleDialogue(enemyId, encounterMessage, slotIndex);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }
        }
    }
}
