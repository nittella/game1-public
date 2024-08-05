using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;


struct UserLogLine
{
    public TextMeshProUGUI TMPLine;
    public bool isActive;
    public float timeLeft;
}

public class UserLogManager : MonoBehaviour
{

    public GameObject logPanel;
    public TextMeshProUGUI[] logLinesTMP;
    private UserLogLine[] userLogLines;
    public float timeOnDisplay = 1.0f;
    public int maxSymbols = 50;
    private static UserLogManager instance;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one UserLogManager in the scene");
        }
        instance = this;
    }

    public static UserLogManager GetInstance()
    {
        return instance;
    }
    // Start is called before the first frame update
    void Start()
    {
        userLogLines = new UserLogLine[logLinesTMP.Length];
        for (int i=0; i < logLinesTMP.Length; i++)
        {
            DisableLine(i);
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < userLogLines.Length; i++)
        {
            if (userLogLines[i].isActive)
            {
                userLogLines[i].timeLeft -= Time.deltaTime;
                if (userLogLines[i].timeLeft < 0.0f)
                {
                    DisableLine(i);
                }
            }
        }
    }

    private void DisableLine(int lineId)
    {
            userLogLines[lineId].timeLeft = 0.0f;
            userLogLines[lineId].isActive = false;
            userLogLines[lineId].TMPLine = logLinesTMP[lineId];
            userLogLines[lineId].TMPLine.text = "";
            userLogLines[lineId].TMPLine.gameObject.SetActive(false);
    }

    public void Show(string text)
    {
        for (int i = 0; i < userLogLines.Length; i++)
        {
             if (!userLogLines[i].isActive)
             {
                userLogLines[i].timeLeft = timeOnDisplay;
                userLogLines[i].isActive = true;
                userLogLines[i].TMPLine.text = text.Substring(0, Math.Min(maxSymbols, text.Length));
                userLogLines[i].TMPLine.gameObject.SetActive(true);
                break;
             }
        }
    }
}
