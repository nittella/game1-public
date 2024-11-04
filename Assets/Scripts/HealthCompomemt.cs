using System;
using System.Collections;
using System.Collections.Generic;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class HealthComponentChangedEvent : UnityEvent<HealthCompomemt, int, int>
{  

}

[System.Serializable]
public class HealthComponentDeathEvent : UnityEvent<HealthCompomemt>
{  

}

[System.Serializable]
public class HealthComponentDamagedEvent : UnityEvent
{  

}

public class HealthCompomemt : MonoBehaviour
{

    public int maxHealth;
    public int currentHealth;
    public int shield = 0;
    public float secondsImuneAfterDamage = 0.0f;

    public delegate void OnHealthChanged(int newHealth);
    public HealthComponentChangedEvent onHealthChanged;
    public HealthComponentChangedEvent onShieldChanged;

    [Header("On Damaged")]
    public int[] onDamagedSFXIndexes;
    public HealthComponentDamagedEvent onDamaged;

    [Header("On Death")]
    public VisualEffect deathEffectPrefab;
    public HealthComponentDeathEvent onDeath;

    private float secondsAfterDamage = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
        currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        secondsAfterDamage += Time.deltaTime;
    }

    public void TakeDamage(int damage)
    {
        if (secondsAfterDamage > secondsImuneAfterDamage)
        {
            int initialHealth = currentHealth;
            if (damage >= 0)
            {
                int shieldDamage = Math.Min(shield, damage);
                shield -= - shieldDamage;
                damage -= shieldDamage;
                currentHealth -= damage;
            }
            shield = Math.Max(shield, 0);
            currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
            onHealthChanged.Invoke(this, currentHealth, shield);
            if (initialHealth != currentHealth)
            {
                secondsAfterDamage = 0.0f;
                onDamaged.Invoke();
            }
            if (currentHealth == 0)
            {
                onDeath.Invoke(this);
                HandleDeath();
            }
            // play random sound for damaged
            if ((initialHealth != currentHealth) & (currentHealth > 0) & (onDamagedSFXIndexes.Length > 0))
            {
                int i = UnityEngine.Random.Range(0, onDamagedSFXIndexes.Length);
                AudioManager.instance.PlaySFXPitched(onDamagedSFXIndexes[i]);
            }
        }


    }

    public virtual void AddHealth(int health)
    {
        if (health >= 0)
        {
            currentHealth += health;
        }
        currentHealth = Math.Clamp(currentHealth, 0, maxHealth);
        onHealthChanged.Invoke(this, currentHealth, shield);
    }

    public void AddShield(int shieldToAdd)
    {
        if (shieldToAdd >= 0)
        {
            shield += shieldToAdd;
        }
        shield = Math.Max(shield, 0);
        onHealthChanged.Invoke(this, currentHealth, shield);
    }

    private void HandleDeath()
    {
        VisualEffect visualEffect = Instantiate(deathEffectPrefab, gameObject.transform.position, Quaternion.identity);
        visualEffect.Setup(gameObject);
        gameObject.SetActive(false);
    }


}
