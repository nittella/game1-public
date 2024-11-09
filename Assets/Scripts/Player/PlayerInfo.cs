using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public enum ItemsAndAbilitiesPanelMode
{
    NORMAL,
    SETUP
}

public class PlayerInfo : MonoBehaviour
{
    [SerializeField] private GameObject player;
    public Item[] items;

    public Ability[] abilities;

    public int maxActiveItems;
    public int maxActiveAbilities;

    private static PlayerInfo instance;

    [Header("UI")]
    public GameObject itemsPanel;
    public ShopItemButton[] itemsButtons;
    public GameObject abilitiesPanel;
    public ShopItemButton[] abilitiesButtons;

    private ItemsAndAbilitiesPanelMode itemsAndAbilitiesPanelMode;
    private string[] activeItems = new string[10];
    private string[] activeAbilities = new string[10];
    private int activeItemToSetup = 0;
    private int activeAbilityToSetup = 0;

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

    public GameObject GetPlayer()
    {
        return player;
    }


    // Start is called before the first frame update
    void Start()
    {
        itemsAndAbilitiesPanelMode = ItemsAndAbilitiesPanelMode.NORMAL;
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
            if (ability is not null & ability.GetStatus() == AbilityStatus.EMPTY)
            {
                AbilityTemplate template = GameManager.GetInstance().FindAbilityTemplate(abilityTemplateId);
                ability.BuildFromTemplate(template, player, player.gameObject.transform);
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
            if (item is not null & item.GetStatus() == ItemStatus.EMPTY)
            {
                ItemTemplate template = GameManager.GetInstance().FindItemTemplate(itemTemplateId);
                item.BuildFromTemplate(template, player);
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
        foreach (ShopItemButton itemButton in abilitiesButtons)
        {
            itemButton.gameObject.SetActive(false);
            if (i < maxActiveAbilities)
            {
                Ability ability = FindAbilityById(activeAbilities[i]);
                itemButton.gameObject.SetActive(true);
                itemButton.SetContentStatus(false);
                itemButton.SetAppearence(ShopItemButtonAppearance.NORMAL);
                if ((itemsAndAbilitiesPanelMode == ItemsAndAbilitiesPanelMode.SETUP) & (i == activeAbilityToSetup))
                {
                    itemButton.SetAppearence(ShopItemButtonAppearance.HIGHLIGHTED);
                }
                if (ability is not null)
                {
                    itemButton.gameObject.SetActive(true);
                    itemButton.SetContentStatus(true, ability.icon);
                    itemButton.quantityPanel.gameObject.SetActive(false);
                    
                    itemButton.pricePanel.SetActive(false);

                    itemButton.description = ability.description;
                    itemButton.title = ability.title;
                    itemButton.isEmpty = false;
                    string abilityTemplateId = ability.templateId;
                    itemButton.onClick.RemoveAllListeners();
                    itemButton.onClick.AddListener(delegate {ApplyAbilityEffect(abilityTemplateId); });
                }
            }
            i+=1;
        }
    }

    private Item FindItemById(string itemId)
    {
        if ((itemId == "") | (itemId is null))
        {
            return null;
        }
        foreach (Item item in items)
        {
            if (item.templateId == itemId)
            {
                return item;
            }
        }
        return null;
    } 

    private Ability FindAbilityById(string abilityId)
    {
        if ((abilityId == "") | (abilityId is null))
        {
            return null;
        }
        foreach (Ability ability in abilities)
        {
            if (ability.templateId == abilityId)
            {
                return ability;
            }
        }
        return null;
    } 

    public void UpdateItemsPanel()
    {
        int i = 0;
        foreach (ShopItemButton itemButton in itemsButtons)
        {
            itemButton.gameObject.SetActive(false);
            if (i < maxActiveItems)
            {
                Item item = FindItemById(activeItems[i]);
                itemButton.gameObject.SetActive(true);
                itemButton.SetContentStatus(false);
                itemButton.SetAppearence(ShopItemButtonAppearance.NORMAL);
                if ((itemsAndAbilitiesPanelMode == ItemsAndAbilitiesPanelMode.SETUP) & (i == activeItemToSetup))
                {
                    itemButton.SetAppearence(ShopItemButtonAppearance.HIGHLIGHTED);
                }
                if (item is not null)
                {
                    itemButton.gameObject.SetActive(true);
                    itemButton.SetContentStatus(true, item.icon);
                    itemButton.quantityPanel.gameObject.SetActive(false);
                    if (item.quantity > 1)
                    {
                        itemButton.quantityPanel.gameObject.SetActive(true);
                        itemButton.quantityText.text = item.quantity.ToString();
                    }

                    itemButton.pricePanel.SetActive(false);

                    itemButton.description = item.description;
                    itemButton.title = item.title;
                    itemButton.isEmpty = false;
                    string itemTemplateId = item.templateId;
                    itemButton.onClick.RemoveAllListeners();
                    itemButton.onClick.AddListener(delegate {ApplyItemEffect(itemTemplateId); });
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
                    item.SetStatus(ItemStatus.EMPTY);
                    item.templateId = "";
                }

                UpdateItemsPanel();
                return;
            }
        }
    }

    public void ApplyItemEffect(string itemId)
    {
        Item item = FindItemById(itemId);
        if (item is not null)
        {
            Debug.Log("ApplyItemEffect: Item Index " + itemId);
            item.ApplyEffect();
            RemoveItemById(itemId, 1);
        }
    }

    public void ApplyAbilityEffect(string abilityId)
    {
        Ability ability = FindAbilityById(abilityId);
        if (ability is not null)
        {
            Debug.Log("ApplyAbilityEffect: Ability Index " + abilityId);
            ability.Cast();
        }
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

    public void ActivateOrDeactivateItem(string itemId)
    {
        Debug.Log("PlayerInfo:ActivateOrDeactivateItem("+ itemId.ToString() + ")");
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i].templateId == itemId)
            {
                Debug.Log("PlayerInfo:ActivateOrDeactivateItem:Template ID Found");
                Debug.Log("PlayerInfo:ActivateOrDeactivateItem:ItemStatus " + items[i].GetStatus().ToString());
                if (items[i].GetStatus() == ItemStatus.INACTIVE)
                {
                    Debug.Log("PlayerInfo:ActivateOrDeactivateItem:ItemStatus INACTIVE branch");
                    ActivateItem(i);
                } else if (items[i].GetStatus() == ItemStatus.ACTIVE)
                {
                    Debug.Log("PlayerInfo:ActivateOrDeactivateItem:ItemStatus ACTIVE branch");
                    DeactivateItem(i);
                }
                UpdateItemsPanel();
                return;
            }
        }
        return;
    }

