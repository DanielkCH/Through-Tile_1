using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

/*public class ScriptableObjectListGenerator : EditorWindow
{
    // Lista estática para almacenar los ScriptableObjects seleccionados
    public static List<LevelSO> StaticLevelList = new List<LevelSO>();

    [MenuItem("Window/ScriptableObject List Generator")]
    public static void ShowWindow()
    {
        GetWindow<ScriptableObjectListGenerator>(false, "SO List Generator", true);
    }

    void OnGUI()
    {
        GUILayout.Label("ScriptableObject List Generator", EditorStyles.boldLabel);

        if (GUILayout.Button("Add Selected ScriptableObjects"))
        {
            AddSelectedScriptableObjects();
        }

        if (GUILayout.Button("Clear List"))
        {
            ClearList();
        }

        GUILayout.Label("Current List:", EditorStyles.label);

        if (StaticLevelList.Count == 0)
        {
            GUILayout.Label("The list is empty.", EditorStyles.miniLabel);
        }
        else
        {
            foreach (var so in StaticLevelList)
            {
                GUILayout.Label(so.name, EditorStyles.miniBoldLabel);
            }
        }
    }

    private void AddSelectedScriptableObjects()
    {
        // Asegúrate de que la lista esté inicializada
        if (StaticLevelList == null)
        {
            StaticLevelList = new List<LevelSO>();
        }

        // Obtén los objetos seleccionados
        foreach (var guid in Selection.assetGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            LevelSO levelSO = AssetDatabase.LoadAssetAtPath<LevelSO>(path);

            if (levelSO != null && !StaticLevelList.Contains(levelSO))
            {
                StaticLevelList.Add(levelSO);
                Debug.Log($"Added: {levelSO.name}");
            }
        }

        // Refresca la ventana
        Repaint();
    }

    private void ClearList()
    {
        if (StaticLevelList != null)
        {
            StaticLevelList.Clear();
        }

        Debug.Log("The list has been cleared.");

        // Refresca la ventana
        Repaint();
    }
}
*/