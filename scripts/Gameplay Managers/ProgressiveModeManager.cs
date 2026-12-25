using UnityEngine;
using Cinemachine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Game mode 1 is one in which you advance through levels, each one being a ScriptableObject, which are organized in this script.
/// This gamemode is called also as principal gamemode
/// </summary>
public class ProgressiveModeManager : GameplayManager
{
    [Header("preferences in scene")]
    [SerializeField] private CinemachineConfiner2D confinerScript;

    //[Header("Player progress preferences in scene")]
    //public Image TiletrailChecksHUD;
    /*public List<GameObject> TiletrailChecks
    {
        get
        {
            int childCount = TiletrailChecksHUD.transform.childCount;
            ChecksReference.Clear();
            for (int i = 0; i < childCount; i++)
            {
                ChecksReference.Add(TiletrailChecksHUD.transform.GetChild(i).gameObject);
            }
            return ChecksReference;
        }
    }*/

    [Header("Related To PreferencesSystem")]
    public static LevelSO currentLevel;// a Scriptable Object that can be changed in any moment(i think)

    // private and backup
    private GameObject generalInstance;
    [SerializeField] private Image ProgressMenu;
    private List<GameObject> ChecksReference;

    public override void StartGameplay()
    {
        ChangeTiletrail(currentLevel.TiletrailsList[currentLevel.TiletrailNumberForArray]);
        //TiletrailChecksHUD.gameObject.SetActive(true);
        //TiletrailChecksHUD.color = currentLevel.LevelThemeColor;    

        this.enabled = true;
    }

    // Override functions inherited by Gameplay Manager
    public override void OnPlayerWin()
    {
        currentLevel.PayerWinTiletrail();
        /*  active check in  with the variable TiletrailNumber
        //trailNumber = DataBase.tileTrails[trailCounter].GetComponentInChildren<TiletrailFlags>().tiletrailNumber;
        TiletrailChecks[currentTletrail].SetActive(true);
        // manage trail counter
        trailCounter++;
        if (levelCounter != levelHistory)
        {
            ChangeCounterValue();
        }
        // determinate level value
        if (trailCounter % NumberOfTiletrailsInLevel == 0)
        {
            levelCounter = trailCounter / NumberOfTiletrailsInLevel;
            //DataBase.changeLevel(levelCounter);
        }*/
    }
    public override void OnPlayerLose()
    {

    }
    public override void Pause(bool pause)
    {
        
    }
    public override void OnPlayerExitGameplay()
    {
        //TiletrailChecksHUD.gameObject.SetActive(false);
    }
    void ChangeTiletrail(GameObject ObjectToInstantiate)
    {
        //Debug.Log("Se llamó la función para instanciar una nueva tiletrail");
        // Instantiate new
        try
        {
            Destroy(generalInstance);
            generalInstance = null;
            generalInstance = Instantiate(ObjectToInstantiate, ObjectToInstantiate.transform.position, Quaternion.identity);
        }
        catch (UnassignedReferenceException)
        {
            Debug.Log("no hay tiletrail a la que ir");
            return;
        }

        // Change Starting point
        playerScript.startingPoint = generalInstance.transform.GetChild(0).transform;

        // change confiner
        PolygonCollider2D confiner = generalInstance.GetComponentInChildren<PolygonCollider2D>();
        confinerScript.m_BoundingShape2D = confiner;
    }
}
