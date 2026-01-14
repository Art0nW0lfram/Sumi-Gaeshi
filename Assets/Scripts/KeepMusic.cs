using UnityEngine;

public class KeepMusic : MonoBehaviour
{
    private static KeepMusic instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}