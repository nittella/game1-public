using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectiblePickup : MonoBehaviour
{
    public int amount = 1;
    // public GameObject pickupEffect;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (CollectiblesManager.instance != null && other.CompareTag("Player"))
        {
            CollectiblesManager.instance.AddCollectible(amount);
            // Instantiate(pickupEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);

            AudioManager.instance.PlaySFXPitched(0);

        }
    }
}
