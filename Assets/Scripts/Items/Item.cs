using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemStatus
{
    EMPTY,
    ACTIVE
}


public class Item : MonoBehaviour
{
    public ItemStatus status = ItemStatus.EMPTY;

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

    public void BuildFromTemplate(ItemTemplate template)
    {
        templateId = template.GetId();
        title = template.GetTitle();
        description = template.GetDescription();
        icon = template.GetSprite();
        status = ItemStatus.ACTIVE;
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
        // effect.Apply(gameObject);
    }
}
