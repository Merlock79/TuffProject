using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Stores the complete small-cell province grid as a reusable prefab.</summary>
public static class CreateProvinceGridPrefab
{
    private const string ScenePath = "Assets/Scenes/Battle/Kyiv_1941_OperationalMap.unity";
    private const string PrefabPath = "Assets/_Game/Prefabs/Map/ProvinceGrid_1Unit.prefab";
    private const string GridObjectName = "Провинции — контроль сторон";

    [MenuItem("Tuff Project/Maps/Create or Refresh Province Grid Prefab")]
    public static void CreateOrRefresh()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != ScenePath)
        {
            Debug.LogError("Open Kyiv_1941_OperationalMap before creating the province-grid prefab.");
            return;
        }

        var grid = GameObject.Find(GridObjectName);
        if (grid == null)
        {
            Debug.LogError("Could not find the province grid in the active map scene.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Prefabs/Map"))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Map");

        if (PrefabUtility.GetPrefabInstanceStatus(grid) != PrefabInstanceStatus.NotAPrefab)
            PrefabUtility.UnpackPrefabInstance(grid, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        PrefabUtility.SaveAsPrefabAssetAndConnect(grid, PrefabPath, InteractionMode.AutomatedAction);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Created reusable 1-unit province grid prefab: " + PrefabPath);
    }
}
