using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopMenuPay : MonoBehaviour
{
    [SerializeField] private TMP_Text selectedText;
    [SerializeField] private GameObject parentSpawnUnder;
    private Button firstButton, previousButton;
    public ShopMenu shopMenu;
    public ScrollSnapTo scrollSnapTo;

    public int amountSelected, amountNeeded;
    [SerializeField] CoinInShopButton prefab;

    public List<MoneyObject> selectedCoins;

    void Start()
    {
        selectedCoins = new List<MoneyObject>();
        amountSelected = 0;
        GenerateCoins(true);
    }

    public void UpdateSelectedText()
    {
        selectedText.text = "Selected:\n" + amountSelected + "/" + amountNeeded;
    }

    public void GenerateCoins(bool isFirstTime)
    {
        MoneyType mtype = MoneyType.Coin;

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
            if (inv.money[i].moneyType == mtype)
            {
                if(isFirstTime) // reset selection state if initializing
                {
                    inv.money[i].selected = false;
                }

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



}
