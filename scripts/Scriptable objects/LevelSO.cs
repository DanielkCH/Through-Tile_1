using UnityEngine;
using System;
using System.Collections.Generic;

public enum LevelType
{
    Progress,// Progress
    rythm // rythm
}
public delegate void StartTiletrailHandler(int tiletrail);
public delegate void LevelActivatedAction(LevelSO level);
/// <summary>
/// Scriptable object that represents each individual level in mode 0(principal mode),
/// works from internal files
/// </summary>
public class LevelSO : ScriptableObject
{
    // Data Persistance parameters
    string tiletrailsCompleted_key
    {
        get { return "tiletrailsCompletedInLevel_" + LevelNumber; }
    } 
    string levelAccessible_key
    {
        get { return "levelAccessible_" + LevelNumber; }
    }

    public int tiletrailsCompleted
    {
        get { return PlayerPrefs.GetInt(tiletrailsCompleted_key); }
        set { SaveLevelData(value, levelAccessible); }
    }
    public bool levelCompleted { get { return tiletrailsCompleted >= TiletrailsList.Count; } }
    public bool levelAccessible 
    {
        get
        {
            float PreviousSystemNumber = PlayerPrefs.GetFloat("levelsPased");
            if (LevelNumber <= PreviousSystemNumber)
            {
                return true;
            }
            int dataInt = PlayerPrefs.GetInt(levelAccessible_key, 0);
            return dataInt > 0;
        }
        set { SaveLevelData(tiletrailsCompleted, value); }
    }

    // static and same for every instance
    public static byte activeLevelNumber; // 0 when there is no active level
    public static ProgresiveModePreferences preferencesObject;
    public static StartTiletrailHandler startEventHandler { get; set; }

    [Header("level  Data")]
    public byte LevelNumber;
    public LevelType _levelType; // if marked as rythm, only the first tiletrail will be considered
    [SerializeField] List<GameObject> Tiletrails;
    public List<GameObject> TiletrailsList
    {
        get
        {
            if (_levelType == LevelType.rythm && Tiletrails.Count < 1)
            {
                int removeCount = Tiletrails.Count - 1;
                Tiletrails.RemoveRange(1, removeCount);
            }
            else if (_levelType == LevelType.Progress && Tiletrails.Count > MaxTiletrailsNumber)
            {
                int removeCount = Tiletrails.Count - MaxTiletrailsNumber;
                Tiletrails.RemoveRange(MaxTiletrailsNumber, removeCount);
            }
            return Tiletrails;
        }
        set { Tiletrails = value; }
    }

    [Header("preferences")]
    public Color LevelThemeColor;
    public int currentTiletrailNumber { get; private set; } // used to point the current tiletrail number and to be compatible with the data persistance system as it cannot be 0
    public int TiletrailNumberForArray { get { return currentTiletrailNumber - 1; } } // used for make a reference in the tiletrails list as it starts from 0
    public const int MaxTiletrailsNumber = 6;

    // levelSO functions
    public void StartTiletrail(int tiletrailNumber)
    {
        currentTiletrailNumber = tiletrailNumber;// ensure we are in the tiletrail we want to be

        if (TiletrailNumberForArray > tiletrailsCompleted || !levelAccessible)// ensure we cannot access to an unavaliable tiletrail
        {
            currentTiletrailNumber = 1;
            throw new ArgumentOutOfRangeException("Se esta intentando acceder a una tiletrail o nivel marcado como inaccesible");
        }

        switch (_levelType)
        {
            case LevelType.Progress:
                ProgressiveModeManager.currentLevel = this;
                break;
            case LevelType.rythm:
                //ProgressiveModeManager.currentLevel = this;
                currentTiletrailNumber = 1;
                break;
        }
        ManagerType Atribute = _levelType == LevelType.rythm ? ManagerType.Rythm : ManagerType.Progress;
        SceneLoadManager.startGameplay(Atribute);
    }
    public void PayerWinTiletrail()
    {
        if (_levelType == LevelType.Progress) // if we are in progressive mode
        {
            // Check if the player has completed the last tile trail
            if (currentTiletrailNumber >= Tiletrails.Count)
            {
                currentTiletrailNumber = Tiletrails.Count; // Ensure it doesn't exceed the last index
                playerWinCompleteLevel();           // Call the function to handle level completion
                return;                             // Exit the function early
            }
            // If the level has already been marked as completed, exit early
            if (levelCompleted)
                return;
            // Update the highest tile trail Completed if necessary
            if (tiletrailsCompleted < currentTiletrailNumber)
                tiletrailsCompleted = currentTiletrailNumber;
        }
        else
        {
            playerWinCompleteLevel();
        }

        // level completion handler
        void playerWinCompleteLevel()
        {
            tiletrailsCompleted = TiletrailsList.Count;
            LevelSO nextLevel = preferencesObject.managedLevels[LevelNumber];// example: level number is 3, so it is gonna get the element 3 of the list, that is the level 4
            nextLevel.levelAccessible = true;
        }
    }

    void SaveLevelData(int TC/*tiletrails Completed*/, bool LA/*level accesible*/)
    {
        // set level as Completed
        PlayerPrefs.SetInt(tiletrailsCompleted_key, TC);

        // set the bool that controls if the level is accesible
        int LAIntToSet = LA == true ? 1 : 0;
        PlayerPrefs.SetInt(levelAccessible_key, LAIntToSet);

        // save
        PlayerPrefs.Save();
    }
}
