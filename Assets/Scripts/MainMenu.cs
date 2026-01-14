using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Setări")]
    public string gameSceneName = "SampleScene";
    public GameObject controlsPanel;

    [Header("Butonul Continue")]
    public Button continueButton; 
    public TextMeshProUGUI continueText;

    private void Start()
    {
        if (continueButton != null)
        {
            if (PlayerPrefs.HasKey("SaveX"))
            {
                continueButton.interactable = true;
                if (continueText != null) continueText.alpha = 1f;
            }
            else
            {
                continueButton.interactable = false;
                if (continueText != null) continueText.alpha = 0.5f; 
            }
        }

        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (controlsPanel != null && controlsPanel.activeSelf)
            {
                CloseControls();
            }
        }
    }

    public void ContinueGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void NewGame()
    {
        PlayerPrefs.DeleteAll();
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(true);
    }

    public void CloseControls()
    {
        if (controlsPanel != null) controlsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("EXIT JOC!");
        Application.Quit();
    }
}