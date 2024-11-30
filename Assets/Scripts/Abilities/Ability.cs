using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AbilityStatus
{
    EMPTY,
    ACTIVE,
    INACTIVE
}

public enum AbilityActivationStatus
{
    READY,
    CASTING,
    COOLDOWN
}

public class Ability : MonoBehaviour
{

    private AbilityStatus status = AbilityStatus.EMPTY;
    private AbilityActivationStatus activationStatus = AbilityActivationStatus.READY;

    [TextArea(10,10)]
    [SerializeField] public string title;
    [TextArea(10,10)]
    [SerializeField] public string description;
    [SerializeField] public Sprite icon;
    private Effect effect;
    public string templateId;
    private float range;
    private Transform castPoint;

    //cooldown
    private float cooldownTime;
    private float cooldownTimeCounter;

    //cast time
    private float castTime;
    private float castTimeCounter;

    private GameObject visualEffectPrefab;
    
    

    [SerializeField] private GameObject owner;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (activationStatus == AbilityActivationStatus.READY)
        {
            return;

        } else if (activationStatus == AbilityActivationStatus.COOLDOWN)
        {
            cooldownTimeCounter += Time.deltaTime;
            if (cooldownTimeCounter > cooldownTime)
            {
                cooldownTimeCounter = 0;
                activationStatus = AbilityActivationStatus.READY;
                Debug.Log(gameObject.ToString() + " READY");
            }
        } else if (activationStatus == AbilityActivationStatus.CASTING)
        {
            castTimeCounter += Time.deltaTime;
            if (castTimeCounter > castTime)
            {
                castTimeCounter = 0;
                cooldownTimeCounter = 0;
                activationStatus = AbilityActivationStatus.COOLDOWN;
                Debug.Log(gameObject.ToString() + " COOLDOWN");
                ApplyEffect();
            }
        }

    }

    public void BuildFromTemplate(AbilityTemplate template, GameObject abilityOwner, Transform abilityCastPoint)
    {
        title = template.GetTitle();
        description = template.GetDescription();
        icon = template.GetSprite();
        status = AbilityStatus.INACTIVE;
        effect = template.GetEffect();
        range = template.GetRange();
        cooldownTime = template.GetCooldownTime();
        castTime = template.GetCastTime();
        templateId = template.GetId();
        owner = abilityOwner;
        castPoint = abilityCastPoint;
        visualEffectPrefab = template.GetVisualEffect();

    }
    private bool ApplyEffect()
    {
        effect.Apply(owner, castPoint.position);
        if (visualEffectPrefab)
        {
            GameObject visEffect = Instantiate(visualEffectPrefab, castPoint.position, Quaternion.identity);
            visEffect.transform.SetParent(owner.transform);
        }
        return true;
    }

    public bool Cast()
    {
        if (CanBeCasted())
        {
            castTimeCounter = 0f;
            activationStatus = AbilityActivationStatus.CASTING;
            Debug.Log(gameObject.ToString() + " CASTING");
            return true;
        }
        return false;
    }

    public AbilityStatus GetStatus()
    {
        return status;
    }

    public AbilityActivationStatus GetActivationStatus()
    {
        return activationStatus;
    }

    public void SetStatus(AbilityStatus newStatus)
    {
        Debug.Log("Ability:SetStatus: " + templateId + " " + status + "->"+ newStatus);
        status = newStatus;
    }

    public GameObject GetOwner()
    {
        return owner;
    }

    public float GetRange()
    {
        return range;
    }

    public float GetCooldownTime()
    {
        return cooldownTime;
    }

    public bool CanBeCasted()
    {
        return activationStatus == AbilityActivationStatus.READY;
    }
}
