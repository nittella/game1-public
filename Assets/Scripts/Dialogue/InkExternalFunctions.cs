using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ink.Runtime;

public class InkExternalFunctions
{
    public void Bind(Story story, Animator emoteAnimator)
    {
        story.BindExternalFunction("playEmote", (string emoteName) => PlayEmote(emoteName, emoteAnimator));
        story.BindExternalFunction("openShop", OpenShop);
        story.BindExternalFunction("takeQuest", (string questId) => TakeQuest(questId));
    }

    public void Unbind(Story story) 
    {
        story.UnbindExternalFunction("playEmote");
        story.UnbindExternalFunction("openShop");
    }

    public void PlayEmote(string emoteName, Animator emoteAnimator)
    {
        if (emoteAnimator != null) 
        {
            emoteAnimator.Play(emoteName);
        }
        else 
        {
            Debug.LogWarning("Tried to play emote, but emote animator was "
                + "not initialized when entering dialogue mode.");
        }
    }

    public void OpenShop()
    {
        ShopManager.GetInstance().DisplayShop();
    }

    public void TakeQuest(string questId)
    {
        GameManager.instance.TakeQuest(questId);
        Debug.Log("Quest " + questId + " has been taken");
    }
    
}
