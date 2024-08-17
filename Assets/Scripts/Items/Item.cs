using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemStatus
{
    EMPTY,
    INACTIVE,
    ACTIVE
}


public class Item : MonoBehaviour
{
    private ItemStatus status = ItemStatus.EMPTY;

    [TextArea(10,10)]
    [SerializeField] public string title;
    [TextArea(10,10)]
    [SerializeField] public string description;
    [SerializeField] public Sprite icon;
    private Effect effect;
    
    public int quantity = 0;

    public string templateId;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public ItemStatus GetStatus()
    {
        return status;
    }

    public void SetStatus(ItemStatus newStatus)
    {
        Debug.Log("Item:SetStatus: " + templateId + " " + status + "->"+ newStatus);
        status = newStatus;
    }

    public void BuildFromTemplate(ItemTemplate template)
    {
        templateId = template.GetId();
        title = template.GetTitle();
        description = template.GetDescription();
        icon = template.GetSprite();
        status = ItemStatus.INACTIVE;
        quantity = 1;
        effect = template.GetEffect();
    }

    public void ApplyEffect(GameObject source)
    {
        if (effect)
        {

            effect.Apply(source);
        }
        else {
            Debug.Log(title + ": No effect");
        }
    }
}
