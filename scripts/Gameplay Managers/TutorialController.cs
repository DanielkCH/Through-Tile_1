using System.Collections;
using UnityEngine.Events;
using UnityEngine;
/// <summary>
/// controller of the screen system in the tutorial level
/// </summary>
public class TutorialController : GameplayManager
{
    //public preferencesSystem saveObject;
    public float TimeScaleRequired;
    public GameObject player;
    public GameObject instance;

    [SerializeField] private GameObject PauseButton;
    [SerializeField] private ScreenMessageDatabase screenMessages;
    public override void StartGameplay()
    {
        PauseButton.SetActive(false);
    }
    public override void Pause(bool pause)
    {
        throw new System.NotImplementedException();
    }
}
