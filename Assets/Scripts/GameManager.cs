using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public enum Fraction {
    PLAYER,
    ENEMY
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public Quest[] init_quests;

    public ItemTemplate[] itemTemplates;

    public AbilityTemplate[] abilityTemplates;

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

    public Quest FindQuest(string questId)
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
        FindQuest(questId).Take();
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

    public ItemTemplate FindItemTemplate(string itemTemplateId)
    {
        foreach (ItemTemplate itemTemplate in itemTemplates)
        {
            if (itemTemplate.GetId() == itemTemplateId)
            {
                return itemTemplate;
            }
        }
        return default(ItemTemplate);
    }

    public AbilityTemplate FindAbilityTemplate(string abilityTemplateId)
    {
        foreach (AbilityTemplate abilityTemplate in abilityTemplates)
        {
            if (abilityTemplate.GetId() == abilityTemplateId)
            {
                return abilityTemplate;
            }
        }
        return default(AbilityTemplate);
    }

}
