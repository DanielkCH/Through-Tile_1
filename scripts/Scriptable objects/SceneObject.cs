using UnityEngine.SceneManagement;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/SceneObject")]
public class SceneObject : ScriptableObject
{
    [SerializeField]
    int SceneIndex;
    Scene sceneRepresented
    {
        get
        {
            Scene myScene = SceneManager.GetSceneByBuildIndex(SceneIndex);
            return myScene;
        }
    }
    public int GetSceneNumber()
    {
        return SceneIndex;
    }
    public string GetSceneName()
    {
        return sceneRepresented.name;
    }
    public Scene GetSceneItself()
    {
        return sceneRepresented;
    }
}
