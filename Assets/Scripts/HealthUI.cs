using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class HealthUI : MonoBehaviour
{
    [Header("Legaturi")]
    public PlayerHealth playerHealth; 
    public GameObject iconPrefab;    
    public Transform container;      

    [Header("Sprite-uri")]
    public Sprite fullIcon;  
    public Sprite emptyIcon;

    private List<Image> icons = new List<Image>();

    void Start()
    {
        InitBar();
    }

    public void InitBar()
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
        icons.Clear();

        for (int i = 0; i < playerHealth.maxHealth; i++)
        {
            GameObject newIcon = Instantiate(iconPrefab, container);
            icons.Add(newIcon.GetComponent<Image>());
        }

        UpdateBar();
    }

    public void UpdateBar()
    {
        for (int i = 0; i < icons.Count; i++)
        {
            if (i < playerHealth.currentHealth)
            {
                icons[i].sprite = fullIcon; 
            }
            else
            {
                icons[i].sprite = emptyIcon; 
            }
        }
    }
}