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

public class ShopItemButton : Button
{
    public bool isEmpty;

    [Header("UI")]
    public Tooltip tooltip;
    public GameObject pricePanel;
    public TextMeshProUGUI priceText;
    public GameObject quantityPanel;
    public TextMeshProUGUI quantityText;

    [Header("Data")]
    public string title;
    public string description;

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (!isEmpty)
        {
            tooltip.Display(title, description);
        }
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        // tooltip.gameObject.SetActive(false);
        tooltip.IsActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
