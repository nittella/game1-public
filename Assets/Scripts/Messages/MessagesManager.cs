using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MessagesManager : MonoBehaviour
{
    private static MessagesManager instance;

    [Header("Central Messages Panel")]
    [SerializeField] private GameObject centralMessagesPanel;
    [SerializeField] private TextMeshProUGUI centralMessagesTitle;
    [SerializeField] private TextMeshProUGUI centralMessagesText;
    [SerializeField] private Image centralMessagesImage;

    private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue Manager in the scene");
        }
        instance = this;
    }

    public static MessagesManager GetInstance() 
    {
        return instance;
    }


    // Start is called before the first frame update
    void Start()
    {
        centralMessagesPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowMessage(String title, String text, Sprite image)
    {
        centralMessagesPanel.SetActive(true);
        centralMessagesTitle.text = title;
        centralMessagesText.text = text;
        centralMessagesImage.sprite = image;
    }

    public void HideMessage()
    {
        centralMessagesPanel.SetActive(false);
        centralMessagesTitle.text = "";
        centralMessagesText.text = "";
    }
}

