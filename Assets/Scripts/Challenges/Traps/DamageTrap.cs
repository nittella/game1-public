using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public struct HealthCompomemtsCooldown {
    public HealthCompomemt healthCompomemt;
    public float secondsSinceDamage;
}

public class DamageTrap : Trap
{
    public int damage = 1; 
    public float cooldown = 1;
    public HealthCompomemtsCooldown[] data;


    // Start is called before the first frame update
    void Start()
    {
         data = new HealthCompomemtsCooldown[10];
        //  for (int i = 0; i <= data.Length; i++)
        // {
        //     data[i].healthCompomemt = null;
        //     data[i].secondsSinceDamage = cooldown;
        // }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i].healthCompomemt is not null)
            {
                data[i].secondsSinceDamage += Time.deltaTime;
                if (data[i].secondsSinceDamage > cooldown)
                {
                    data[i].healthCompomemt.TakeDamage(damage);
                    data[i].secondsSinceDamage = 0;
                }

            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HealthCompomemt otherHealthComponent;
        bool hasHealth = other.gameObject.TryGetComponent<HealthCompomemt>(out otherHealthComponent);
        if (hasHealth)
        {
            Debug.Log("DamageTrap:OnTriggerEnter:Has Health");
            AddToTrapTargets(otherHealthComponent);
        }
        else
        {
            Debug.Log("DamageTrap:OnTriggerEnter:No Health");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        HealthCompomemt otherHealthComponent;
        bool hasHealth = other.gameObject.TryGetComponent<HealthCompomemt>(out otherHealthComponent);
        if (hasHealth)
        {
            Debug.Log("DamageTrap:OnTriggerExit:Has Health");
            RemoveFromTrapTargets(otherHealthComponent);
        }
        else
        {
            Debug.Log("DamageTrap:OnTriggerExit:No Health");
        }
    }


    private void AddToTrapTargets(HealthCompomemt targetHealthComponent)
    {
        int firstEmpty = -1;
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i].healthCompomemt == targetHealthComponent)
            {
                return;
            }
            if (data[i].healthCompomemt is null)
            {
                firstEmpty = i;
            }
        }
        if (firstEmpty != -1)
        {
            data[firstEmpty].healthCompomemt = targetHealthComponent;
            data[firstEmpty].secondsSinceDamage = cooldown;
            Debug.Log("DamageTrap:AddToTrapTargets:Added");
        }
    }

    private void RemoveFromTrapTargets(HealthCompomemt targetHealthComponent)
    {
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i].healthCompomemt == targetHealthComponent)
            {
                data[i].healthCompomemt = null;
                Debug.Log("DamageTrap:RemoveFromTrapTargets:Removed");
            }
        }
    }


}
