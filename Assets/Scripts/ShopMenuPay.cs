using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;

public class ShopMenuPay : MonoBehaviour
{
    [SerializeField] private TMP_Text selectedText;
    [SerializeField] private GameObject parentSpawnUnder;
    private Button firstButton, previousButton;
    public Button cancelButton;
    public ShopMenu shopMenu;
    public ScrollSnapTo scrollSnapTo;

    public int amountSelected, amountNeeded;
    [SerializeField] CoinInShopButton prefab;

    public List<MoneyObject> selectedCoins;

    GameManager gm;

    void OnEnable()
    {
        gm = GameManager.gm;
        Initialize();
    }

    public void Initialize()
    {
        // reset previously selected coins
        if(selectedCoins != null && selectedCoins.Count > 0)
        {
            foreach(MoneyObject m in selectedCoins)
            {
                m.selected = false;
            }
        }
        selectedCoins = new List<MoneyObject>();
        amountSelected = 0;
        GenerateCoins();
        UpdateSelectedText();
    }

    public void UpdateSelectedText()
    {
        selectedText.text = "Selected:\n" + amountSelected + "/" + amountNeeded;
    }

    public void GenerateCoins()//(bool isFirstTime)
    {
        Debug.Log("Generating coin display...");
        MoneyType mtype = MoneyType.Coin;
        CurrencyType cType = GameManager.gm.currentShop.currencyType;

        // destroy old children first
        foreach (Transform child in parentSpawnUnder.transform)
        {
            Destroy(child.gameObject);
        }

        inventoryObject inv = GameManager.gm.inventory;

        //itemCount = 0;

        // int gol = 0;
        // int ryy = 0;
        // int dwey = 0;
        // int skia = 0;


        firstButton = null;
        bool isFirst = true;
        // spawn new display
        for (int i = 0; i < inv.money.Count; i++)
        {
            if (inv.money[i].moneyType == mtype && inv.money[i].currencyType == cType)
            {
                // if(isFirstTime) // reset selection state if initializing
                // {
                //     inv.money[i].selected = false;
                // }

                // create the UI display for the item
                CoinInShopButton iui = Instantiate(prefab, parentSpawnUnder.transform);
                iui.shopMenuPay = this;
                iui.moneyObject = inv.money[i];
                iui.UpdateGraphic();

                var nav = iui.button.navigation;

                // navigation stuff
                if (isFirst)
                {
                    firstButton = iui.button;
                    isFirst = false;
                }
                else
                {
                    nav.selectOnDown = firstButton; // this will be overriden unless this is the final button
                    nav.selectOnUp = previousButton;
                    iui.button.navigation = nav;

                    // override the previous selectOnDown to be this button
                    var pNav = previousButton.navigation;
                    pNav.selectOnDown = iui.button;
                    previousButton.navigation = pNav;

                }

                // set this button to the previous before moving forwards in the loop
                previousButton = iui.button;
            }
        }

        // set first button's navigation up to the last button
        if (firstButton != null)
        {
            Navigation nav = firstButton.navigation;
            nav.selectOnUp = parentSpawnUnder.transform.GetChild(parentSpawnUnder.transform.childCount - 1).GetComponent<CoinInShopButton>().button;
            firstButton.navigation = nav;
        }


        //SendToDisplayButtons();
    
    }

    public void SendToDisplayButtons()
    {
        // make sure there is at least one item of the type
        if (firstButton != null)
        {
            // set decline button to the previous button
            gm.dungeonPlayer.buttonSelectOnDecline = gm.dungeonPlayer.eventSystem.currentSelectedGameObject;

            // move the selection to the first item
            gm.dungeonPlayer.eventSystem.SetSelectedGameObject(firstButton.gameObject);
        }

    }

    public void CancelButtonClicked()
    {
        gm.dungeonPlayer.buttonSelectOnDecline = shopMenu.sideButtonSentFrom;
        gm.dungeonPlayer.eventSystem.SetSelectedGameObject(shopMenu.lastClickedShopItemButton);
        gameObject.SetActive(false);
    }

    public void ConfirmButtonClicked()
    {
        if(amountSelected < amountNeeded)
        {
            gm.dungeonPlayer.ui.GenerateNotification("Not enough money selected!");
        }
        else
        {
            PerformTransaction();
        }
    }

    public void AutoButtonClicked()
    {
        if(amountSelected >= amountNeeded) return;
        
        int i = 0;
        while(amountSelected < amountNeeded)
        {
            Debug.Log("iteraring through moneyslot index i="+i);
            if(gm.inventory.money.Count > i){ // iterate through coins
                MoneyObject m = gm.inventory.money[i];
                if(m.moneyType == MoneyType.Coin && m.currencyType == gm.currentShop.currencyType) // check if it is the correct currency
                {
                    if(m.selected == false && m.favorited == false) // make sure it hasn't been selected already or been favorited
                    {
                        selectedCoins.Add(m);
                        amountSelected += m.value;
                        m.selected = true;
                    }
                }
            }
            i++;
        }

        GenerateCoins(); // generate coin display again since the coins need to be shown as selected
        selectedText.text = "Selected:\n" + amountSelected + "/" + amountNeeded;
        gm.dungeonPlayer.ui.GenerateNotification("Automatically selected coins!");
    }

    private void PerformTransaction()
    {
        foreach(MoneyObject coin in selectedCoins)
        {
            gm.inventory.money.Remove(coin);
        }

        gm.currentShopMeta.vendorWalletCurrent += Mathf.RoundToInt( (float) amountNeeded * 0.5f);

        gm.inventory.AddItem(shopMenu.selectedItem.item, shopMenu.shopSelectionAmount);

        //gm.dungeonPlayer.ui.GenerateNotification("Added "+shopMenu.shopSelectionAmount+"x "+ shopMenu.selectedItem.item.itemName+" to inventory");

        int changeToGive = amountSelected - amountNeeded;

        if(changeToGive > 0)
        {
            gm.GenerateAndAddMoney(changeToGive, gm.currentShop.region);
            gm.dungeonPlayer.ui.GenerateNotification("Recieved "+changeToGive+" in change");
        }


        shopMenu.UpdateVendorStatusText();
        shopMenu.GenerateMoneyText();
        CancelButtonClicked();

    }


}
