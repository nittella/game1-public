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
    
    [SerializeField]
    public Transform effectLaunchPoint;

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
            abilityImplementation.ability.BuildFromTemplate(abilityImplementation.abilityTemplate, owner, abilityImplementations[i].effectLaunchPoint);
            abilityImplementation.ability.SetStatus(AbilityStatus.ACTIVE);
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
            
            bool isApplied = abilityImplementations[index].ability.Cast();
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

    public bool CanApplyAbilityAtDistance(int index, float distanceToTarget)
    {
        if (index < abilityImplementations.Length) 
        {
            Ability ability = abilityImplementations[index].ability;
            return distanceToTarget < ability.GetRange();
        }
        Debug.Log("AbilitySystem:CanApplyAbility:No ability with index " + index.ToString());
        return false;
    }

    public AbilityActivationStatus GetAbilityActivationStatus(int index)
    {
        if (index < abilityImplementations.Length) 
        {
            Ability ability = abilityImplementations[index].ability;
            return ability.GetActivationStatus();
        }
        return AbilityActivationStatus.COOLDOWN;
    }
}
