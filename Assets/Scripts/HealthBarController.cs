using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBarController : MonoBehaviour
{
    [SerializeField] private HealthCompomemt healthCompomemt;
    [SerializeField] private GameObject healthBarUI;
    

    // Start is called before the first frame update
    void Start()
    {
        UpdateHealthBar();
        healthCompomemt.onHealthChanged.AddListener (delegate {
            UpdateHealthBar();
        });
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHealthBar()
    {
        float currentHealthShare = healthCompomemt.currentHealth  / (healthCompomemt.maxHealth * 1.0f);
        currentHealthShare = Math.Clamp(currentHealthShare, 0.0f, 1.0f);
        Vector3 newScale = new Vector3(currentHealthShare, healthBarUI.transform.localScale.y, healthBarUI.transform.localScale.z);
        healthBarUI.transform.localScale = newScale;
    }
}
