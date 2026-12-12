using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	public static GameManager gm;
	public AudioManager audioManager;
	public PlayerController dungeonPlayer;
	public List<PartyMember> partyMembers;
	public PartyMember[] partyBattlers;
	public List<PartyMember> partyMembersInit;
	public inventoryObject inventory, inventoryPrefab;

	[Header("Calendar")]
	public int day;
	public int month, year, dayofWeek, stepsSinceDayChange;
	public MoonPhase moonPhase;
	public int daysSinceMoonChange;
	public int eyePhase, stepsSinceEyeChange;

	[Header("Combat")]
	public List<DungeonDialogue> battleStartDialogue;
	public List<DungeonDialogue> partyMemberDiedDialogue, battleCompleteDialogue, gameOverDialogue;
	public int BP, enemyBP;
	public bool usingUlt, performedUltTrigger;

	[Header("Databases")]
	public List<ItemObject> allItems;
	public List<Sprite> allDialoguePortraits;
	public List<Sprite> allCommandSprites;
	public List<PartyMember> allPartyMembers;
	public List<Sprite> allMinimapSprites;
	public Rotate2dSprite tileChildPrefab;

	[Header("Default Currency References")]
	//public MoneyObject sohl;
	//public MoneyObject duone, triomey, die, daze, four, subquinatious, quinatian, extraquinatious, byg;
	public List<MoneyObject> bieaceDenominations;

	[Header("Automatic, don't edit")]
	public bool isLoadingSave;
	public int loadSaveNum;
	public bool isSentFromOtherScene;
	public int startCordX, startCordY;
	public String facingOnLoad;
	public ShopData currentShop;
	public ShopDatabaseEntry currentShopMeta;

    [Header("Combat (automatic don't edit)")]
	public List<PartyMember> enemies; // the enemies you are currently fighting
	public PartyMember currentBattler; // whoever's turn it is
	public EquipmentAction currentAction; // the currently selected action
	public PartyMember currentTarget; // the target of the current single-target action
	public int currentBodyPartIndex; // the target's body part that is being targeted, null if no specific target
	public List<ItemObject> itemsDropped; // what items to recieve at the end of the battle
	public float[] currentHitrates; // hitrates for the current target (normal, body, critical)
	public int expEarned; // how much exp to earn at the end of battle
	public GameObject currentAttackAnim; // will despawn when finished
	public bool inCombat;
	public InventorySlot itemToUse;

	void Awake()
	{
		if (gm != null){
			Destroy(this);
			return;
		}
		else{
			gm = this;
			DontDestroyOnLoad(this);
		}

		

		day = 1;
		month = 1;
		year = 1;
		dayofWeek = 1;

		


		// scriptable objects save values onto the object itself so I have to create clones
		for (int p = 0; p < partyMembersInit.Count; p++)
		{
			var memberClone = Instantiate(partyMembersInit[p]);
			partyMembers.Add(memberClone);
		}
		partyBattlers[0] = partyMembers[0];

		var invenotryClone = Instantiate(inventoryPrefab);
		inventory = invenotryClone;

		// generate some random money
		List<MoneyObject> moneyToAdd = GenerateMoney(1500, "Bieace");
		foreach(MoneyObject m in moneyToAdd)
		{
			inventory.money.Add(m);
		}


        try
        {
			Debug.Log("Resetting temp data");

			SaveData empty = new SaveData();			
			string json = JsonUtility.ToJson(empty, true);
			string path = Application.persistentDataPath + "/save" + "-1" + ".json";
			System.IO.File.WriteAllText(path, json);

		}        
		catch (Exception e)
		{
			Debug.Log("No temp data to reset");
		}

	}

	public void Save(int num)
	{

		SaveData data = new SaveData();
		data.currentSceneName = SceneManager.GetActiveScene().name;

		// CARRY OVER PREVIOUS DUNGEON DATA
		try
		{
			string tempJsonData = System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + "-1" + ".json");
			SaveData tempData = JsonUtility.FromJson<SaveData>(tempJsonData);

			data.dungeons = tempData.dungeons;
		}        
		catch (Exception e)
		{
			Debug.Log("No temp save data to load previous dungeon data from");
		}


		// SAVE PARTY MEMBERS
		foreach(PartyMember pm in partyMembers)
		{
			data.SavePartyMemberData(pm);
		}

		data.partyBattlers = new string[partyBattlers.Length];
		//SAVE CURRENT BATTLERS
		for(int i =0; i < partyBattlers.Length; i++)
		{
			if(partyBattlers[i] != null) data.partyBattlers[i] = partyBattlers[i].partyMemberInternalID;
		}

		// SAVE CALENDAR
		data.day = day;
		data.month = month;
		data.year = year;
		data.dayofWeek = dayofWeek;
		data.moonPhase = moonPhase;
		data.eyePhase = eyePhase;
		data.stepsSinceEyeChange = stepsSinceEyeChange;
		data.stepsSinceDayChange = stepsSinceDayChange;
		data.daysSinceMoonChange = daysSinceMoonChange;

		// SAVE INVENTORY

		data.SaveInventory(inventory);

		// SAVE DUNGEON

		DungeonSaveData dungeonSaveData = new DungeonSaveData();
		dungeonSaveData.dungeonSceneName = SceneManager.GetActiveScene().name;

		data.currentDungeon = new CurrentDungeon();
		data.currentDungeon.dungeonSceneName = SceneManager.GetActiveScene().name;
		data.currentDungeon.playerPosition = dungeonPlayer.transform.position;
		//data.currentDungeon.playerRotation = dungeonPlayer.transform.eulerAngles;
		data.currentDungeon.playerFacing = dungeonPlayer.playerFacing;
		data.currentDungeon.playerX = dungeonPlayer.playerX;
		data.currentDungeon.playerY = dungeonPlayer.playerY;

		// SAVE TILE IN DUNGEON

        dungeonSaveData.tileData = new List<TileSaveData>();

        foreach (Transform tr in dungeonPlayer.dm.transform)
		{
			Tile original = tr.GetComponent<Tile>();
			TileSaveData t = new TileSaveData();
			t.x = original.x;
			t.y = original.y;
			t.playerHasDiscovered = original.playerHasDiscovered;
			t.objectID = original.objectID;

			t.mapIcon = original.mapIcon;
			t.objectDisableOnWalk = original.objectDisableOnWalk;
			if(original.minimapSprite != null)
			{
				t.minimapSpriteName = original.minimapSprite.name;
			}
			t.minimapBg = original.minimapBg;

			t.walkable = original.walkable;
			t.eventOnWalk = original.eventOnWalk;
			t.interactType = original.interactType;
			t.dialogue = original.dialogue;
			if(t.dialogue.Count > 0)
			{
				foreach(DungeonDialogue d in t.dialogue)
				{
					if (d.portrait != null)
					{
						d.spriteName = d.portrait.name;

                        d.portrait = null;
					}
                    if (d.commandSprite != null)
                    {
                        d.commandSpriteName = d.commandSprite.name;

                        d.commandSprite = null;
                    }
                }  
			}

			t.hasChild = false;
            foreach(Transform child in tr.transform)
            {
                if (child.GetComponent<Rotate2dSprite>())
                {
                    t.childSpriteName = child.GetComponent<SpriteRenderer>().sprite.name;
					t.hasChild = true;
                }
            }


			t.noEncounter = original.noEncounter;

			dungeonSaveData.tileData.Add(t);   
		}

		bool contains = false;
		String n = dungeonSaveData.dungeonSceneName;
		int dungeonIndex = -99;

		// CHECK IF DUNGEON IS IN SAVE DATA

		Debug.Log("data.dungeon.Count "+data.dungeons.Count);

        if (data.dungeons == null || data.dungeons.Count == 0)
        {
            Debug.Log("Save data DOES NOT contain dungeon " + n + " BECAUSE it has not saved any dungeons");
			contains = false;
        }

        foreach (DungeonSaveData d in data.dungeons)
        {
            Debug.Log("checking if " + d.dungeonSceneName + " is " + n);
            if (d.dungeonSceneName == n)
            {
                Debug.Log("Save data contains dungeon " + n);

				dungeonIndex = data.dungeons.IndexOf(d);

                contains = true;
            }
        }

        if (contains == true)
		{
			Debug.Log("Dungeon is at save data dungeon index " + dungeonIndex+", saving...");
			data.dungeons[dungeonIndex] = dungeonSaveData;
		}
		else
		{
            Debug.Log("Save data DOES NOT contain dungeon " + n);

            if (data.dungeons == null)
			{
				Debug.Log("Creating new dungeon list in save data");
				data.dungeons = new List<DungeonSaveData>();
			}
			Debug.Log("Appending new dungeon data to list");
			data.dungeons.Add(dungeonSaveData);
		}

		string json = JsonUtility.ToJson(data, true);
		string path = Application.persistentDataPath + "/save" + num + ".json";
		System.IO.File.WriteAllText(path, json);

		Debug.Log("Game saved to " + path);

		dungeonPlayer.ui.GenerateNotification("Saved game to slot " + num);

	}

	public void LoadSaveData(int num)
	{
		Debug.Log("Loading save data from "+Application.persistentDataPath + "/save" + num + ".json");
		
        string jsonData = System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + num + ".json");
        SaveData data = JsonUtility.FromJson<SaveData>(jsonData);
		
		// LOAD CALENDAR
		day = data.day;
		month = data.month;
		year = data.year;
		dayofWeek = data.dayofWeek;
		moonPhase = data.moonPhase;
		eyePhase = data.eyePhase;
		stepsSinceEyeChange = data.stepsSinceEyeChange;
		stepsSinceDayChange = data.stepsSinceDayChange;
		daysSinceMoonChange = data.daysSinceMoonChange;

		// MAKE CURRENT BATTLERS NULL BEFORE LOADING PARTY MEMBERS
		for(int i = 0; i < partyBattlers.Length; i++)
		{
			partyBattlers[i] = null;
		}

		// LOAD PARTY MEMBERS

		gm.partyMembers = new List<PartyMember>();

		foreach (PartyMemberSaveData sd in data.party)
		{
			PartyMember pm;
			bool foundID = false;
			foreach (PartyMember m in allPartyMembers)
			{
				if (m.partyMemberInternalID == sd.partyMemberInternalID)
				{
					foundID = true;
					Debug.Log("Found matching party member with ID " + sd.partyMemberInternalID);

					pm = Instantiate(m);

                    pm.ATK = sd.ATK;
					pm.INT = sd.INT;
					pm.DEF = sd.DEF;
					pm.RES = sd.RES;
					pm.AGL = sd.AGL;
					pm.ACR = sd.ACR;
					pm.SPD = sd.SPD;	
					pm.LCK = sd.LCK;
					pm.EDR = sd.EDR;
					pm.maxHP = sd.maxHP;
					pm.currentHP = sd.currentHP;
					pm.maxMP = sd.maxMP;
					pm.currentMP = sd.currentMP;
					pm.EXP = sd.EXP;
					pm.LV = sd.LV;

					pm.currentlyEquipped = new ItemObject[4];
					for (int i = 0; i < 4; i++)
					{
						pm.currentlyEquipped[i] = GetItemByID(sd.currentlyEquipped[i]);
					}
					
					partyMembers.Add(pm);

					// check if pm is a current battler and add if so
					int battlerPosition = data.FindInBattlers(pm.partyMemberInternalID);
					if(battlerPosition != -1)
					{
						partyBattlers[battlerPosition] = pm;
					}

                }
			}
			if(foundID == false)
			{
				Debug.Log("No matching party member found for ID " + sd.partyMemberInternalID);
			}
		}

		// LOAD INVENTORY
		inventory.Container.Clear();
		foreach (InventorySlotSaveData sd in data.inventory)
		{
			InventorySlot s = new InventorySlot(GetItemByID(sd.itemID), sd.amount);
			inventory.Container.Add(s);
		}

		// OVERRIDE TEMP DATA
		try
		{
			Debug.Log("Overriding temp data");
		
			string tempJson = JsonUtility.ToJson(data, true);
			string path = Application.persistentDataPath + "/save" + "-1" + ".json";
			System.IO.File.WriteAllText(path, tempJson);

		}        
		catch (Exception e)
		{
			Debug.Log("No temp data to override...");

		}

		dungeonPlayer.ui.GenerateNotification("Loaded save slot " + num);

    }

	public void LoadDungeon(int num)
	{
		Debug.Log("LoadDungeon()");

        gm.isLoadingSave = false;

        if (gm.isSentFromOtherScene == true)
		{
            eyePhase = 1;
            stepsSinceEyeChange = 0;
        }

        bool foundDungeonData = false;

        dungeonPlayer = FindObjectOfType<PlayerController>();

		string jsonData;

        try
		{
			jsonData = System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + num + ".json");
		}        
		catch (Exception e)
		{
			Debug.Log("SAVE DATA DOES NOT HAVE DATA FOR DUNGEON...");
            if (isSentFromOtherScene == true)
            {
				Debug.Log("isSentFromOtherScene == true");
				eyePhase = 1;
				stepsSinceEyeChange = 0;

                dungeonPlayer.playerX = startCordX;
                dungeonPlayer.playerY = startCordY;
                dungeonPlayer.transform.position = new Vector3(startCordX * 10, 0, startCordY * 10);
                isSentFromOtherScene = false;
            }
            return;
		}

		Debug.Log("Sava data slot " + num + " exists)");

        SaveData data = JsonUtility.FromJson<SaveData>(jsonData);
		

		DungeonSaveData sd;
		foreach(DungeonSaveData d in data.dungeons)
		{
			if(d.dungeonSceneName == SceneManager.GetActiveScene().name)
			{
				foundDungeonData = true;
				sd = d;
				Debug.Log("Found data for dungeon, "+d.dungeonSceneName + " == " + SceneManager.GetActiveScene().name);

				dungeonPlayer = FindObjectOfType<PlayerController>();

				if (isSentFromOtherScene == false)
				{
					Debug.Log("isSentFromOtherScene == false, loading player position from save data");
					dungeonPlayer.transform.position = data.currentDungeon.playerPosition;
					//dungeonPlayer.targetRotation = data.currentDungeon.playerRotatio
					dungeonPlayer.playerFacing = data.currentDungeon.playerFacing;
					dungeonPlayer.targetRotation = GetRotationFromFacing(data.currentDungeon.playerFacing);
						


                    dungeonPlayer.playerX = data.currentDungeon.playerX;
					dungeonPlayer.playerY = data.currentDungeon.playerY;
				}
				else
				{
					SentFromOtherSceneFunctions();
                }
				
				dungeonPlayer.currentTile = dungeonPlayer.dm.GetTile(dungeonPlayer.playerX, dungeonPlayer.playerY);
				
				dungeonPlayer.targetGridPos = Vector3Int.RoundToInt(dungeonPlayer.transform.position);

				foreach (TileSaveData t in sd.tileData)
				{
					foreach (Transform tr in dungeonPlayer.dm.transform)
					{
						Tile original = tr.GetComponent<Tile>();
						if (original.objectID == t.objectID)
						{
							original.playerHasDiscovered = t.playerHasDiscovered;
							original.mapIcon = t.mapIcon;
							original.objectDisableOnWalk = t.objectDisableOnWalk;
							//original.minimapTile = t.minimapTile;
							if(t.minimapSpriteName != null){
								foreach (Sprite s in allMinimapSprites)
								{
									if (s.name == t.minimapSpriteName)
									{
										original.minimapSprite = s;
										original.minimapTile.spriteRenderer.sprite = s;
									}
								}
							}
							original.minimapBg = t.minimapBg;
							original.walkable = t.walkable;
							original.eventOnWalk = t.eventOnWalk;
							original.interactType = t.interactType;
							original.dialogue = t.dialogue;
							if (original.dialogue.Count > 0)
							{
								foreach (DungeonDialogue di in original.dialogue)
								{
									if (di.spriteName != "")
									{
										foreach (Sprite s in allDialoguePortraits)
										{
											if (s.name == di.spriteName)
											{
												di.portrait = s;
											}
										}
									}
                                    if (di.commandSpriteName != "")
                                    {
                                        foreach (Sprite s in allCommandSprites)
                                        {
                                            if (s.name == di.commandSpriteName)
                                            {
                                                di.commandSprite = s;
                                            }
                                        }
                                    }
                                }
							}
							original.noEncounter = t.noEncounter;
							if (original.playerHasDiscovered)
							{
								original.minimapTile.gameObject.SetActive(true);
							}

							
							bool foundChild = false;
							foreach(Transform child in original.transform)
							{
								if (child.GetComponent<Rotate2dSprite>())
								{
									Debug.Log("Found child object "+child.name+" for tile "+original.name);
									foundChild = true;
									if (t.hasChild)
									{
										foreach (Sprite s in allCommandSprites)
                                        {
                                            if (s.name == t.childSpriteName) 
                                            {
                                                child.GetComponent<SpriteRenderer>().sprite = s;
                                            }
                                        }
										
									}
									else
									{
										Debug.Log("destroying child object "+child.name);
										Destroy(child.gameObject);
									}
									
								}
							}
						
							if(t.hasChild == true && foundChild == false)
							{
								Debug.Log("Instantiating child object for tile "+original.name);
								Rotate2dSprite obj = Instantiate(tileChildPrefab, original.transform);
								foreach (Sprite s in allCommandSprites)
								{
									if (s.name == t.childSpriteName)
									{
										obj.GetComponent<SpriteRenderer>().sprite = s;
									}
								}
							}

						}
					}
				}

				// generate minimap walls are loading all the tiles
				foreach(Transform tr in dungeonPlayer.dm.transform)
				{
					Tile t = tr.GetComponent<Tile>();
					if (t.playerHasDiscovered)
					{
						t.MinimapWalls();
					}
				}

				dungeonPlayer.currentTile.EnterTile(dungeonPlayer.PlayerMapSprite());
				dungeonPlayer.UpdatePopupText();
            }
			else
			{
                //Debug.Log("Dungeon data name doesn't match, " + d.dungeonSceneName + " != " + SceneManager.GetActiveScene().name);
            }
		}

		if(foundDungeonData == false)
		{
			Debug.Log("No data found for this dungeon in save");
			if (isSentFromOtherScene == true)
			{
				Debug.Log("First time in dungeon and isSentFromOtherScene");

				SentFromOtherSceneFunctions();

                dungeonPlayer.currentTile = dungeonPlayer.dm.GetTile(dungeonPlayer.playerX, dungeonPlayer.playerY);

                dungeonPlayer.targetGridPos = Vector3Int.RoundToInt(dungeonPlayer.transform.position);

                foreach (Transform tr in dungeonPlayer.dm.transform)
                {
                    Tile t = tr.GetComponent<Tile>();
                    if (t.playerHasDiscovered)
                    {
                        t.MinimapWalls();
                    }
                }

                dungeonPlayer.currentTile.EnterTile(dungeonPlayer.PlayerMapSprite());
                dungeonPlayer.UpdatePopupText();
            }

        }

    }

	private void SentFromOtherSceneFunctions()
	{
        Debug.Log("isSentFromOtherScene == true, setting player to " + startCordX + "," + startCordY);



        dungeonPlayer.playerX = startCordX;
        dungeonPlayer.playerY = startCordY;
        dungeonPlayer.transform.position = new Vector3(startCordX * 10, 0, startCordY * 10);

        Debug.Log("facingOnLoad == " + facingOnLoad);
        if (facingOnLoad == "NORTH")
        {
            dungeonPlayer.playerFacing = PlayerFacing.North;
        }
        else if (facingOnLoad == "SOUTH")
        {
            dungeonPlayer.playerFacing = PlayerFacing.South;
        }
        else if (facingOnLoad == "EAST")
        {
            dungeonPlayer.playerFacing = PlayerFacing.East;
        }
        else if (facingOnLoad == "WEST")
        {
            dungeonPlayer.playerFacing = PlayerFacing.West;
        }
        else
        {
            throw new System.Exception("Loading dungeon from other scene but not given a valid facing (put it in dialogueJP of the dialogue command)");
        }

        facingOnLoad = "";

        Vector3 toFace = GetRotationFromFacing(dungeonPlayer.playerFacing);
        Debug.Log("Going to set targetRotation to " + toFace.y);

        dungeonPlayer.targetRotation = toFace;

        isSentFromOtherScene = false;
    }

    public void Load(int num)
    {
		Debug.Log("Loading from save slot " + num);

		LoadSaveData(num); // loads inventory and party data

		isLoadingSave = true; // dungeon save data will be loaded on load
		loadSaveNum = num;
		//SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

		SaveData data = JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + num + ".json"));
		SceneManager.LoadScene(data.currentSceneName);

        if (num != -1)
        {
            SaveData loaded = JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + num + ".json"));
            SaveData temp = JsonUtility.FromJson<SaveData>(System.IO.File.ReadAllText(Application.persistentDataPath + "/save" + -1 + ".json"));
            temp = loaded;
        }


        //SceneManager.LoadSceneAsync(data.savedScene);
    }

	public List<MoneyObject> GenerateMoney(int amount, string region)
	{

		Debug.Log("GenerateMoney(" + amount + ", " + region + ")");

		List<MoneyObject> generated = new List<MoneyObject>();

		if (amount <= 0) { return null; }

		List<MoneyObject> denominations = bieaceDenominations;

		if (region == "not biece")
		{
			// change denomination list
		}

		int left = amount;

		while(left > 0)
		{
            int index = UnityEngine.Random.Range(0, denominations.Count);

			int maxYear = 900;

			if (denominations[index].value <= left)
			{
				//var toAdd = Instantiate( denominations[index] );

				MoneyObject toAdd = new MoneyObject();
				toAdd.itemName = denominations[index].itemName;
                toAdd.currencyType = denominations[index].currencyType;
                toAdd.itemDescription = denominations[index].itemDescription;
                toAdd.value = denominations[index].value;


                toAdd.mintYear = UnityEngine.Random.Range(0, maxYear);
				toAdd.itemName = toAdd.itemName + " (" + toAdd.mintYear + " RT)";
				toAdd.condition = UnityEngine.Random.Range(0f, 100f);

				generated.Add(toAdd);
				left -= toAdd.value;

				Debug.Log("Generated " + toAdd.itemName);
			}

        }


		return generated;
	}

	public void GenerateAndAddMoney(int amount, string region)
	{
		//amount = Math.Abs(amount);

		Debug.Log("GenerateAndAddMoney(" + amount + ", " + region + ")");

		List<MoneyObject> moneyToAdd = GenerateMoney(amount, region);

		foreach(MoneyObject m in moneyToAdd)
		{
			inventory.money.Add(m);
		}
	}

	public MoneyObject GenerateCheck(int value, CurrencyType currencyType, String from)
	{
		Debug.Log("GenerateCheck(" + value + ", " + currencyType + ", " + from + ")");

		MoneyObject toAdd = new MoneyObject();
		toAdd.itemName = "Check from "+from;
		toAdd.itemDescription = "A check for "+value+" "+currencyType.ToString()+" from "+from+".";
		toAdd.value = value;
		toAdd.mintYear = 0;
		toAdd.condition = 80f;
		toAdd.moneyType = MoneyType.Check;
		Debug.Log("Generated " + toAdd.itemName);

		return toAdd;
	}

	public int GetTotalMoney(CurrencyType currencyType, bool excludeFavorited)
	{
		int total = 0;
		foreach (MoneyObject m in inventory.money)
		{
			if (m.moneyType == MoneyType.Coin && m.currencyType == currencyType)
			{
				if (excludeFavorited)
				{
					if (m.favorited == false)
					{
						total += m.value;
					}
				}
				else
				{
					total += m.value;
				}
			}
		}

		return total;
	}

	public void SetCurrentShop(string id)
	{
		foreach (ShopDatabaseEntry db in dungeonPlayer.dm.areaShops)
		{
			if (db.shopID == id)
			{
				currentShopMeta = db;
				currentShop = db.shopData;
				return;
			}
		}
		Debug.Log("Error: Shop with ID \"" + id + "\" not found in database (GameManager).");
	}

	public ItemObject GetItemByID(string id)
	{
		foreach (ItemObject item in allItems)
		{
			if (item.saveId.Equals(id))
			{
				return item;
			}
		}

		Debug.Log("Error: Item with ID \"" + id + "\" not found in database (GameManager).");
		return null;
	}

	public Vector3 GetRotationFromFacing(PlayerFacing f)
	{
		if(f == PlayerFacing.North)
		{
			return new Vector3(0, 0, 0);
		}
		else if (f == PlayerFacing.East)
		{
            return new Vector3(0, 90, 0);
        }
        else if (f == PlayerFacing.West)
        {
            return new Vector3(0, 270, 0);
        }
        else // South
        {
            return new Vector3(0, 180, 0);
        }
    }

	public void FixFacing()
	{
		dungeonPlayer.targetRotation = GetRotationFromFacing(dungeonPlayer.playerFacing);
		dungeonPlayer.UpdateFacingText();
    }

    public void PartySwap(int a, int b)
	{

		PartyMember temp = partyMembers[a];

		Debug.Log("a is " + a);
		Debug.Log("b is " + b);



		partyMembers[a] = partyMembers[b];
		partyMembers[b] = temp;
	}

	public float[] CalculateHitRate()
	{
		int targetLCK = currentTarget.CalculateStat("LCK");
		Debug.Log("targetLCK " + targetLCK);
		int userLCK = currentBattler.CalculateStat("LCK");
		Debug.Log("userLCK: " + userLCK);
		int targetAGL = currentTarget.CalculateStat("AGL");

		float hitting = currentBattler.CalculateStat("ACR") * ((100 + currentAction.HIT) / 100f);
		Debug.Log("ACR*(Hit/100) = " + hitting);
		float dodge = targetAGL + (targetLCK * 0.25f);
		Debug.Log("targetAGL+(Lck*0.25) = " + dodge);

		float hitrateNormal = hitting * 2f / (hitting + dodge);
		Debug.Log("hitrate normal " + hitrateNormal);

		dodge = targetAGL + (targetLCK * 0.5f);
		float hitrateBody = hitting * 1.5f / (hitting + dodge);
		Debug.Log("hitrate body " + hitrateBody);

		float criticalChance = 1f * userLCK / (userLCK + (targetLCK * 9));
		Debug.Log("crit chance " + criticalChance);

		float[] result = new float[3];
		result[0] = hitrateNormal;
		result[1] = hitrateBody;
		result[2] = criticalChance;

		return result;
	}

	public bool PartyAlive()
	{
		bool isAlive = false;
		for (int i = 0; i < 4; i++)
		{
			if (partyBattlers[i] != null)
			{
				if (partyBattlers[i].currentHP > 0)
				{
					isAlive = true;
				}
			}
		}

		return isAlive;
	}

	private void OnApplicationQuit()
	{
		//inventory.Container.Clear();
	}


	public bool CanAffordAction(EquipmentAction action, PartyMember user)
	{
		if (action.costHP > 0)
		{
			if (action.setCost)
			{
				if (user.currentHP - action.costHP <= 0)
				{
					return false;
				}
			}
			else
			{
				if (user.currentHP - ((float)user.maxHP) * (action.costHP / 100f) <= 0)
				{
					return false;
				}
			}
		}
		else if (action.costMP > 0)
		{
			if (action.setCost)
			{
				if (user.currentMP - action.costMP < 0)
				{
					return false;
				}
			}
			else
			{
				if (user.currentMP - ((float)user.maxMP) * (action.costMP / 100f) < 0)
				{
					return false;
				}
			}
		}

		if (usingUlt)
		{
			if (action.isUlt)
			{
				if (user.isEnemy == false)
				{
					if (BP < action.costBP)
					{
						Debug.Log("BP ("+BP+") < action cost ("+action.costBP+")");
						return false;
					}
				}
				else
				{
                    if (enemyBP < action.costBP)
                    {
                        return false;
                    }
                }
			}
			else
			{
                if (user.isEnemy == false)
                {
                    if (BP < 15)
                    {
                        Debug.Log("BP (" + BP + ") < action cost (15)");
                        return false;
                    }
                }
                else
                {
                    if (enemyBP < 15)
                    {
                        return false;
                    }
                }
            }
		}

		return true;
	}

	public void PayAction(EquipmentAction action, PartyMember user)
	{
		if (action.costHP > 0)
		{
			if (action.setCost)
			{
				user.currentHP -= action.costHP;
			}
			else
			{
				user.currentHP -= (int)(((float)user.maxHP) * (action.costHP / 100f));
			}
            Debug.Log("Paid HP");
        }
		else if (action.costMP > 0)
		{
			if (action.setCost)
			{
				user.currentMP -= action.costMP;
			}
			else
			{
				user.currentMP -= (int)(((float)user.maxMP) * (action.costMP / 100f));
			}
			Debug.Log("Paid MP");
		}

        if (usingUlt)
        {
            if (action.isUlt)
            {
                if (user.isEnemy == false)
                {
					BP -= action.costBP;
                }
                else
                {
                    enemyBP -= action.costBP;
                }
            }
            else
            {
                if (user.isEnemy == false)
                {
                    BP -= 15;
                }
                else
                {
                    enemyBP -= 15;
                }
            }
        }

    }
}

[Serializable]
public enum MoonPhase {
	NewMoon,WaxingCrescent,FirstQuarter,WaxingGibbous,
	FullMoon,WaningGibbous,ThirdQuarter,WaningCrescent
}