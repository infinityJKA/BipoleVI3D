using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShopMenuPaySideButton : MonoBehaviour, ISelectHandler
{
    [SerializeField] private ShopMenuPay shopMenuPay;
    public void OnSelect(BaseEventData eventData)
    {
        GameManager.gm.dungeonPlayer.buttonSelectOnDecline = shopMenuPay.cancelButton.gameObject;
    }
}
