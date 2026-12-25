using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public enum ManagerType
{
    Progress,//mode1
    Rythm,
    Infinite,
    Turorial
}
/// <summary>
/// an abstract class for create others classes of type monobehaviour but with more features
/// helps to have more organization on the gameplay managers for each game mode
/// </summary>
public abstract class GameplayManager : MonoBehaviour
{
    // static preferences
    public static bool RespawnImmediately = false;
    [Header("UI Preferences")]
    public GameObject LoseMenu;
    public GameObject WinMenu;

    [Header("General Preferences")]
    public ManagerType atributeManaged;// to acces from other classes and inspector
    [SerializeField]protected controller playerScript;
    public static GameplayManager[] managerInstances = new GameplayManager[4];
    private void Awake()
    {
        // reference the player object
        playerScript = GameObject.FindAnyObjectByType<controller>();
        if(playerScript != null )
        {
            Debug.Log("se referencio exitosamente");
        }
        else
        {
            Debug.Log("no se referencio");
        }

        // add the reference to the static array
        managerInstances[(int)atributeManaged] = this;
        if(managerInstances[(int)atributeManaged] == this)
        {
            Debug.Log("se referencio exitosamente" + gameObject.name);
        }
    }
    public static GameplayManager GetInstance(ManagerType type)
    {
        /*foreach (GameplayManager item in managerInstances)
        {
            item.gameObject.SetActive(false);
        }*/
        managerInstances[(int)type].gameObject.SetActive(true);
        return managerInstances[(int)type];
    }

    // optional functions of type void
    public virtual void OnPlayerWin()
    {
        throw new UnassignedReferenceException();
    }
    public virtual void OnPlayerLose()
    {
        Debug.LogWarning("Player Win has been called but wasn't overwrited");
    }
    public virtual void PlayerGainCoins(GameObject CausingObject)
    {
        Debug.LogWarning("Player Win has been called from " + CausingObject.name + "but wasn't overwrited");
    }
    public virtual void OnPlayerExitGameplay()
    {
        Debug.Log("no se sobreescribió el metodo OnPlayerExitGameplay");
    }

    // universal functions executed internally

    private void OnApplicationFocus(bool focus)
    {
        Pause(!focus);

        if(focus == false)
            pauseGameAction();
    }
    public void SetManagerSettings(/*Scene a, Scene b*/)
    {
        playerScript.gameObject.SetActive(true);
        StartGameplay();

        controller.currentGameplayManager = this;
        playerScript.StartGameplaySequence();
    }
    public void PlayerRespawn()
    {
        playerScript.gameObject.SetActive(true);
        playerScript.StartGameplaySequence();
    }
    public async  void PlayerLose()
    {
        OnPlayerLose();
        OnGameOver?.Invoke();
        await Task.Delay(250);
        if (!RespawnImmediately)
        {
            LoseMenu.SetActive(true);
        }
        else
        {
            Invoke(nameof(PlayerRespawn), 0.5f);
        }
        playerScript.StartCoroutine("OnLose");
    }
    public void StartWinSequence()
    {
        playerScript.StartCoroutine(playerScript.OnWin());
        OnPlayerWin();
        OnGameFinish?.Invoke();
    }
    // abstract finctions of type void(they must be there but each ont with it unique logic)
    public abstract void Pause(bool pause);
    public abstract void StartGameplay();

    // global event system
    //functions for add events
    public static void AddGameplayStartAction(UnityAction action) => OnGameplayStart += action;
    public static void AddGameOverAction(UnityAction action) => OnGameOver += action;
    public static void AddPlayerWinAction(UnityAction action) => OnGameFinish += action;
    public static void AddGamePausedAction(UnityAction action) => OnGamePaused += action;
    public static void SubtractGameplayStartAction(UnityAction action) => OnGameplayStart -= action;
    public static void SubtractGameOverAction(UnityAction action) => OnGameOver -= action;
    public static void SubtractPlayerWinAction(UnityAction action) => OnGameFinish -= action;
    public static void SubtractGamePausedAction(UnityAction action) => OnGamePaused -= action;

    // event actions
    private static UnityAction OnGameplayStart { get { return gameplayStartAction; } set { gameplayStartAction = value; } }
    private static UnityAction OnGameOver;
    private static UnityAction OnGameFinish;
    private static UnityAction OnGamePaused { get { return pauseGameAction; } set { pauseGameAction = value; } }
    
    // solo añadir la palabra clave protected a los eventos que se invoquen en la clase derivada
    protected static UnityAction gameplayStartAction;
    protected static UnityAction pauseGameAction;
}
