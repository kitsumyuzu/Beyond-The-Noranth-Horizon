using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class BattleDialogueManager : MonoBehaviour
{
    public static BattleDialogueManager Instance;

    [Header("UI & Player References")]
    public GameObject battleDialoguePanel;
    public TextMeshProUGUI dialogueText;
    public _playerMovement playerMovement;

    [Header("Scene Transition")]
    public string battleSceneName = "BattleMode";

    private string pendingEnemyId;
    private int pendingSlotIndex = -1;

    void Awake()
    {
        Instance = this;
        if (battleDialoguePanel != null)
        {
            battleDialoguePanel.SetActive(false);
        }
    }

    void Start()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (StageBattleState.returningFromBattle && StageBattleState.savedSceneName == currentScene && playerMovement != null)
        {
            Vector3 pos = playerMovement.transform.position;
            pos.x = StageBattleState.savedPlayerX;
            playerMovement.transform.position = pos;

            StageBattleState.returningFromBattle = false;
        }
    }

    public void OpenBattleDialogue(string enemyId, string promptMessage, int slotIndex)
    {
        pendingEnemyId = enemyId;
        pendingSlotIndex = slotIndex;

        if (dialogueText != null) dialogueText.text = promptMessage;
        if (battleDialoguePanel != null) battleDialoguePanel.SetActive(true);
        if (playerMovement != null) playerMovement.enabled = false;
    }

    public void StartBattle()
    {
        if (playerMovement != null)
        {
            StageBattleState.savedPlayerX = playerMovement.transform.position.x;
        }
        StageBattleState.currentEnemySlotIndex = pendingSlotIndex;
        StageBattleState.savedSceneName = SceneManager.GetActiveScene().name;

        PlayerPrefs.SetString("CurrentEnemyId", pendingEnemyId);
        PlayerPrefs.SetString("ReturnScene", SceneManager.GetActiveScene().name);
        SceneManager.LoadScene(battleSceneName);
    }

    public void CancelDialogue()
    {
        if (battleDialoguePanel != null) battleDialoguePanel.SetActive(false);
        if (playerMovement != null) playerMovement.enabled = true;
    }
}
