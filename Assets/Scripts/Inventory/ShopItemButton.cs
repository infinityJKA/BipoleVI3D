using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopItemButton : MonoBehaviour, ISelectHandler
{

    public Button button;

    //public GameObject previousOnBack;

    public ShopMenu shopMenu;
    public string initializeType;
    public bool isBuying;
    public TMP_Text itemNameText, itemCountText, itemValueText;
    public InventorySlot InventorySlot;

    public RectTransform rectTransform;

    public void UpdateGraphic()
    {
        if (isBuying) itemCountText.text = "";
        else itemCountText.text = InventorySlot.amount + "x";

        itemNameText.text = InventorySlot.item.itemName;

        int num = shopMenu.gm.dungeonPlayer.dm.CalculatePrice(InventorySlot.item.value, isBuying);

        string denom = "g";
        if(shopMenu.gm.currentShop.currencyType == CurrencyType.Bievil) denom = "d";
        else if (shopMenu.gm.currentShop.currencyType == CurrencyType.Farle) denom = "y";
        else if (shopMenu.gm.currentShop.currencyType == CurrencyType.ShadowRealm) denom = "ā́";

        itemValueText.text = num + denom;

    }

    public void UpdateDescription()
    {
        shopMenu.nameText.text = InventorySlot.item.itemName;
        shopMenu.descriptionText.text =
        "Base value: "+ InventorySlot.item.value+"\n"
        + InventorySlot.item.itemDescription + "\n\n";

        if (InventorySlot.item.itemType == ItemType.Equipment) { 
            shopMenu.descriptionText.text += InventorySlot.item.equipmentAction.actionDescription;
        }

    }

    public void OnSelect(BaseEventData eventData)
    {
        //shopMenu.CreateDisplay(initializeType);
        UpdateDescription();
        //shopMenu.gm.dungeonPlayer.buttonSelectOnDecline = previousOnBack;
        shopMenu.gm.dungeonPlayer.buttonSelectOnDecline = shopMenu.sideButtonSentFrom;
        shopMenu.buySellParent.SetActive(false);
        shopMenu.scrollSnapTo.SnapTo(rectTransform);
    }

    public void OnClick()
    {
        if (shopMenu.isBuying)
        {
            if(shopMenu.gm.dungeonPlayer.dm.CalculatePrice(InventorySlot.item.value, true) > shopMenu.gm.GetTotalMoney(shopMenu.gm.currentShop.currencyType, true))
            {
                shopMenu.gm.dungeonPlayer.ui.GenerateNotification("Not enough money!");
                return;
            }
        }

        shopMenu.selectedItem = InventorySlot;
        shopMenu.buySellParent.SetActive(true);
        shopMenu.UpdateBuySellPopup();
        EventSystem.current.SetSelectedGameObject(shopMenu.buySellFirstSelect);
        shopMenu.gm.dungeonPlayer.buttonSelectOnDecline = gameObject;
        shopMenu.lastClickedShopItemButton = gameObject;

        shopMenu.shopSelectionAmount = 1;
        shopMenu.UpdateBuySellPopup();


    }




}
