using UnityEngine;

public class LightManager : MonoBehaviour
{
    [Header("Doar Lanterna de pe Erou")]
    public GameObject lanternLightObject; 

    void Start()
    {
        if (PlayerPrefs.GetInt("HasLantern", 0) == 1)
        {
            if (lanternLightObject != null)
            {
                lanternLightObject.SetActive(true);
            }
        }
        else
        {
            if (lanternLightObject != null)
            {
                lanternLightObject.SetActive(false);
            }
        }
    }
}