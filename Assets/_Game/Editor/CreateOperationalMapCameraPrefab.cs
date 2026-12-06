using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Creates and connects the reusable map camera prefab to the Kyiv scene.</summary>
public static class CreateOperationalMapCameraPrefab
{
    private const string ScenePath = "Assets/Scenes/Battle/Kyiv_1941_OperationalMap.unity";
    private const string PrefabPath = "Assets/_Game/Prefabs/Map/OperationalMapCamera.prefab";

    [InitializeOnLoadMethod]
    private static void CreatePrefabWhenMissing()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath) return;
            var cameraObject = GameObject.FindGameObjectWithTag("MainCamera");
            if (cameraObject == null) return;
            var prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var cameraPrefab = PrefabUtility.GetCorrespondingObjectFromSource(cameraObject);
            bool hasController = cameraObject.GetComponent<MapCameraController>() != null;
            if (prefabAsset != null && cameraPrefab == prefabAsset && hasController) return;
            CreateOrRefresh();
        };
    }

    [MenuItem("Tuff Project/Maps/Create or Refresh Operational Camera Prefab")]
    public static void CreateOrRefresh()
    {
        if (EditorSceneManager.GetActiveScene().path != ScenePath)
        {
            Debug.LogError("Open Kyiv_1941_OperationalMap before creating the operational camera prefab.");
            return;
        }

        if (!AssetDatabase.IsValidFolder("Assets/_Game/Prefabs/Map"))
            AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Map");

        var cameraObject = GameObject.FindGameObjectWithTag("MainCamera");
        if (cameraObject == null)
        {
            Debug.LogError("The active map scene does not contain a MainCamera.");
            return;
        }

        if (PrefabUtility.GetPrefabInstanceStatus(cameraObject) != PrefabInstanceStatus.NotAPrefab)
            PrefabUtility.UnpackPrefabInstance(cameraObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

        var camera = cameraObject.GetComponent<Camera>();
        if (camera == null)
        {
            Debug.LogError("The MainCamera object has no Camera component.");
            return;
        }
        camera.orthographic = true;

        var controller = cameraObject.GetComponent<MapCameraController>();
        if (controller == null) controller = cameraObject.AddComponent<MapCameraController>();
        controller.minZoomSize = 4f;
        controller.maxZoomSize = camera.orthographicSize;
        controller.zoomSpeed = 2.4f;
        controller.zoomSmoothing = 12f;
        controller.keyboardPanSpeed = 18f;
        controller.edgeScrolling = true;
        controller.edgeMarginPixels = 24f;
        controller.edgePanSpeed = 18f;
        controller.clampToMapBounds = true;
        controller.mapMin = new Vector2(-28f, -14f);
        controller.mapMax = new Vector2(28f, 14f);

        PrefabUtility.SaveAsPrefabAssetAndConnect(cameraObject, PrefabPath, InteractionMode.AutomatedAction);
        Scene activeScene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Created reusable operational map camera prefab: " + PrefabPath);
    }
}
