using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Quest[] init_quests;
 
    // Start is called before the first frame update
    void Start()
    {

    }

    void Awake()
    {
        if (instance == null)
        {
            SetupGameManager();
        } else if (instance != this)
        {
            Destroy(gameObject);
        }

    }

    public static GameManager GetInstance()
    {
        return instance;
    }

    public void SetupGameManager()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Quest Find(string questId)
    {
        foreach (Quest quest in init_quests)
        {
            if (quest.GetId() == questId)
            {
                return quest;
            }
        }
        return default(Quest);
    }

    public void TakeQuest(string questId)
    {
        Find(questId).Take();
        Debug.Log("Quest has been taken");
    }

    public List<Quest> GetInProgressQuests()
    {
        List<Quest> result = new();
        foreach (Quest quest in init_quests)
        {
            if (quest.IsTaken())
            {
                result.Add(quest);
            }
            
        }
        return result;
    }

    public List<Quest> GetDoneQuests()
    {
        List<Quest> result = new();
        foreach (Quest quest in init_quests)
        {
            if (quest.IsDone())
            {
                result.Add(quest);
            }
            
        }
        return result;
    }

}
