using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Highlightable : MonoBehaviour
{
    public Button button;
    public Sprite highlightedSprite;
    public Sprite highlightedColor;
    private Sprite normalSprite;
    private Sprite normalColor;
    // Start is called before the first frame update
    void Start()
    {
        normalSprite = button.GetComponent<Image>().sprite;
        normalColor = button.GetComponent<Image>().sprite;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetHighlight(bool state)
    {
        if (state)
        {
            button.GetComponent<Image>().sprite = highlightedSprite;
        }
        else 
        {
            button.GetComponent<Image>().sprite = normalSprite;
        }
    }
}
