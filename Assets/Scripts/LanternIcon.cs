using UnityEngine;

public class LanternIcon : MonoBehaviour
{
    void Start()
    {

        if (PlayerPrefs.GetInt("HasLantern", 0) == 0)
        {
            gameObject.SetActive(false);
        }
    }
}