    public void ActivateOrDeactivateAbility(string abilityId)
    {
        Debug.Log("PlayerInfo:ActivateOrDeactivateAbility("+ abilityId.ToString() + ")");
        for (int i = 0; i < abilities.Length; i++)
        {
            if (abilities[i].templateId == abilityId)
            {
                Debug.Log("PlayerInfo:ActivateOrDeactivateAbility:Template ID Found");
                Debug.Log("PlayerInfo:ActivateOrDeactivateAbility:AbilityStatus " + abilities[i].GetStatus().ToString());
                if (abilities[i].GetStatus() == AbilityStatus.INACTIVE)
                {
                    Debug.Log("PlayerInfo:ActivateOrDeactivateAbility:AbilityStatus INACTIVE branch");
                    ActivateAbility(i);
                } else if (abilities[i].GetStatus() == AbilityStatus.ACTIVE)
                {
                    Debug.Log("PlayerInfo:ActivateOrDeactivateAbility:AbilityStatus ACTIVE branch");
                    DeactivateAbility(i);
                }
                UpdateAbilitiesPanel();
                return;
            }
        }
        return;
    }

    public void EnterItemsAndAbilitiesSetupMode()
    {
        itemsAndAbilitiesPanelMode = ItemsAndAbilitiesPanelMode.SETUP;
        UpdateAbilitiesPanel();
    }

    public void ExitItemsAndAbilitiesSetupMode()
    {
        itemsAndAbilitiesPanelMode = ItemsAndAbilitiesPanelMode.NORMAL;
        UpdateAbilitiesPanel();
        UpdateItemsPanel();
    }

    private void ActivateItem(int itemNum)
    {
        items[itemNum].SetStatus(ItemStatus.ACTIVE);            
        activeItems[activeItemToSetup] = items[itemNum].templateId;
        SetNextActiveItemToSetup();

    }

    private void ActivateAbility(int abilityNum)
    {
        abilities[abilityNum].SetStatus(AbilityStatus.ACTIVE);            
        activeAbilities[activeAbilityToSetup] = abilities[abilityNum].templateId;
        SetNextActiveAbilityToSetup();

    }

    private void DeactivateItem(int itemNum)
    {
        items[itemNum].SetStatus(ItemStatus.INACTIVE);
        for (int i = 0; i < activeItems.Length; i++)
        {
            if (activeItems[i] == items[itemNum].templateId)
            {
                activeItems[i] = "";
                return;
            }
        }
    }

    private void DeactivateAbility(int abilityNum)
    {
        abilities[abilityNum].SetStatus(AbilityStatus.INACTIVE);
        for (int i = 0; i < activeAbilities.Length; i++)
        {
            if (activeAbilities[i] == abilities[abilityNum].templateId)
            {
                activeAbilities[i] = "";
                return;
            }
        }
    }

    private void SetNextActiveItemToSetup()
    {
        if (activeItemToSetup + 1 < maxActiveItems)
        {
            activeItemToSetup += 1;
        }
        else {
            activeItemToSetup = 0;
        }
    }

    private void SetNextActiveAbilityToSetup()
    {
        if (activeAbilityToSetup + 1 < maxActiveAbilities)
        {
            activeAbilityToSetup += 1;
        }
        else {
            activeAbilityToSetup = 0;
        }
    }

    public void ChangeItemsAndAbilitiesPanelMode(ItemsAndAbilitiesPanelMode newMode)
    {
        itemsAndAbilitiesPanelMode = newMode;
        UpdateItemsPanel();
        UpdateAbilitiesPanel();
    }
}
