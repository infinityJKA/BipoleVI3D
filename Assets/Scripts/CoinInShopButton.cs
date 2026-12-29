using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;


public class CoinInShopButton : MonoBehaviour, ISelectHandler
{
    public TMP_Text nameText;//, yearText;
    public GameObject selected;
    public MoneyObject moneyObject;
    public ShopMenuPay shopMenuPay;
    public Button button;
    public RectTransform rectTransform;

    public void OnSelect(BaseEventData eventData)
    {
        // UpdateDescription();
        shopMenuPay.scrollSnapTo.SnapTo(rectTransform);

    }

    public void UpdateGraphic()
    {
        nameText.text = moneyObject.itemName;// + " ("+moneyObject.mintYear+" AN)";
        //yearText.text = "("+moneyObject.mintYear+" AN)";
        selected.SetActive(moneyObject.selected);
    }

    // public void UpdateDescription()
    // {
    //     microeconomicsUI.nameText.text = moneyObject.itemName;
    //     microeconomicsUI.descriptionText.text =
    //     "Base Value: " + moneyObject.value + "\n" +
    //     "Mint Year: " + moneyObject.mintYear + "\n" +
    //     "Condition: " + moneyObject.condition + "\n" +
    //     moneyObject.itemDescription;
    // }

    public void OnClick()
    {
        if(moneyObject.selected)
        {
            moneyObject.selected = false;
            selected.SetActive(false);
            shopMenuPay.amountSelected -= moneyObject.value;
            shopMenuPay.selectedCoins.Remove(moneyObject);
        }
        else
        {
            moneyObject.selected = true;
            selected.SetActive(true);
            shopMenuPay.amountSelected += moneyObject.value;
            shopMenuPay.selectedCoins.Add(moneyObject);
        }

        //UpdateGraphic();

        shopMenuPay.UpdateSelectedText();

    }
}
