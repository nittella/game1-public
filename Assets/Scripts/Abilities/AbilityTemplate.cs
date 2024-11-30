using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityTemplate : MonoBehaviour
{

    [SerializeField] private string id;

    [TextArea(10,10)]
    [SerializeField] private string title;
    [TextArea(10,10)]
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;
    [SerializeField] private Effect effect;
    [SerializeField] private float range = 10.0f;
    // [SerializeField] private float castTime;
    [SerializeField] private float cooldownTime = 1.0f;
    [SerializeField] private float castTime = 0f;

    [SerializeField] private GameObject visualEffectPrefab;
    [SerializeField] private AbilityEffectCastPointType effectCastPointType;
    [SerializeField] private int SFXId;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string GetId()
    {
        return id;
    }
    
    public Sprite GetSprite()
    {
        return icon;
    }

    public string GetTitle()
    {
        return title;
    }
    public string GetDescription()
    {
        return description;
    }
    public Effect GetEffect()
    {
        return effect;
    }

    public float GetRange()
    {
        return range;
    }
    public float GetCooldownTime()
    {
        return cooldownTime;
    }
    public float GetCastTime()
    {
        return castTime;
    }

    public GameObject GetVisualEffect()
    {
        return visualEffectPrefab;
    }

    public AbilityEffectCastPointType GetAbilityEffectCastPointType()
    {
        return effectCastPointType;
    }

    public int GetSFXId()
    {
        return SFXId;
    }
}
