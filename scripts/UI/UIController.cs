using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// script that controls every dynamic event in the menu scene
/// </summary>
public class MenuController : MonoBehaviour
{
    [Header("Related To Player Aspect")]
    public Image[] PlayerAspectImages;
    public AspectManager colorObject;

    [Header("Related To Progress mode")]
    public ProgresiveModePreferences progressModeObject;
    public GameObject TiletrailButtonsParent;
    public Button[] levelButtons;

    [Header("Animation")]
    public Animator CanvasAnimator;

    public static LevelActivatedAction LevelActivated;

    private void Awake()
    {
        LevelActivated = ActiveTiletrailButtons;

        progressModeObject.canvasAnimator = CanvasAnimator;
        progressModeObject.StartLevelManagement();
    }
    private void Start()
    {
        SetColorsInMenus();
        Debug.Log("se inicio desde la escena"+ gameObject.scene.name);
    }
    void SetColorsInMenus()
    {
        // color management
        for (int c = 0; c < PlayerAspectImages.Length; c++)
        {
            PlayerAspectImages[c].color = colorObject.currentColor;
            PlayerAspectImages[c].sprite = colorObject.currentPlayerSprite;
        }
    }
    public void LoadLevels()
    {
        List<LevelSO> list = progressModeObject.managedLevels;
        Debug.Log("se llamo loadlevels el numero de niveles es " + list.Count);
        /*foreach (LevelSO level in list)
        {
            Debug.Log(level.name);
            levelButtons[level.LevelNumber - 1].interactable = level.levelAccessible;
        }*/
        for(int i = 0; i < list.Count; i++)
        {
            levelButtons[i].interactable = list[i].levelAccessible;
        }
    }

    public void ActiveTiletrailButtons(LevelSO LevelToActivate)
    {
        // activeButtonsParent
        TiletrailButtonsParent.SetActive(true);

        for(int i = 0; i < TiletrailButtonsParent.transform.childCount; i++)
        {
            Button button = TiletrailButtonsParent.transform.GetChild(i).GetComponent<Button>();
            button.gameObject.SetActive(i < LevelToActivate.TiletrailsList.Count);

            // check if the player completed the current tiletrail
            bool isFirstLevel = LevelToActivate.LevelNumber == 1 && i == 0;
            bool previousLevelCompleted = LevelSO.preferencesObject.managedLevels[LevelToActivate.LevelNumber - 1].levelCompleted && i == 0;
            bool completedPreviousTiletrails = i <= LevelToActivate.tiletrailsCompleted;
            Debug.Log($"{LevelToActivate.tiletrailsCompleted} es el numero de tiletrails completadas");

            button.interactable =
            isFirstLevel ||
            previousLevelCompleted ||
            completedPreviousTiletrails;
        }
    }

    public void SetLMBool(bool state) => CanvasAnimator.SetBool("LevelsMapActive", state);
    public void SetLABool(bool state) => CanvasAnimator.SetBool("SomeLevelActived", state);
}