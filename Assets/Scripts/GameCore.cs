using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCore : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text versionText;
    [SerializeField] private GameObject settingMenuPanel;
    [SerializeField] private GameObject mapMenuPanel;

    [Header("Audio")]
    [SerializeField] private AudioClip clickSound;

    [Header("Settings")]
    [SerializeField] private string fallbackVersion = "1.0";

    private void Start()
    {
        if (settingMenuPanel != null)
        {
            settingMenuPanel.SetActive(false);
        }

        UpdateVersionText();
    }

    private void UpdateVersionText()
    {
        if (versionText == null)
        {
            Debug.LogWarning($"Version Text is NULL on GameObject: {gameObject.name}");
            return;
        }

        string version = string.IsNullOrEmpty(Application.version) ? fallbackVersion : Application.version;
        versionText.text = $"v{version}";
    }

    public void PlayButtonClick()
    {
        if (SoundManager.Instance != null && clickSound != null)
        {
            SoundManager.Instance.PlaySoundFXClip(clickSound, transform, 1f);
        }
    }

    public void OnStartClicked()
    {
        PlayButtonClick();
        if (mapMenuPanel != null)
        {
            mapMenuPanel.SetActive(true);
        }
    }

    public void OnCloseStartClicked()
    {
        PlayButtonClick();
        if (mapMenuPanel != null)
        {
            mapMenuPanel.SetActive(false);
        }
    }

    public void OnOpenSettingsClicked()
    {
        PlayButtonClick();
        if (settingMenuPanel != null)
        {
            settingMenuPanel.SetActive(true);
        }
    }

    public void OnCloseSettingsClicked()
    {
        PlayButtonClick();
        if (settingMenuPanel != null)
        {
            settingMenuPanel.SetActive(false);
        }
    }

    public void OnExitClicked()
    {
        PlayButtonClick();
        Application.Quit();
    }

    public void ChooseMap(string sceneName)
    {
        PlayButtonClick();
        SceneManager.LoadScene(sceneName);
    }
}
