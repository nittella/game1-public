using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    private static MenuManager instance;
    public bool canBeShown = true;
    [SerializeField] private GameObject menuPanel;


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
            menuPanel.gameObject.SetActive(true);
            mapPanel.gameObject.SetActive(false);
            journalPanel.gameObject.SetActive(true);
        }
    }

    private void UpdateInProgressQuestList()
    {
        int cnt = 0;
        Quest[] inProgressQuests = GameManager.GetInstance().GetInProgressQuests();
        foreach (GameObject title in inProgressTitles)
        {
            if (cnt < inProgressQuests.Length)
            {
                title.gameObject.SetActive(true);
                title.gameObject.GetComponent<TextMeshProUGUI>().SetText(inProgressQuests[0].GetTitle());
            }
            else 
            {
                title.gameObject.SetActive(false);
            }
            
        }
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
            menuPanel.gameObject.SetActive(true);
            journalPanel.gameObject.SetActive(false);
            mapPanel.gameObject.SetActive(true);
        }
    }

    public void CloseMenu()
    {
        menuPanel.gameObject.SetActive(false);
    }
}
