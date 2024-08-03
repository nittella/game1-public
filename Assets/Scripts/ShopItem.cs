using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public enum ShopItemStatus
{
    INACTIVE,
    FOR_SALE,
    SOLD
}

public enum ShopItemGrantsType
{
    ABILITY,
    ITEM
}

public class ShopItem : MonoBehaviour
{    
    [TextArea(10,10)]
    [SerializeField] private string title;
    [TextArea(10,10)]
    [SerializeField] private string description;
    [SerializeField] private Sprite icon;

    public int quantity;
    public int price;
    [SerializeField] public ShopItemStatus status;

    [Header("Grants")]
    public ShopItemGrantsType grantedType;
    public string grantedItemOrAbilityId;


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
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool IsForSale()
    {
        return status == ShopItemStatus.FOR_SALE;
    }
}
