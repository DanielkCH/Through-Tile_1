using UnityEngine;

public class ButtonFunctions : MonoBehaviour
{
    public void StartRespawnSequence()
    {
        GameplayManager manager = controller.currentGameplayManager;
        manager.PlayerRespawn();
    }

    // for quit the app
    public void Quit()
    {
        Application.Quit();
        Debug.Log("you quitted the game");
    }
    public void DisableGameObjectsByTag(string tagName)
    {
        // Busca todos los objetos con la etiqueta dada en la escena
        GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag(tagName);

        // Recorre cada objeto encontrado y lo desactiva
        foreach (GameObject obj in objectsWithTag)
        {
            obj.SetActive(false);
        }
    }
    public void GoToURL(string url) => Application.OpenURL(url);

    public void StartTiletrail(int tiletrail) => LevelSO.startEventHandler(tiletrail);
    public void InvokeEGE() // EGE = exit gameplay event
    {
        SceneLoadManager.endGameplay(false);
    }
    /*public void ActiveLevel(int levelToActivate)
    {
        //For added security, the find() function is used instead of simply using managedLevels[buttonToActivate]
        LevelSO level = LevelSO.preferencesObject.managedLevels.Find(x => x.LevelNumber == levelToActivate);

        LevelSO.preferencesObject.ActiveLevel(level);
        menuController.ActiveTiletrailButtons(level);
    }*/
}
