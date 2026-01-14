using UnityEngine;
using UnityEngine.UI;

public class FanUI : MonoBehaviour
{
    public static FanUI instance;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        if (PlayerPrefs.GetInt("HasDoubleJump", 0) == 1)
        {
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void ShowFan()
    {
        gameObject.SetActive(true);
        PlayerPrefs.SetInt("HasDoubleJump", 1);
        PlayerPrefs.Save();
    }
}