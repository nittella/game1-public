using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfo : MonoBehaviour
{
    public Item[] items;

    public Ability[] abilities;

    private static PlayerInfo instance;

    [Header("UI")]
    public GameObject itemsPanel;
    public ShopItemButton[] itemsButtons;
    public GameObject abilitiesPanel;
    public Button[] abilitiesButtons;



    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one PlayerInfo in the scene");
        }
        instance = this;
    }

    public static PlayerInfo GetInstance()
    {
        return instance;
    }


    // Start is called before the first frame update
    void Start()
    {
        DisplayAbilitiesPanel();
        DisplayItemsPanel();
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddAbilityById(string abilityTemplateId)
    {
        foreach (Ability ability in abilities)
        {
            if (ability is not null & ability.status == AbilityStatus.EMPTY)
            {
                AbilityTemplate template = GameManager.GetInstance().FindAbilityTemplate(abilityTemplateId);
                ability.BuildFromTemplate(template);
                UpdateAbilitiesPanel();
                UserLogManager.GetInstance().Show("You learned " + template.GetTitle());
                break;
            }
        }

    }

    private void AddItemById(string itemTemplateId)
    {
        foreach (Item item in items)
        {
            if (item is not null & item.templateId == itemTemplateId){
                item.quantity += 1;
                UpdateItemsPanel();
                return;
            }
        }

        foreach (Item item in items)
        {
            if (item is not null & item.status == ItemStatus.EMPTY)
            {
                ItemTemplate template = GameManager.GetInstance().FindItemTemplate(itemTemplateId);
                item.BuildFromTemplate(template);
                UpdateItemsPanel();
                return;
            }
        }
    }

    public void AddItemsById(string itemTemplateId, int quantity=1)
    {
        for(int i = 0; i < quantity; i++)
        {
            AddItemById(itemTemplateId);
        }
        if (quantity == 1)
        {
            UserLogManager.GetInstance().Show("+ " +  GameManager.GetInstance().FindItemTemplate(itemTemplateId).GetTitle());
        }
        else {
            UserLogManager.GetInstance().Show("+ " + quantity.ToString() + " " +  GameManager.GetInstance().FindItemTemplate(itemTemplateId).GetTitle());
        }
        
    }

    public void UpdateAbilitiesPanel()
    {
        int i = 0;
        foreach (Button abilityButton in abilitiesButtons)
        {
            abilityButton.gameObject.SetActive(false);
            if (i < abilities.Length)
            {
                if (abilities[i].status != AbilityStatus.EMPTY)
                {
                    abilityButton.gameObject.SetActive(true);
                    abilityButton.image.sprite = abilities[i].icon;
                }
            }
            i+=1;
        }
    }

public void UpdateItemsPanel()
    {
        int i = 0;
        foreach (ShopItemButton itemButton in itemsButtons)
        {
            itemButton.gameObject.SetActive(false);
            if (i < items.Length)
            {
                if (items[i].status != ItemStatus.EMPTY)
                {
                    itemButton.gameObject.SetActive(true);
                    itemButton.image.sprite = items[i].icon;
                    itemButton.quantityPanel.gameObject.SetActive(false);
                    if (items[i].quantity > 1)
                    {
                        itemButton.quantityPanel.gameObject.SetActive(true);
                        itemButton.quantityText.text = items[i].quantity.ToString();
                    }

                    itemButton.pricePanel.SetActive(false);

                    itemButton.description = items[i].description;
                    itemButton.title = items[i].title;
                    itemButton.isEmpty = false;
                    int item_num = i;
                    itemButton.onClick.AddListener(delegate {ApplyItemEffect(item_num); });
                    
                }
            }
            i+=1;
        }
    }

    public void RemoveItemById(string itemTemplateId, int quantity=1)
    {
        if (quantity < 0)
        {
            return;
        }
        foreach (Item item in items)
        {
            if (item is not null & item.templateId == itemTemplateId){
                item.quantity -= quantity;
                if (item.quantity <= 0)
                {
                    item.quantity = 0;
                    item.status = ItemStatus.EMPTY;
                    item.templateId = "";
                }

                UpdateItemsPanel();
                return;
            }
        }
    }

    public void ApplyItemEffect(int itemIndex)
    {
        Debug.Log("ApplyItemEffect: Item Index " + itemIndex.ToString());
        items[itemIndex].ApplyEffect(gameObject);
        RemoveItemById(items[itemIndex].templateId, 1);

    }


    public void DisplayAbilitiesPanel()
    {
        abilitiesPanel.gameObject.SetActive(true);
        UpdateAbilitiesPanel();
    }

    public void DisplayItemsPanel()
    {
        itemsPanel.gameObject.SetActive(true);
        UpdateItemsPanel();
    }

    public void HideItemsAndAbilities()
    {
        abilitiesPanel.gameObject.SetActive(false);
        itemsPanel.gameObject.SetActive(false);
    }
}
