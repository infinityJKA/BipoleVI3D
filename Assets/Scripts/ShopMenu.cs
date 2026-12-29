using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    [HideInInspector] public GameManager gm;

    public GameObject buySellButton, exitButton, confirmButton;
    public TMP_Text buySellButtonText;
    public bool isBuying = true;

    public GameObject parentSpawnUnder;
    public ScrollSnapTo scrollSnapTo;
    public ShopItemButton itemPrefab;
    private ShopItemButton firstButton, previousButton;
    public TMP_Text nameText, descriptionText, fundsText, vendorStatusText;

    public InventorySlot selectedItem;
    public GameObject buySellParent, cashOrCheckParent;
    public TMP_Text buySellText;
    public GameObject buySellFirstSelect, cashOrCheckFirstSelect, payFirstSelect, payBackSelect, lastClickedShopItemButton;
    public ShopMenuPay payParent;

    //[HideInInspector] public int buySellCount;

    public Image vendorPortrait;

    [HideInInspector] public int itemCount;
    [HideInInspector] public int shopSelectionAmount;

    [HideInInspector] private string lastCreatedDisplay;
    [HideInInspector] public GameObject sideButtonSentFrom;

    private void OnEnable()
    {
        gm = GameManager.gm;
    }

    public void BuySellChangeAmount(int amount)
    {
        if (amount > 0)
        {
            if (!isBuying) // if selling
            {
                if (shopSelectionAmount + amount >= selectedItem.amount)
                {
                    shopSelectionAmount = selectedItem.amount;
                }
                else
                {
                    shopSelectionAmount += amount;
                }
            }
            else // if buying
            {
                if (gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * (shopSelectionAmount + amount), isBuying) <= gm.GetTotalMoney(gm.currentShop.currencyType, true))
                {
                    shopSelectionAmount += amount;
                }
                else
                {
                    Debug.Log("Can't afford this amount!");
                }
            }

        }
        else
        {
            if (shopSelectionAmount + amount < 1)
            {
                shopSelectionAmount = 1;
            }
            else
            {
                shopSelectionAmount += amount;
            }
        }
    
    }

    //public void GenerateBuySellText()
    //{

    //    string s = "BUYING x";
    //    if (!isBuying)
    //    {
    //        s = "SELLING x";
    //    }
        
    //    s = s + buySellCount + " " + selectedItem.item.itemName +" for ";

    //    int num = gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value, isBuying);

    //    string denom = "g";
    //    if (gm.currentShop.currencyType == CurrencyType.Bievil) denom = "d";
    //    else if (gm.currentShop.currencyType == CurrencyType.Farle) denom = "y";
    //    else if (gm.currentShop.currencyType == CurrencyType.ShadowRealm) denom = "ā́";

    //    s = s + num + denom;

    //    buySellText.text = s;

    //}

    public void UpdateBuySellPopup()
    {
        string s;
        if (isBuying) s = "BUYING";
        else s = "SELLING";

        s = s + " x" + shopSelectionAmount + " "+ selectedItem.item.itemName +" for ";

        int totalPrice = gm.dungeonPlayer.dm.CalculatePrice( (selectedItem.item.value*shopSelectionAmount), isBuying);

        string c;
        if(gm.currentShop.currencyType == CurrencyType.Bieace) c = "Gole";
        else if(gm.currentShop.currencyType == CurrencyType.Bievil) c = "Dwey";
        else if(gm.currentShop.currencyType == CurrencyType.Farle) c = "Ryy";
        else c = "Skĭā́";

        s = s + totalPrice + " " + c;

        buySellText.text = s;
        //buySellParent.SetActive(true);
    }

    public void SetSideButtonSentFrom()
    {
        sideButtonSentFrom = GameManager.gm.dungeonPlayer.eventSystem.currentSelectedGameObject;
    }

    public void CreateDisplay(string str)
    {
        ItemType itype = ItemType.NULL;
        if (str == "Equipment") itype = ItemType.Equipment;
        else if (str == "Consumable") itype = ItemType.Consumable;
        else if (str == "Material") itype = ItemType.Material;
        else if (str == "Book") itype = ItemType.Book;
        else if (str == "Food") itype = ItemType.Food;
        else if (str == "Drug") itype = ItemType.Drug;

        // destroy old children first
        foreach (Transform child in parentSpawnUnder.transform)
        {
            Destroy(child.gameObject);
        }

        if(str != "NONE"){
            List<InventorySlot> items;

            if (isBuying)
            {
                items = gm.currentShop.itemsForSale;
            }
            else
            {
                items = gm.inventory.Container;
            }

            itemCount = 0;

            firstButton = null;
            bool isFirst = true;
            
            // spawn new display
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].item.itemType == itype)
                {
                    // create the UI display for the item
                    ShopItemButton sib = Instantiate(itemPrefab, parentSpawnUnder.transform);
                    sib.shopMenu = this;
                    sib.InventorySlot = items[i];
                    sib.isBuying = isBuying;

                    //sib.previousOnBack = GameManager.gm.dungeonPlayer.eventSystem.currentSelectedGameObject;

                    sib.UpdateGraphic();

                    itemCount++;

                    var nav = sib.button.navigation;

                    // navigation stuff
                    if (isFirst)
                    {
                        firstButton = sib;
                        isFirst = false;
                    }
                    else
                    {
                        nav.selectOnDown = firstButton.button; // this will be overriden unless this is the final button
                        nav.selectOnUp = previousButton.button;
                        sib.button.navigation = nav;

                        // override the previous selectOnDown to be this button
                        var pNav = previousButton.button.navigation;
                        pNav.selectOnDown = sib.button;
                        previousButton.button.navigation = pNav;

                    }

                    // set this button to the previous before moving forwards in the loop
                    previousButton = sib;
                }
            }

            lastCreatedDisplay = str;
        }

        // set other info
        UpdateVendorStatusText();

        if(str != "NONE"){
            // set first button's navigation up to the last button
            if (firstButton != null)
            {
                Navigation nav = firstButton.button.navigation;
                nav.selectOnUp = parentSpawnUnder.transform.GetChild(parentSpawnUnder.transform.childCount - 1).GetComponent<ShopItemButton>().button;
                firstButton.button.navigation = nav;
            }

        }
        //SendToDisplayButtons();
    }

    public void UpdateVendorStatusText()
    {
        string vString = "Vendor is NOT BUYING";
        float vAmount = (float) gm.currentShopMeta.vendorWalletCurrent / gm.currentShopMeta.vendorWallet;
        Debug.Log("v wallet current (" + gm.currentShopMeta.vendorWalletCurrent + ")  v wallet base (" + gm.currentShopMeta.vendorWallet + ")  v amount (" + vAmount + ")");
        Debug.Log("v amount = "+vAmount);

        if(vAmount >= 5f)
        {
            vString = "Vendor funds are SUPERNUMERARY";
        }
        else if(vAmount >= 1.5f)
        {
            vString = "Vendor funds are RECREMENTITIOUS";
        }
        else if (vAmount >= 0.90f)
        {
            vString = "Vendor funds are ASTIR";
        }
        else if (vAmount >= 0.75f)
        {
            vString = "Vendor funds are FECUND";
        }
        else if (vAmount >= 0.5f)
        {
            vString = "Vendor funds are GENIAL";
        }
        else if (vAmount >= 0.25f)
        {
            vString = "Vendor funds are LANGUID";
        }
        else if (vAmount > 0f)
        {
            vString = "Vendor funds are DESTITUTE";
        }

        vendorStatusText.text = vString;
    }

    public void GenerateMoneyText()
    {
        string cur = "Gole";
        if(gm.currentShop.currencyType == CurrencyType.Bievil) cur = "Dwey";
        else if(gm.currentShop.currencyType == CurrencyType.Bievil) cur = "Ryy";
        else if(gm.currentShop.currencyType == CurrencyType.Bievil) cur = "Skĭā́";

        fundsText.text = gm.GetTotalMoney(gm.currentShop.currencyType, false) + " " + cur +" total\n"+
         gm.GetTotalMoney(gm.currentShop.currencyType, true) + " " +cur +" usable";
    }

    public void InitializeMenu()
    {
        isBuying = false; //this will get swapped by UpdateBuySellButton() to be true
        UpdateBuySellButton();
        GenerateMoneyText();

        vendorPortrait.sprite = gm.currentShop.vendorPortrait; 

        foreach (Transform child in parentSpawnUnder.transform)
        {
            Destroy(child.gameObject);
        }

    }

    
    public void UpdateBuySellButton()
    {
        isBuying = !isBuying;

        if (isBuying)
        {
            buySellButtonText.text = "BUYING";
            buySellButtonText.color = Color.yellow;
        }
        else
        {
            buySellButtonText.text = "SELLING";
            buySellButtonText.color = Color.green;
        }
    }

    public void ClickedBuySellButton()
    {
        if(isBuying) isBuying = false;
        else isBuying = true;
        UpdateBuySellButton();
    }

    public void ClickedExitButton()
    {
        gameObject.SetActive(false);
        gm.dungeonPlayer.ui.dialogueBox.SetActive(true);
        gm.dungeonPlayer.inputState = DungeonInputControlState.Dialogue;
        gm.dungeonPlayer.ProgressDialogue();
    }

    public void SendToDisplayButtons()
    {
        // make sure there is at least one item of the type
        if (firstButton != null)
        {
            // set decline button to the previous button
            GameManager.gm.dungeonPlayer.buttonSelectOnDecline = GameManager.gm.dungeonPlayer.eventSystem.currentSelectedGameObject;

            // move the selection to the first item
            GameManager.gm.dungeonPlayer.eventSystem.SetSelectedGameObject(firstButton.button.gameObject);
        }

    }

    public void SelectedItemAmount()
    {
        if (!isBuying)
        {
            Debug.Log("current v wallet (" + gm.currentShopMeta.vendorWalletCurrent + ")  base v wallet (" + gm.currentShopMeta.vendorWallet + ")  price (" + gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying) + ")");
            if(gm.currentShopMeta.vendorWalletCurrent + (gm.currentShopMeta.vendorWallet*0.15) >= gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying))
            {
                if(gm.currentShopMeta.vendorWalletCurrent < gm.currentShopMeta.vendorWallet * 0.25f)
                { // if only check is available
                    AcceptCheck();
                }
                else
                {
                    cashOrCheckParent.SetActive(true);
                    GameManager.gm.dungeonPlayer.eventSystem.SetSelectedGameObject(cashOrCheckFirstSelect);
                    GameManager.gm.dungeonPlayer.buttonSelectOnDecline = GameManager.gm.dungeonPlayer.eventSystem.currentSelectedGameObject;

                }
            }
            else
            {
                gm.dungeonPlayer.ui.GenerateNotification("Vendor can't afford!");
            }
        }
        else // this means the player is buying an item instead of selling
        {
            if(gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying) > gm.GetTotalMoney(gm.currentShop.currencyType, true))
            {
                gm.dungeonPlayer.ui.GenerateNotification("You can't afford!");
            }
            else
            {
                payParent.amountNeeded = gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying);
                payParent.gameObject.SetActive(true);
                GameManager.gm.dungeonPlayer.buttonSelectOnDecline = payBackSelect;
                GameManager.gm.dungeonPlayer.eventSystem.SetSelectedGameObject(payFirstSelect);
            }
        }
    }

    public void AcceptCheck()
    {
        gm.inventory.RemoveItem(selectedItem.item, shopSelectionAmount);
        MoneyObject c = gm.GenerateCheck(gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying), gm.currentShop.currencyType, gm.currentShop.vendorName);
        gm.inventory.money.Add(c);

        gm.currentShopMeta.vendorWalletCurrent -= gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying);

        gm.dungeonPlayer.ui.GenerateNotification("Recieved check");

        cashOrCheckParent.SetActive(false);
        buySellParent.SetActive(false);

        GenerateMoneyText();
        CreateDisplay(lastCreatedDisplay);
        SendToDisplayButtons();
        if(firstButton == null)
        {
            GameManager.gm.dungeonPlayer.eventSystem.SetSelectedGameObject(sideButtonSentFrom);
        }
    }

    public void AcceptCash()
    {
        gm.inventory.RemoveItem(selectedItem.item, shopSelectionAmount);

        int amount = gm.dungeonPlayer.dm.CalculatePrice(selectedItem.item.value * shopSelectionAmount, isBuying);

        Debug.Log("amount before tax "+amount);

        float tax = gm.dungeonPlayer.dm.CalculateIncomeTax();

        Debug.Log("tax amount "+tax);
        gm.dungeonPlayer.ui.GenerateNotification(tax+"% income tax applied");

        amount = (int) ( amount - ( (float)amount * (tax/100) ) );

        Debug.Log("amount after tax "+amount);

        gm.GenerateAndAddMoney(amount, gm.currentShop.region);

        gm.currentShopMeta.vendorWalletCurrent -= amount;

        cashOrCheckParent.SetActive(false);
        buySellParent.SetActive(false);

        GenerateMoneyText();
        CreateDisplay(lastCreatedDisplay);
        SendToDisplayButtons();
        if(firstButton == null)
        {
            GameManager.gm.dungeonPlayer.eventSystem.SetSelectedGameObject(sideButtonSentFrom);
        }
    }

}
