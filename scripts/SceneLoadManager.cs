using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour
{

    /* scene build index runs like this:
     * 0 = Management scene(home of this script)
     * 1 = Home or menu scene
     * 2 = Gameplay scene
    */

    [Header("Indexes")]
    public byte ManagerScene;
    public byte HomeScene; 
    public byte GameplayScene;

    // delegates for reference the methods
    public delegate void SGMHandler(ManagerType mode);// start gameplay method handler
    public static SGMHandler startGameplay {  get; private set; }
    public static UnityAction<bool> endGameplay { get; private set;}
    private static UnityAction SCUnityAction; // scene changed action

    // active scene changed method handler systems
    static bool SCUnityActionAdded;

    static void ASCHandler(Scene next, Scene previous) // active schene changed Handler
    {
        SCUnityAction?.Invoke();
    }

    private void Awake()
    {
        startGameplay = AGSHandler;
        endGameplay = GetToHomeScene;
        if(!SCUnityActionAdded)
        {
            SceneManager.activeSceneChanged += ASCHandler;
            SCUnityActionAdded = true;
        }
    }
    private void Start()
    {
        GetToHomeScene(true);
    }

    private void AGSHandler(ManagerType mode) => StartCoroutine(nameof(ActiveGameplayScene), mode);
    private IEnumerator ActiveGameplayScene(ManagerType mode)
    {
        Scene sceneToLoad = SceneManager.GetSceneByBuildIndex(2);
        if(!sceneToLoad.isLoaded)
        {
            AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
            do
            {
                yield return null;
            } while (!sceneLoad.isDone);
        }

        // configurar el gameplay manager para iniciar el juego
        GameplayManager managerToActive = GameplayManager.GetInstance(mode);
        SCUnityAction = managerToActive.SetManagerSettings;

        SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(2));

        AsyncOperation SceneUnload = SceneManager.UnloadSceneAsync(1);

        while (!SceneUnload.isDone)
        {
            yield return null;
        }
    }
    private async void GetToHomeScene(bool keepGameplaySceneLoaded)
    {
        if (SceneManager.GetSceneByBuildIndex((int)HomeScene).isLoaded)       
            return;        
        AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(HomeScene, LoadSceneMode.Additive);
        do
        {
            await Task.Delay((int)(Time.deltaTime * 1000));
        } while (!sceneLoad.isDone);

        SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(HomeScene));
        if (keepGameplaySceneLoaded)
            return;
        await SceneManager.UnloadSceneAsync(GameplayScene);
    }
}
