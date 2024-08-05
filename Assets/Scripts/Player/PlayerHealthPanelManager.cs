using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthPanelManager : MonoBehaviour
{

    private static PlayerHealthPanelManager instance;

    public HealthCompomemt playerHealthComponent;

    [Header("UI")]
    public GameObject healthPanel;
    public Image[] hitpointImages;
    public Sprite fullHitpointSprite;
    public Sprite emptyHitpointSprite;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one PlayerHealthComponent in the scene");
        }
        instance = this;
    }

    public static PlayerHealthPanelManager GetInstance()
    {
        return instance;
    }

    // Start is called before the first frame update
    void Start()
    {
        DisplayHealthPanel();
        playerHealthComponent.onHealthChanged.AddListener (delegate {
					UpdateHealthPanel();
				});
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayHealthPanel()
    {
        UpdateHealthPanel();
        healthPanel.gameObject.SetActive(true);
    }
    public void UpdateHealthPanel()
    {
    
        for (int i = 0; i < hitpointImages.Length; i++)
        {
            if (i < playerHealthComponent.currentHealth)
            {
                hitpointImages[i].sprite = fullHitpointSprite;
                hitpointImages[i].gameObject.SetActive(true);
            } else if (i < playerHealthComponent.maxHealth)
            {
                hitpointImages[i].sprite = emptyHitpointSprite;
                hitpointImages[i].gameObject.SetActive(true);
            } else {
                hitpointImages[i].gameObject.SetActive(false);
            }
        }
    }

    public void HideHealthPanel()
    {
        healthPanel.gameObject.SetActive(false);
    }

    // public void AddHealth(int health)
    // {
    //     int oldHealth = playerHealthComponent.currentHealth;
    //     playerHealthComponent.AddHealth(health);
    //     UpdateHealthPanel();
    //     Debug.Log("PlayerHealthComponent: Added " + (playerHealthComponent.currentHealth - oldHealth).ToString() + " health");
    // }

}
