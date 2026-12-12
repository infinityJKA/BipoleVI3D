using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum SceneMode
{
    Dungeon,
    Town
}

public class DungeonManager : MonoBehaviour
{
    GameManager gm;
    public SceneMode sceneMode; 
    public String dungeonName; // name of the dungeon that is displayed to the player
    public String dungeonID; // used for load/saving data, including the ids of tiles
    public String dungeonTheme, dungeonBattleTheme;
    public float dungeonThemeVolume, dungeonBattleThemeVolume;
    public int minimumStepsUntilEyeChange; // minimum of how many steps it will take for the eye to change phases (used for random encounters)
    public List<EncounterObject> encounters;

    public List<ShopDatabaseEntry> areaShops;

    public Dictionary<Vector2, Tile> tiles = new Dictionary<Vector2, Tile>();

    public int lowestX,highestX,lowestY,highestY = 0;
    public GameObject minimapParent, minimapCamera;
    [SerializeField] MinimapTile minimapTilePrefab;


    [Header("Economics")]
    public float LocalEconomicValue = 1f;
    public float PlayerEconomicInfluence = 1f;
    public float TownReptuation = 400f;
    public float TownBaseIncomeTax = 2;

    void Start()
    {
        gm = GameManager.gm;

        if (sceneMode == SceneMode.Town)
        {

        }
        else if (sceneMode == SceneMode.Dungeon)
        {

            foreach (Transform child in transform)
            {
                // adds tile to tile dictonary
                Tile t = child.GetComponent<Tile>();
                tiles.Add(new Vector2(t.x, t.y), t);
                //Debug.Log("Added tile "+t.x+","+t.y+" to tiles dictionary");
                t.dm = this;

                // sets tileID
                t.objectID = dungeonID + "_TILE_" + t.x + "," + t.y;

                // updates highest/lowest xy values
                if (t.x < lowestX) { lowestX = t.x; }
                else if (t.x > highestX) { highestX = t.x; }
                if (t.y < lowestY) { lowestY = t.y; }
                else if (t.y > highestY) { highestY = t.y; }

                // creates minimap tile
                MinimapTile mmT = Instantiate(minimapTilePrefab, new Vector3(minimapParent.transform.position.x + t.x, minimapParent.transform.position.y + t.y), minimapParent.transform.rotation, minimapParent.transform);
                mmT.worldPosition = mmT.transform.position;
                t.minimapTile = mmT;
                t.UpdateMiniMapSprite();
            }

            if (gm.isLoadingSave)
            {
                Debug.Log("gm.isLoadingSave == true, loading dungeon data from slot " + gm.loadSaveNum);
                gm.LoadDungeon(gm.loadSaveNum);
            }
            //else if(gm.isSentFromOtherScene)
            //{
            //    Debug.Log("not loading save but sent from another scene...");
            //    gm.LoadDungeon(-1);
            //}
            else
            {
                Debug.Log("Scene is being loaded and is NOT loading from a save and is NOT sent from another scene");
            }

            gm.audioManager.PlayMusic(dungeonTheme, dungeonThemeVolume);
        }
    }


    public float MultFromReputation()
    {
        if (TownReptuation >= 1250) // FORSAKEN
        {
            return 0.33f;
        }
        else if (TownReptuation > 750) // DANGEROUS
        {
            return 0.5f;
        }
        else if (TownReptuation >= 550) // SHADY
        {
            return 0.75f;
        }
        else if (TownReptuation >= 250) // NEUTRAL
        {
            return 1f;
        }
        else if (TownReptuation >= 150) // SAFE
        {
            return 1.25f;
        }
        else // TRANQUIL
        {
            return 1.5f;
        }


    }

    public Tile GetTile(int x, int y){
        //Debug.Log("Trying to get tile "+x+","+y);
        try{
            Tile t = tiles[new Vector2(x,y)];
            return t;
        }
        catch{
            return null;
        }
        
    }

    public void MoveMinimapCamera(float x, float y){
        minimapCamera.transform.position = new Vector3(x,y,-11);
    }

    public float EconomicMult()
    {
        return (LocalEconomicValue + (PlayerEconomicInfluence * 0.7f) + (MultFromReputation() * 0.9f)) / 2.6f; 
    }

    public int CalculatePrice(int basePrice, bool isBuying)
    {
        float m;
        if (isBuying) m = gm.currentShop.buyMultiplier;
        else m = gm.currentShop.sellMultiplier;

        return Mathf.RoundToInt(basePrice * EconomicMult() * m);
    }

    public float CalculateIncomeTax()
    {
        Debug.Log("tax = TownBaseIncomeTax (" + TownBaseIncomeTax + ") * Economic Mult (" + EconomicMult() + ") = " + (TownBaseIncomeTax * EconomicMult()));
        return Mathf.Round(TownBaseIncomeTax *EconomicMult() );
    }


}
