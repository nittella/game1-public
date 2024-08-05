using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemTemplate : MonoBehaviour
{

    [SerializeField] private string id;
    
    [TextArea(10,10)]
    [SerializeField] private string title;
    [TextArea(10,10)]
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;
    [SerializeField] private Effect effect;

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
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
