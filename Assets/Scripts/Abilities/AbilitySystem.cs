using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class AbilityImplementation 
{  
    [SerializeField]
    public AbilityTemplate abilityTemplate;

    public Ability ability;

    [SerializeField]
    public String animTriggerName;

    [SerializeField]
    public int SFXId;

}


public class AbilitySystem : MonoBehaviour
{   
    public GameObject owner;
    public Animator anim;

    [SerializeField]
    public AbilityImplementation[] abilityImplementations;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < abilityImplementations.Length; i++)
        {
            AbilityImplementation abilityImplementation = abilityImplementations[i];
            abilityImplementation.ability = gameObject.AddComponent<Ability>();
            abilityImplementation.ability.BuildFromTemplate(abilityImplementation.abilityTemplate, owner);
            abilityImplementation.ability.status = AbilityStatus.ACTIVE;

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ApplyAbility(int index)
    {
        if (index < abilityImplementations.Length)
        {
            
            bool isApplied = abilityImplementations[index].ability.ApplyEffect();
            if (isApplied)
            {
                anim.SetTrigger(abilityImplementations[index].animTriggerName);
                // AudioManager.instance.PlaySFX(abilityImplementations[index].SFXId);
            }

        }
    }

    public bool IsCloseEnoghToCastAbility(int index, float distanceToTarget)
    {
        if (index < abilityImplementations.Length) 
        {
            Ability ability = abilityImplementations[index].ability;
            return distanceToTarget < ability.GetRange();
        }
        return false;
    }

    public bool CanApplyAbility(int index, float distanceToTarget)
    {
        if (index < abilityImplementations.Length) 
        {
            Ability ability = abilityImplementations[index].ability;
            return (distanceToTarget < ability.GetRange()) & ability.CanBeCasted();
        }
        Debug.Log("AbilitySystem:CanApplyAbility:No ability with index " + index.ToString());
        return false;
    }
}
