using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum AbilityStatus
{
    EMPTY,
    ACTIVE,
    INACTIVE
}

public class Ability : MonoBehaviour
{

    public AbilityStatus status = AbilityStatus.EMPTY;

    [TextArea(10,10)]
    [SerializeField] public string title;
    [TextArea(10,10)]
    [SerializeField] public string description;
    [SerializeField] public Sprite icon;
    private Effect effect;
    public string templateId;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BuildFromTemplate(AbilityTemplate template)
    {
        title = template.GetTitle();
        description = template.GetDescription();
        icon = template.GetSprite();
        status = AbilityStatus.INACTIVE;
        effect = template.GetEffect();
        templateId = template.GetId();

    }
    public void ApplyEffect()
    {
        effect.Apply(gameObject);
    }

    public AbilityStatus GetStatus()
    {
        return status;
    }

    public void SetStatus(AbilityStatus newStatus)
    {
        Debug.Log("Ability:SetStatus: " + templateId + " " + status + "->"+ newStatus);
        status = newStatus;
    }
}
