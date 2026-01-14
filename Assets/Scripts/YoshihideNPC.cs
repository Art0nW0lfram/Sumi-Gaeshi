using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class YoshihideNPC : MonoBehaviour
{
    [Header("Setări UI Dialog")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;

    [Header("Setări Dialog")]
    [TextArea(3, 10)]
    public string[] sentences;

    [Header("Sistem Shop (Referințe)")]
    public int lanternPrice = 200;

    public GameObject lanternUIObject;  

    public GameObject playerLantern;    

    private bool isPlayerClose = false;
    private int index = 0;
    private bool isTalking = false;
    private bool hasLantern = false;

    void Start()
    {
        if (PlayerPrefs.GetInt("HasLantern", 0) == 1)
        {
            hasLantern = true;
            ActivateLanternEffects(); 
        }
    }

    void Update()
    {
        if (isPlayerClose && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isTalking) StartDialogue();
            else NextSentence();
        }
    }

    void StartDialogue()
    {
        isTalking = true;
        dialoguePanel.SetActive(true);
        index = 0;

        if (hasLantern)
        {
            dialogueText.text = "The Lantern guides your path. Go forth into the Abyss.";
            return;
        }

        dialogueText.text = sentences[index];
    }

    void NextSentence()
    {
        if (hasLantern && dialogueText.text.StartsWith("The Lantern"))
        {
            EndDialogue();
            return;
        }

        if (index == sentences.Length - 1 && !hasLantern)
        {
            TryBuyLantern();
            return;
        }

        if (hasLantern && dialogueText.text.StartsWith("You have purchased"))
        {
            EndDialogue();
            return;
        }

        index++;
        if (index < sentences.Length) dialogueText.text = sentences[index];
        else EndDialogue();
    }

    void TryBuyLantern()
    {
        if (GameManager.instance != null && GameManager.instance.TrySpendCurrency(lanternPrice))
        {
            hasLantern = true;

            ActivateLanternEffects();

            PlayerPrefs.SetInt("HasLantern", 1);
            PlayerPrefs.Save();
            GameManager.instance.hasLantern = true;

            dialogueText.text = "You have purchased the Lantern. May it light your way.";
        }
        else
        {
            dialogueText.text = sentences[sentences.Length - 1];
        }

        index = sentences.Length;
    }

    void ActivateLanternEffects()
    {
        if (playerLantern != null) playerLantern.SetActive(true);
        if (lanternUIObject != null) lanternUIObject.SetActive(true);
    }

    void EndDialogue()
    {
        isTalking = false;
        dialoguePanel.SetActive(false);
        index = 0;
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
            EndDialogue();
        }
    }
}