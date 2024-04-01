using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialoguePanelUI : MonoBehaviour
{

    [Header("Choice and Continue Buttons")]
    public Button[] choiceButtons;
    public Button continueButton;
    public Sprite highlightedSprite;
    public Color highlightedColor;
    private Sprite normalSprite;
    private Color normalColor;

    // Start is called before the first frame update
    void Start()
    {
        normalSprite = continueButton.GetComponent<Image>().sprite;
        normalColor = continueButton.GetComponent<Image>().color;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

