using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Referințe")]
    public TextMeshProUGUI coinText;

    [Header("Resurse & Statistici")]
    public int currentCurrency = 0;
    public int enemiesKilled = 0;
    public bool isGameRunning = true;
    public bool hasLantern = false;

    public bool isBossDefeated = false;

    [Header("Sistem Respawn")]
    public List<Enemy> allEnemies = new List<Enemy>();

    void Awake()
    {
        if (instance == null) { instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }

    void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (this != instance) return;

        currentCurrency = PlayerPrefs.GetInt("Currency", 0);

        allEnemies.Clear();
        Enemy[] enemiesFound = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy e in enemiesFound) allEnemies.Add(e);

        GameObject textObj = GameObject.Find("Coin_Text");
        if (textObj != null)
        {
            coinText = textObj.GetComponent<TextMeshProUGUI>();
            UpdateCoinUI();
        }

        if (PlayerPrefs.GetInt("HasLantern", 0) == 1) hasLantern = true;
        if (hasLantern) RestoreLantern();
    }

    void RestoreLantern()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Transform lanternTr = player.transform.Find("PlayerLantern");
            if (lanternTr != null) lanternTr.gameObject.SetActive(true);
        }
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            Transform iconTr = canvas.transform.Find("LanternIcon"); 
            if (iconTr != null) iconTr.gameObject.SetActive(true);
        }
    }

    public bool TrySpendCurrency(int amount)
    {
        if (currentCurrency >= amount)
        {
            currentCurrency -= amount;

            PlayerPrefs.SetInt("Currency", currentCurrency);
            PlayerPrefs.Save();

            UpdateCoinUI();
            return true;
        }
        return false;
    }

    public void BossDefeated()
    {
        Debug.Log("🎉 BOSS ÎNVINS! JOCUL CONTINUĂ! 🎉");
        isBossDefeated = true;

        PlayerPrefs.SetInt("BossDefeated", 1);
        PlayerPrefs.Save();
    }

    public void AddCurrency(int amount)
    {
        currentCurrency += amount;

        PlayerPrefs.SetInt("Currency", currentCurrency);
        PlayerPrefs.Save();

        UpdateCoinUI();
    }

    public void AddKill() { enemiesKilled++; }

    public void RespawnAllEnemies()
    {
        foreach (Enemy e in allEnemies) e.ResetEnemy();
    }

    void UpdateCoinUI()
    {
        if (coinText != null) coinText.text = currentCurrency.ToString();
    }

    public void ResetStats()
    {
        currentCurrency = 0;
        hasLantern = false;
        isBossDefeated = false;

        PlayerPrefs.SetInt("Currency", 0);
        PlayerPrefs.Save();

        UpdateCoinUI();
    }
}