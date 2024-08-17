using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEditor;
using Unity.VisualScripting;
using TMPro;



[CustomEditor(typeof(ShopItemButton))]
public class ShopItemButtonEditor : Editor
{
    public override void OnInspectorGUI()
    {
        ShopItemButton targetMenuButton = (ShopItemButton)target;

        // targetMenuButton.tooltip = (Tooltip)EditorGUILayout.ObjectField("Tooltip", targetMenuButton.tooltip, typeof(Tooltip), true);
        // targetMenuButton.pricePanel = (GameObject)EditorGUILayout.ObjectField("Price Panel", targetMenuButton.pricePanel, typeof(GameObject), true);
        // targetMenuButton.priceText = (TextMeshProUGUI)EditorGUILayout.ObjectField("Price Text UI", targetMenuButton.priceText, typeof(TextMeshProUGUI), true);
        // targetMenuButton.quantityText = (TextMeshProUGUI)EditorGUILayout.ObjectField("Quantity Text UI", targetMenuButton.quantityText, typeof(TextMeshProUGUI), true);

        // Show default inspector property editor
        DrawDefaultInspector();
    }
}

public enum ShopItemButtonAppearance
{
    NORMAL,
    HIGHLIGHTED
}

public class ShopItemButton : Button
{
    public bool isEmpty;

    [Header("UI")]
    public GameObject pricePanel;
    public TextMeshProUGUI priceText;
    public GameObject quantityPanel;
    public TextMeshProUGUI quantityText;    

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image mainImage;
    [SerializeField] private Image frameImage;

    [SerializeField] private Sprite defaultBackgroundSprite;
    [SerializeField] private Color defaultBackgroundColor;
    [SerializeField] private Sprite defaultFrameSprite;
    [SerializeField] private Color defaultFrameColor;

    [Header("UI - Highlighted")]
    [SerializeField] private Color highlightedBackgroundColor;
    [SerializeField] private Color highlightedFrameeColor;



    [Header("Data")]
    public string title;
    public string description;
    public string contentId;

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (!isEmpty)
        {
            Tooltip.GetInstance().Display(title, description);
        }
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        // tooltip.gameObject.SetActive(false);
        Tooltip.GetInstance().IsActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetAppearence(ShopItemButtonAppearance appearance)
    {
        if (appearance == ShopItemButtonAppearance.NORMAL)
            {
                backgroundImage.color = defaultBackgroundColor;
                backgroundImage.sprite = defaultBackgroundSprite;
                frameImage.color = defaultFrameColor;
                frameImage.sprite = defaultFrameSprite;
            } else if (appearance == ShopItemButtonAppearance.HIGHLIGHTED)
            {
                backgroundImage.color = highlightedBackgroundColor;
                frameImage.color = highlightedFrameeColor;
            }
    }

    public void SetContentStatus(bool hasContent, Sprite sprite = null)
    {
        isEmpty = !hasContent;
        if (!hasContent)
        {
            mainImage.gameObject.SetActive(false);
            pricePanel.gameObject.SetActive(false);
            quantityPanel.gameObject.SetActive(false);
        } else {
            mainImage.sprite = sprite;
            mainImage.gameObject.SetActive(true);
        }
    }
}
