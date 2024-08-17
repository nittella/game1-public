using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("UI - Shop Panel")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private ShopItemButton[] cells;
    [SerializeField] private Sprite emptyCellSprite;

    [Header("UI - Modal")]
    [SerializeField] private GameObject modalPanel;
    [SerializeField] private GameObject quantityPanel;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemTitle;
    [SerializeField] private Slider quantitySlider;
    [SerializeField] private TextMeshProUGUI quantityMaxAmount;
    [SerializeField] private TextMeshProUGUI quantitySelectedAmount;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private Button buyButton;

    
    [Header("Data")]
    [SerializeField] private ShopItem[] items;

    private int selectedItemId;
    private int selectedQuantity = 0;

    private static ShopManager instance;

        private void Awake() 
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Shop Manager in the scene");
        }
        instance = this;
    }

    public static ShopManager GetInstance()
    {
        return instance;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayShop()
    {
        shopPanel.gameObject.SetActive(true);
        int cnt = 0;
        List<ShopItem> itemsForSale = GetForSaleItems();

        modalPanel.gameObject.SetActive(false);

        foreach (ShopItemButton cell in cells)
        {
            if (cnt < itemsForSale.Count)
            {
                cell.SetContentStatus(true, itemsForSale[cnt].GetSprite());
                // cell.gameObject.GetComponent<Image>().sprite = itemsForSale[cnt].GetSprite();
                cell.title = itemsForSale[cnt].GetTitle();
                cell.description = itemsForSale[cnt].GetDescription();

                cell.pricePanel.gameObject.SetActive(true);
                cell.priceText.text = itemsForSale[cnt].price.ToString();

                if (itemsForSale[cnt].quantity > 1)
                {
                    cell.quantityPanel.gameObject.SetActive(true);
                    cell.quantityText.text = itemsForSale[cnt].quantity.ToString();
                }
                else 
                {
                    cell.quantityPanel.gameObject.SetActive(false);
                }
                
                cell.isEmpty = false;
            }
            else 
            {
                cell.SetContentStatus(false);
                cell.quantityPanel.gameObject.SetActive(false);
                cell.pricePanel.gameObject.SetActive(false);
            }
            cnt += 1;
        }
    }

    public void CloseShop()
    {
        shopPanel.gameObject.SetActive(false);
    }

    public void CloseBuyItemModal()
    {
        modalPanel.gameObject.SetActive(false);
    }

    private List<ShopItem> GetForSaleItems()
    {
        List<ShopItem> result = new();
        foreach (ShopItem item in items)
        {
            if (item.IsForSale())
            {
                result.Add(item);
            }
            
        }
        return result;
    }

    public void DisplayBuyItemModal(int itemId)
    {
        Debug.Log("ShopManager:DisplayBuyItemModal: itemId " + itemId.ToString());
        if (itemId < 0 | itemId >= GetForSaleItems().Count)
        {
            return;
        }
        ShopItem targetItem = GetForSaleItems()[itemId];
        selectedItemId = itemId;
        selectedQuantity = targetItem.quantity;

        itemIcon.sprite = targetItem.GetSprite();
        itemTitle.text = targetItem.GetTitle();
        int totalPrice = targetItem.price * targetItem.quantity;
        priceText.text = totalPrice.ToString();
        priceText.color = Color.white;
        buyButton.interactable = true;
        if (totalPrice > CollectiblesManager.GetInstance().amount)
        {
            priceText.color = Color.red;
            buyButton.interactable = false;        
        }

        if (targetItem.quantity > 1)
        {
            quantitySlider.maxValue = targetItem.quantity;
            quantitySlider.minValue = 1;
            quantitySlider.value = targetItem.quantity;
            quantityMaxAmount.text = targetItem.quantity.ToString();
            quantitySelectedAmount.text = targetItem.quantity.ToString();
            quantityPanel.gameObject.SetActive(true);
        } else
        {
            quantityPanel.gameObject.SetActive(false);
        }

        modalPanel.gameObject.SetActive(true);
    }

    public void UpdateModalPanel()
    {
        if (selectedItemId < 0 | selectedItemId >= GetForSaleItems().Count)
        {
            return;
        }
        ShopItem targetItem = GetForSaleItems()[selectedItemId];

        selectedQuantity = Mathf.Clamp(Mathf.RoundToInt(quantitySlider.value), 1, targetItem.quantity);
        quantitySelectedAmount.text = selectedQuantity.ToString();
        int totalPrice = targetItem.price * selectedQuantity;
        priceText.text = totalPrice.ToString();
        priceText.color = Color.white;
        buyButton.interactable = true;
        if (totalPrice > CollectiblesManager.GetInstance().amount)
        {
            priceText.color = Color.red;
            buyButton.interactable = false;
        }
    }

    private void RemoveSelectedItem()
    {
        ShopItem targetItem = GetForSaleItems()[selectedItemId];
        targetItem.quantity -= selectedQuantity;
        targetItem.quantity = Math.Max(targetItem.quantity, 0);
        if (targetItem.quantity == 0)
        {
            targetItem.status = ShopItemStatus.SOLD;
        }
        
    }

    public void BuySelectedItem()
    {
        if (selectedItemId < 0 | selectedItemId >= GetForSaleItems().Count)
        {
            modalPanel.gameObject.SetActive(false);
            Debug.LogError("ShopManager: No such Item to buy");
            return;
        }
        ShopItem targetItem = GetForSaleItems()[selectedItemId];

        int totalPrice = selectedQuantity * targetItem.price;

        if (targetItem.quantity >= selectedQuantity & CollectiblesManager.GetInstance().amount >= totalPrice)
        {
            // remove collectibles
            CollectiblesManager.GetInstance().RemoveCollectible(totalPrice);

            // remove from shop
            RemoveSelectedItem();
            DisplayShop();

            // apply effects
            if (targetItem.grantedType == ShopItemGrantsType.ABILITY)
            {
                PlayerInfo.GetInstance().AddAbilityById(targetItem.grantedItemOrAbilityId);
            } else if (targetItem.grantedType == ShopItemGrantsType.ITEM)
            {
                PlayerInfo.GetInstance().AddItemsById(targetItem.grantedItemOrAbilityId, selectedQuantity);
            }
        }
        modalPanel.gameObject.SetActive(false);
    }
}
