using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndGameNPC : MonoBehaviour
{
    [Header("Setări UI")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Setări Dialog Final")]
    [TextArea(3, 10)]
    public string[] sentences;

    [Header("Setări Scena")]
    public string mainMenuSceneName = "MainMenu";

    private bool isPlayerClose = false;
    private int index = 0;
    private bool isTalking = false;

    void Update()
    {
        // Detectăm tasta E
        if (isPlayerClose && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isTalking)
            {
                StartDialogue();
            }
            else
            {
                NextSentence();
            }
        }
    }

    void StartDialogue()
    {
        isTalking = true;
        dialoguePanel.SetActive(true);
        index = 0;
        dialogueText.text = sentences[index];
    }

    void NextSentence()
    {
        index++;

        if (index < sentences.Length)
        {
            dialogueText.text = sentences[index];
        }
        else
        {
            FinishGame();
        }
    }

    void FinishGame()
    {
        dialoguePanel.SetActive(false);
        isTalking = false;

        Debug.Log("Joc Terminat! Se încarcă meniul...");
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isPlayerClose = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerClose = false;
            dialoguePanel.SetActive(false);
            isTalking = false;
        }
    }
}