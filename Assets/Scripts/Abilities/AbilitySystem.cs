using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public enum AbilityEffectCastPointType
{
    TOP,
    MIDDLE,
    BOTTOM
}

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

    [Header("Effect Cast Points")]
    public Transform effectCastPointTop;
    public Transform effectCastPointMiddle;
    public Transform effectCastPointBottom;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < abilityImplementations.Length; i++)
        {
            AbilityImplementation abilityImplementation = abilityImplementations[i];
            abilityImplementation.ability = gameObject.AddComponent<Ability>();
            abilityImplementation.ability.BuildFromTemplate(abilityImplementation.abilityTemplate, owner, GetAbilityCatPoint(i));
            abilityImplementation.ability.SetStatus(AbilityStatus.ACTIVE);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddAbility(AbilityTemplate abilityTemplate)
    {
        for (int i = 0; i < abilityImplementations.Length; i++)
        {
            AbilityImplementation implementation = abilityImplementations[i];
            if (implementation.ability is not null)
            {
                implementation.abilityTemplate = abilityTemplate;
                implementation.animTriggerName = "";
                implementation.SFXId = 1;
                ImplementAbility(i);
            }
        }
    }

    private void ImplementAbility(int implementationIndex)
    {
            abilityImplementations[implementationIndex].ability = gameObject.AddComponent<Ability>();
            abilityImplementations[implementationIndex].ability.BuildFromTemplate(abilityImplementations[implementationIndex].abilityTemplate, owner, GetAbilityCatPoint(implementationIndex));
            abilityImplementations[implementationIndex].ability.SetStatus(AbilityStatus.ACTIVE);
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

    public void ApplyAbility(string abilityId)
    {
        for (int i = 0; i<= abilityImplementations.Length; i++)
        {
            if (abilityImplementations[i].abilityTemplate.GetId() == abilityId)
            {
                ApplyAbility(i);
                return;
            }
        }
        return;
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

    private Transform GetAbilityCatPoint(int index)
    {
        if (index < abilityImplementations.Length) 
        {
            AbilityTemplate abilityTemplate = abilityImplementations[index].abilityTemplate;
            switch (abilityTemplate.GetAbilityEffectCastPointType())
            {
                case AbilityEffectCastPointType.TOP:
                    return effectCastPointTop;
                case AbilityEffectCastPointType.MIDDLE:
                    return effectCastPointMiddle;
                case AbilityEffectCastPointType.BOTTOM:
                    return effectCastPointBottom;
            }
        }
        return gameObject.transform;
    }

    public Ability FindAbilityByTemplateId(string abilityTemplateId)
    {
        if ((abilityTemplateId == "") | (abilityTemplateId is null))
        {
            return null;
        }
        foreach (AbilityImplementation imlementation in abilityImplementations)
        {
            if (imlementation.abilityTemplate is not null)
            {
                if (imlementation.abilityTemplate.GetId() == abilityTemplateId)
                {
                    return imlementation.ability;
                }
            }

        }
        return null;
    }

    public List<string> GetAbilitiesIds()
    {
        List<string> abilitiesIds = new List<string>();

        foreach (AbilityImplementation imlementation in abilityImplementations)
        {
            if (imlementation.abilityTemplate is not null)
            {
                abilitiesIds.Add(imlementation.abilityTemplate.GetId());
            }
        }
        return abilitiesIds;
    }
}
