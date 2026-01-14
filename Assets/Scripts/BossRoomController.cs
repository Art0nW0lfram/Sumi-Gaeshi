using UnityEngine;

public class BossRoomController : MonoBehaviour
{
    [Header("Referințe Uși")]
    public BossDoor leftGate;
    public BossDoor rightGate;

    [Header("Referință Boss")]
    public MatangoBoss bossScript;

    private bool battleStarted = false;
    private bool battleEnded = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!battleStarted && other.CompareTag("Player"))
        {
            StartBattle();
        }
    }

    void StartBattle()
    {
        battleStarted = true;
        Debug.Log("Jucător în cameră -> Închidem ușile -> Pornim Boss-ul");

        if (leftGate != null) leftGate.Close();
        if (rightGate != null) rightGate.Close();

        if (bossScript != null)
        {
            bossScript.enabled = true;
        }
    }

    void Update()
    {
        if (battleStarted && !battleEnded)
        {
            if (bossScript == null)
            {
                EndBattle();
            }
        }
    }

    void EndBattle()
    {
        battleEnded = true;
        Debug.Log("Boss Distrus -> Deschidem Ușile");

        if (leftGate != null) leftGate.Open();
        if (rightGate != null) rightGate.Open();

        Destroy(gameObject);
    }
}