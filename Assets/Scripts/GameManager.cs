using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using TMPro;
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

    private Quest Find(string questId)
    {
        foreach (Quest quest in init_quests)
        {
            if (quest.GetId() == questId)
            {
                return quest;
            }
        }
        return new Quest();
    }

    public void TakeQuest(string questId)
    {
        Find(questId).Take();
        Debug.Log("Quest has been taken");
    }

    public Quest[] GetInProgressQuests()
    {
        return init_quests;
    }

    public Quest[] GetDoneQuests()
    {
        return init_quests;
    }

}
