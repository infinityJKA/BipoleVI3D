using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DungeonUI : MonoBehaviour
{
    
    public TMP_Text popupText, dialogueText, dialogueText2, facingText,bpText;
    public Image dialoguePortrait;
    public GameObject popupTextParent, dialogueBox, dialogueTriangle, dialogueChoicesParent;
    public DialogueChoiceButton dialogueChoiceButtonPrefab;
    public DungeonPartyMemberUI[] partyMemberUIs;
    public TMP_Text dateText, dayText;
    public Image moonSprite, eyeSprite;
    public Sprite newMoon, waxingCrescent, firstQuarter, waxingGibbous, fullMoon, waningGibbous, thirdQuarter, waningCrescent;
    public Sprite[] eyeSprites;
    public CombatUI combat;
    public ShopMenu shopUI;
    public GameObject notificationSpawner;
    public PopupText notificationPrefab;
    public void PopupText(String s)
    {
        popupTextParent.SetActive(true);
        popupText.text = s;
        Debug.Log("Popup text: " + s);
    }

    void Awake()
    {
        shopUI.gameObject.SetActive(false);
        dialogueBox.SetActive(false);
        
    }

    public void GenerateNotification(string text)
    {
        PopupText n = Instantiate(notificationPrefab, notificationSpawner.transform);
        n.textObject.text = text;
    }

}
