using System.Collections;
using System.Collections.Generic;
using Ink.Parsed;
using TMPro;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    private static MenuManager instance;
    public bool canBeShown = true;
    [SerializeField] private GameObject menuPanel;

    public string selectedQuestId;
    public string lastSelectedQuestId;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayJournal()
    {
        if (!canBeShown)
        {
            return;
        }
        if (menuPanel.activeSelf & journalPanel.activeSelf)
        {
            CloseMenu();
        } else 
        {   
            Time.timeScale = 0;
            UpdateInProgressQuestList();
            UpdateDoneQuestList();

            UpdateSelectedQuestId();
            UpdateActiveQuestPanel();

            menuPanel.gameObject.SetActive(true);
            mapPanel.gameObject.SetActive(false);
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
        if (menuPanel.activeSelf & mapPanel.activeSelf)
        {
            CloseMenu();
        } else 
        {
            Time.timeScale = 0;
            menuPanel.gameObject.SetActive(true);
            journalPanel.gameObject.SetActive(false);
            mapPanel.gameObject.SetActive(true);
        }
    }

    public void CloseMenu()
    {
        Time.timeScale = 1;
        menuPanel.gameObject.SetActive(false);
    }

    
}
