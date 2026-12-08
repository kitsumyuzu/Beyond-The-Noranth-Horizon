using UnityEngine;
using UnityEngine.SceneManagement;

public class StageTeleporter : MonoBehaviour
{
    [Header("Destination Settings")]
    public string targetSceneName;
    public string destinationSpawnName;

    [Header("Behavior & Lock")]
    public bool requireAllEnemiesDefeated = true; // True for forward teleporter, False for backward teleporter
    public bool requireInteractKey = false;       // Check true if player must press E; false for instant walk-in
    public GameObject interactPrompt;             // Optional: "E" prompt above the portal
    public GameObject lockedVisual;               // Optional: closed gate / red icon
    public GameObject unlockedVisual;             // Optional: open portal / green arrow

    private bool playerInRange = false;

    void Start()
    {
        if (interactPrompt != null) interactPrompt.SetActive(false);
        UpdateTeleporterVisuals();

        // Check if the player just arrived from another stage via teleporter
        if (StageBattleState.usedTeleporter && !string.IsNullOrEmpty(StageBattleState.targetSpawnPointName))
        {
            GameObject spawnPoint = GameObject.Find(StageBattleState.targetSpawnPointName);
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (spawnPoint != null && player != null)
            {
                Vector3 pos = player.transform.position;
                pos.x = spawnPoint.transform.position.x;
                player.transform.position = pos;
            }

            StageBattleState.usedTeleporter = false;
            StageBattleState.targetSpawnPointName = "";
        }
    }

    void Update()
    {
        if (requireInteractKey && playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            TryTeleport();
        }
    }

    void UpdateTeleporterVisuals()
    {
        bool isUnlocked = !requireAllEnemiesDefeated || StageBattleState.AreAllEnemiesDefeated();

        if (lockedVisual != null) lockedVisual.SetActive(!isUnlocked);
        if (unlockedVisual != null) unlockedVisual.SetActive(isUnlocked);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (requireInteractKey)
        {
            bool isUnlocked = !requireAllEnemiesDefeated || StageBattleState.AreAllEnemiesDefeated();
            if (isUnlocked && interactPrompt != null)
            {
                interactPrompt.SetActive(true);
            }
        }
        else
        {
            TryTeleport();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        if (interactPrompt != null) interactPrompt.SetActive(false);
    }

    void TryTeleport()
    {
        if (requireAllEnemiesDefeated && !StageBattleState.AreAllEnemiesDefeated())
        {
            Debug.Log("Teleporter is locked! Defeat all enemies first.");
            return;
        }

        StageBattleState.returningFromBattle = false;
        StageBattleState.usedTeleporter = true;
        StageBattleState.targetSpawnPointName = destinationSpawnName;

        SceneManager.LoadScene(targetSceneName);
    }
}