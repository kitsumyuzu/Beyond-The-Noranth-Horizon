using UnityEngine;
using UnityEngine.SceneManagement;

public class StageTeleporter : MonoBehaviour
{
    [Header("Destination")]
    [SerializeField] private string targetSceneName = "Stage 2";

    [Header("Trigger Mode")]
    [Tooltip("If checked, player must press the interact key. If unchecked, teleports immediately on touch.")]
    [SerializeField] private bool requireKeyPress = true;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private GameObject interactionPrompt;

    [Header("Audio (Optional)")]
    [SerializeField] private AudioClip teleportSound;

    private bool playerInRange = false;
    private bool isTeleporting = false;

    private void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        if (requireKeyPress && playerInRange && !isTeleporting && Input.GetKeyDown(interactKey))
        {
            Teleport();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || isTeleporting) return;

        playerInRange = true;

        if (requireKeyPress)
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
            }
        }
        else
        {
            Teleport();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    public void Teleport()
    {
        if (isTeleporting) return;
        isTeleporting = true;

        if (SoundManager.instance != null && teleportSound != null)
        {
            SoundManager.instance.PlaySoundFXClip(teleportSound, transform, 1f);
        }

        SceneManager.LoadScene(targetSceneName);
    }
}