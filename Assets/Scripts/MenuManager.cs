using System.Collections;
using System.Collections.Generic;
using Ink.Parsed;
using JetBrains.Annotations;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    private static MenuManager instance;
    public bool canBeShown = true;
    [SerializeField] private GameObject menuPanel;

    public string selectedQuestId;
    public string lastSelectedQuestId;

    public PlayerInfo playerInfo;

    [Header("Items&Abilities UI")]
    [SerializeField] private GameObject itemsAndAbilitiesPanel;
    [SerializeField] private ShopItemButton[] itemButtons;
    [SerializeField] private ShopItemButton[] abilityButtons;

    [Header("Journal UI")]
    [SerializeField] private GameObject journalPanel;
    [SerializeField] private GameObject[] inProgressTitles;
    [SerializeField] private GameObject[] doneTitles;
    [SerializeField] private TextMeshProUGUI activeQuestTitle;
    [SerializeField] private TextMeshProUGUI activeQuestDescription;

    
    
    [Header("Map UI")]
    [SerializeField] private GameObject mapPanel;


    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Menu Manager in the scene");
        }
        instance = this;
    }

    public static MenuManager GetInstance()
    {
        return instance;
    }

    // Start is called before the first frame update
    void Start()
    {
        // int i = 0;
        // foreach (ShopItemButton itemButton in itemButtons)
        // {   
        //     int item_num = i;
        //     itemButton.onClick.RemoveAllListeners();
        //     itemButton.onClick.AddListener(delegate {ActivateItem(item_num); });
        //     ++i;
        // }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void HideAllPanels()
    {
        itemsAndAbilitiesPanel.gameObject.SetActive(false);
        journalPanel.gameObject.SetActive(false);
        mapPanel.gameObject.SetActive(false);
    }

    public void DisplayJournal()
    {
        if (!canBeShown)
        {
            return;
        }
        if  (journalPanel.activeSelf & mapPanel.activeSelf & itemsAndAbilitiesPanel.activeSelf)
        {
            CloseMenu();
        } else 
        {   
            DisplayMenu();
            UpdateInProgressQuestList();
            UpdateDoneQuestList();

            UpdateSelectedQuestId();
            UpdateActiveQuestPanel();

            journalPanel.gameObject.SetActive(true);
        }
    }

    private void UpdateSelectedQuestId()
    {
        if (lastSelectedQuestId != "")
        {
            selectedQuestId = lastSelectedQuestId;
        }
        else if (GameManager.GetInstance().GetInProgressQuests().Count > 0)
        {
            selectedQuestId = GameManager.GetInstance().GetInProgressQuests()[0].GetId();
            lastSelectedQuestId = selectedQuestId;
        }
        else if (GameManager.GetInstance().GetDoneQuests().Count > 0)
        {
            selectedQuestId = GameManager.GetInstance().GetDoneQuests()[0].GetId();
            lastSelectedQuestId = selectedQuestId;
        } else 
        {
            selectedQuestId = "";
            lastSelectedQuestId = selectedQuestId;
        }
    }
    public void UpdateActiveQuestPanel()
    {
        Quest quest = GameManager.GetInstance().FindQuest(selectedQuestId);
        if (quest != default(Quest))
        {
            activeQuestTitle.text = quest.GetTitle();
            activeQuestDescription.text = quest.GetDescription();
        }
        else {
            activeQuestTitle.text = "???";
            activeQuestDescription.text = "-";
        }
    }

    private void UpdateInProgressQuestList()
    {
        int cnt = 0;
        List<Quest> inProgressQuests = GameManager.GetInstance().GetInProgressQuests();
        foreach (GameObject title in inProgressTitles)
        {
            if (cnt < inProgressQuests.Count)
            {
                title.gameObject.SetActive(true);
                title.gameObject.GetComponentInChildren<TextMeshProUGUI>().SetText(inProgressQuests[cnt].GetTitle());
            }
            else 
            {
                title.gameObject.SetActive(false);
            }
            cnt += 1;
            
        }
    }

    private void UpdateDoneQuestList()
    {
        int cnt = 0;
        List<Quest> doneQuests = GameManager.GetInstance().GetDoneQuests();
        foreach (GameObject title in doneTitles)
        {
            if (cnt < doneQuests.Count)
            {
                title.gameObject.SetActive(true);
                title.gameObject.GetComponentInChildren<TextMeshProUGUI>().SetText(doneQuests[cnt].GetTitle());
            }
            else 
            {
                title.gameObject.SetActive(false);
            }
            cnt += 1;
        }
    }

    public void SelectActiveInProgressQuest(int position)
    {
        if (GameManager.GetInstance().GetInProgressQuests().Count > position)
        {
            selectedQuestId = GameManager.GetInstance().GetInProgressQuests()[position].GetId();
            lastSelectedQuestId = selectedQuestId;
            UpdateActiveQuestPanel();
            return;
        }
        Debug.LogError("Quest not found");
    }
    
    public void SelectActiveDoneQuest(int position)
    {

        if (GameManager.GetInstance().GetDoneQuests().Count > position)
        {
            selectedQuestId = GameManager.GetInstance().GetDoneQuests()[position].GetId();
            lastSelectedQuestId = selectedQuestId;
            UpdateActiveQuestPanel();
            return;
        }
        Debug.LogError("Quest not found");
    }

    public void DisplayMap()
    {
        if (!canBeShown)
        {
            return;
        }
        if (journalPanel.activeSelf & mapPanel.activeSelf & itemsAndAbilitiesPanel.activeSelf)
        {
            CloseMenu();
        } else 
        {
            DisplayMenu();
            mapPanel.gameObject.SetActive(true);
        }
    }

public void DisplayItemsAndAbilities()
    {
        if (!canBeShown)
        {
            return;
        }
        if  (journalPanel.activeSelf & mapPanel.activeSelf & itemsAndAbilitiesPanel.activeSelf)
        {
            CloseMenu();
        } else 
        {
            DisplayMenu();
            UpdateItems();
            UpdateAbilities();
            itemsAndAbilitiesPanel.gameObject.SetActive(true);
            PlayerInfo.GetInstance().EnterItemsAndAbilitiesSetupMode();
        }
    }

    public void UpdateItems()
    {
        int i = 0;
        Debug.Log("MenuManager:UpdateItems:Start");
        foreach (ShopItemButton itemButton in itemButtons)
        {
            itemButton.SetContentStatus(false);
            itemButton.quantityPanel.gameObject.SetActive(false);
            itemButton.pricePanel.SetActive(false);
            itemButton.SetAppearence(ShopItemButtonAppearance.NORMAL);
            if (i < playerInfo.items.Length)
            {
                if (playerInfo.items[i].GetStatus() != ItemStatus.EMPTY)
                {
                    // itemButton.gameObject.SetActive(true);
                    itemButton.contentId = playerInfo.items[i].templateId;
                    itemButton.SetContentStatus(true, playerInfo.items[i].icon);
                    // itemButton.image.sprite = playerInfo.items[i].icon;
                    itemButton.quantityPanel.gameObject.SetActive(false);
                    if (playerInfo.items[i].quantity > 1)
                    {
                        itemButton.quantityPanel.gameObject.SetActive(true);
                        itemButton.quantityText.text = playerInfo.items[i].quantity.ToString();
                    }

                    itemButton.pricePanel.SetActive(false);

                    itemButton.description = playerInfo.items[i].description;
                    itemButton.title = playerInfo.items[i].title;
                    itemButton.isEmpty = false;
                    if (playerInfo.items[i].GetStatus() == ItemStatus.ACTIVE)
                    {
                        itemButton.SetAppearence(ShopItemButtonAppearance.HIGHLIGHTED);
                    }
                }
            }
            i+=1;
        }
        Debug.Log("MenuManager:UpdateItems:End");
    } 

    
    public void UpdateAbilities()
    {
        int i = 0;
        Debug.Log("MenuManager:UpdateAbilities:Start");
        List<string> abilitiesIds =  playerInfo.playerAbilitySystem.GetAbilitiesIds();
        foreach (ShopItemButton itemButton in abilityButtons)
        {
            itemButton.SetContentStatus(false);
            itemButton.quantityPanel.gameObject.SetActive(false);
            itemButton.pricePanel.SetActive(false);
            itemButton.SetAppearence(ShopItemButtonAppearance.NORMAL);
            if (i < abilitiesIds.Count)
            {
                Ability currentAbility = playerInfo.playerAbilitySystem.FindAbilityByTemplateId(abilitiesIds[i]);
                if (currentAbility.GetStatus() != AbilityStatus.EMPTY)
                {
                    // itemButton.gameObject.SetActive(true);
                    itemButton.contentId = currentAbility.templateId;
                    itemButton.SetContentStatus(true, currentAbility.icon);
                    // itemButton.image.sprite = playerInfo.items[i].icon;
                    itemButton.quantityPanel.gameObject.SetActive(false);

                    itemButton.pricePanel.SetActive(false);

                    itemButton.description = currentAbility.description;
                    itemButton.title = currentAbility.title;
                    itemButton.isEmpty = false;
                    if (currentAbility.GetStatus() == AbilityStatus.ACTIVE)
                    {
                        itemButton.SetAppearence(ShopItemButtonAppearance.HIGHLIGHTED);
                    }
                }
            }
            i+=1;
        }
        Debug.Log("MenuManager:UpdateAbilities:End");
    } 

    public void ActivateItem(int itemNum)
    {
        Debug.Log("MenuManager:Activate Item itemId " + itemNum.ToString());
        if (itemButtons.Length > itemNum)
        {
            Debug.Log("MenuManager:Activate Item button content id  " + itemButtons[itemNum].contentId);
            playerInfo.ActivateOrDeactivateItem(itemButtons[itemNum].contentId);
            UpdateItems();
        }
        
    }

    public void ActivateAbility(int abilityNum)
    {
        Debug.Log("MenuManager:Activate Ability abilityId " + abilityNum.ToString());
        if (abilityButtons.Length > abilityNum)
        {
            Debug.Log("MenuManager:Activate Item button content id  " + abilityButtons[abilityNum].contentId);
            playerInfo.ActivateOrDeactivateAbility(abilityButtons[abilityNum].contentId);
            UpdateAbilities();
        }
        
    }

    public void CloseMenu()
    {
        Time.timeScale = 1;
        menuPanel.gameObject.SetActive(false);
        PlayerHealthPanelManager.GetInstance().DisplayHealthPanel();
        PlayerInfo.GetInstance().ExitItemsAndAbilitiesSetupMode();
    }

    public void DisplayMenu()
    {
        Time.timeScale = 0;
        PlayerHealthPanelManager.GetInstance().HideHealthPanel();
        // UserLogManager.GetInstance().
        menuPanel.gameObject.SetActive(true);
        HideAllPanels();
    }
}
