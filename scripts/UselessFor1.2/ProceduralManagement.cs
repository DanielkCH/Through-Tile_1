using Cinemachine;
using UnityEngine;
using System;

/// <summary>
/// this script controls procedural generation in gamemode type 0.
/// </summary>
public class ProceduralManagement : MonoBehaviour
{
    [Header("Dependencies")]
    public controller playerScript;
    //public preferencesSystem DataBase;

    [Header("Preferences")]
    public int trailCounter;
    public int levelCounter;
    public CinemachineConfiner confinerScript;
    public GameObject[] Checks;
    public GameObject generalInstance;

    // private
    int levelHistory;
    int trailNumber;
    const int NumberOfTiletrailsInLevel = 4;

    private void Start()
    {
        ChangeCounterValue();
    }
    public void PlayerWin()
    {
        // active check in  with the variable TiletrailNumber
        //trailNumber = DataBase.tileTrails[trailCounter].GetComponentInChildren<TiletrailFlags>().tiletrailNumber;
        Checks[trailNumber].SetActive(true);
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
        }
    }
    public void changeTileTrail(GameObject ObjectToInstantiate)
    {
        // Instantiate new
        Destroy(generalInstance);
        generalInstance = null;
        generalInstance = Instantiate(ObjectToInstantiate, ObjectToInstantiate.transform.position, Quaternion.identity);

        // Change Starting point
        //playerScript.startingPoint = generalInstance.transform.GetChild(0).transform;

        // change confiner
        PolygonCollider2D confiner = generalInstance.GetComponentInChildren<PolygonCollider2D>();
        confinerScript.m_BoundingShape2D = confiner;
    }
    public void ChangeCounterValue()
    {
        trailCounter = levelCounter * NumberOfTiletrailsInLevel;
    }
    public void updateHistory()
    {
        levelHistory = levelCounter;
    }
}
