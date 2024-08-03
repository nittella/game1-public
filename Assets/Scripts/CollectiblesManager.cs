using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectiblesManager : MonoBehaviour
{

    public static CollectiblesManager instance;
    public int amount = 0;

    void Awake()
    {
        instance = this;
    }

    public static CollectiblesManager GetInstance()
    {
        return instance;
    }

    void Start()
    {
        UIController.instance.UpdateCollectiblesDisplay(amount);
    }

    public void AddCollectible(int amountToAdd)
    {
        if (amountToAdd >= 0)
        {
            amount += amountToAdd;
        }

        UIController.instance.UpdateCollectiblesDisplay(amount);
    }

    public void RemoveCollectible(int amountToRemove)
    {
        if (amountToRemove >= 0)
        {
            amount -= amountToRemove;
        }
        amount = Math.Max(amount, 0);

        UIController.instance.UpdateCollectiblesDisplay(amount);
    }


}
