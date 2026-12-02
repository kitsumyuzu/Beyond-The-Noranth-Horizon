using UnityEngine;
using UnityEngine.SceneManagement;

public class BattlePrompt : MonoBehaviour
{
    public static BattlePrompt instance;

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private string battleSceneName = "BattleMode";

    [Header("Player Control")]
    [SerializeField] private MonoBehaviour playerMovementScript;
    [SerializeField] private Rigidbody2D playerRigidbody;

    private string pendingEnemyType;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    public void OpenPrompt(string enemyType)
    {
        pendingEnemyType = enemyType;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        SetPlayerFrozen(true);
    }

    public void OnFightClicked()
    {
        BattleData.EncounteredEnemyType = pendingEnemyType;
        BattleData.ReturnSceneName = SceneManager.GetActiveScene().name;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        SceneManager.LoadScene(battleSceneName);
    }

    public void OnCancelClicked()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        SetPlayerFrozen(false);
    }

    private void SetPlayerFrozen(bool frozen)
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = !frozen;
        }

        if (frozen && playerRigidbody != null)
        {
            playerRigidbody.velocity = Vector2.zero;
        }
    }
}
