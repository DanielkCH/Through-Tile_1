using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "ScriptableObject/Progresive Mode Preferences")]
public class ProgresiveModePreferences : ScriptableObject
{
    public static LevelSO activeLevelSO { get; private set; }
    [HideInInspector] public Animator canvasAnimator;

    public List<LevelSO> managedLevels;
    public void StartLevelManagement()
    {
        LevelSO.preferencesObject = this;
        PlayerPrefs.SetInt("levelAccessible_1", 1);

        SetLMBool(true);
    }
    public void ActiveLevel(LevelSO level)
    {
        activeLevelSO = level;
        LevelSO.activeLevelNumber = level.LevelNumber;
        LevelSO.startEventHandler = level.StartTiletrail;
        MenuController.LevelActivated?.Invoke(level);

        SetLABool(true);
    }
    public void SetLMBool(bool state) => canvasAnimator.SetBool("LevelsMapActive", state);
    public void SetLABool(bool state) => canvasAnimator.SetBool("SomeLevelActived", state);
}
