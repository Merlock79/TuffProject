using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Builds the first large-scale operational map around Kyiv.</summary>
public static class CreateKyivOperationalMap
{
    private const string ScenePath = "Assets/Scenes/Battle/Kyiv_1941_OperationalMap.unity";
    private const string MaterialFolder = "Assets/_Game/Art/Maps/Materials";
    private const string SettlementPrefabFolder = "Assets/_Game/Prefabs/Map/Settlements";
    private static readonly HashSet<int> RoadCellIds = new HashSet<int>();
    private const int Columns = 56;
    private const int Rows = 28;
    private const float TileSize = 1f;
    private const float TileSurfaceSize = 0.88f;
    private const float MapWidth = Columns * TileSize;
    private const float MapDepth = Rows * TileSize;

    [InitializeOnLoadMethod]
    private static void CreateSceneOnFirstEditorOpen()
    {
        EditorApplication.delayCall += () =>
        {
            // Rebuild this generated scene when its layout script advances to a new marked version.
            bool missing = !File.Exists(ScenePath);
            bool outdated = !missing && !File.ReadAllText(ScenePath).Contains("m_Name: MapVersion_7");
            if (missing || outdated) Build();
        };
    }

    [MenuItem("Tuff Project/Maps/Rebuild Kyiv 1941 Operational Map")]
    public static void Build()
    {
        EnsureFolder(MaterialFolder);
        var grass = Mat("Map_Grass", new Color32(67, 74, 62, 255));
        var neutral = Mat("Province_Neutral", new Color32(153, 165, 104, 255));
        var german = Mat("Province_German_Charcoal", new Color32(65, 65, 62, 255));
        var soviet = Mat("Province_Soviet_Red", new Color32(166, 69, 65, 255));
        var riverMat = Mat("Map_River", new Color32(54, 133, 186, 255));
        var roadMat = Mat("Map_Road", new Color32(82, 77, 65, 255));
        var forestMat = Mat("Map_Forest", new Color32(77, 111, 63, 255));
        var urbanMat = Mat("Map_Urban", new Color32(126, 116, 100, 255));
        var urbanLightMat = Mat("Map_Urban_Light", new Color32(157, 145, 123, 255));
        var urbanDarkMat = Mat("Map_Urban_Dark", new Color32(96, 91, 83, 255));
        var kyivMat = Mat("City_Kyiv", new Color32(215, 164, 71, 255));
        var townMat = Mat("City_Town", new Color32(211, 190, 132, 255));
        var spawnMat = Mat("City_Spawn_Point", new Color32(225, 190, 88, 255));
        var labelMat = Mat("Map_Label", new Color32(235, 226, 194, 255));
        var frontMat = Mat("Frontline_Light", new Color32(241, 220, 160, 255));

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Киев и западные подступы — оперативная карта 1941");
        var versionMarker = new GameObject("MapVersion_7"); versionMarker.transform.SetParent(root.transform, false);
        var terrain = Group(root.transform, "Местность");
        var provinceGroup = Group(root.transform, "Провинции — контроль сторон");
        var rivers = Group(root.transform, "Реки и переправы");
        var roads = Group(root.transform, "Дороги");
        var forests = Group(root.transform, "Леса");
        var settlements = Group(root.transform, "Населённые пункты");
        Cube("Основа карты", terrain, new Vector3(0, -0.5f, 0), new Vector3(MapWidth, 0.3f, MapDepth), grass);

        // Each 1x1 cube is a usable province cell. The gaps expose the dark board below as an in-game grid.
        var territoryViews = new ProvinceControl[Columns * Rows];
        var front = provinceGroup.gameObject.AddComponent<FrontlineView>();
        for (int row = 0; row < Rows; row++)
        for (int col = 0; col < Columns; col++)
        {
            int id = row * Columns + col;
            Vector3 center = CellCenter(col, row);
            var province = Cube("Провинция " + id.ToString("0000"), provinceGroup, center,
                new Vector3(TileSurfaceSize, 0.16f, TileSurfaceSize), neutral, keepCollider: true);
            var control = province.AddComponent<ProvinceControl>();
            var owner = col < Columns / 2 ? MapFaction.German : MapFaction.Soviet;
            control.Configure(id, new Vector2Int(col, row), owner, province.GetComponent<Renderer>(),
                neutral, german, soviet, front);
            territoryViews[id] = control;
        }

        front.Configure(territoryViews, TileSize, -0.145f, frontMat);
        front.Rebuild();

        // All map decorations use the same province-cell centers and footprints.
        RoadCellIds.Clear();
        Road(roads, new Vector3(-28, 0.02f, 3.2f), new Vector3(-17, 0.02f, 4.8f), roadMat);
        Road(roads, new Vector3(-17, 0.02f, 4.8f), new Vector3(-9.5f, 0.02f, 3.8f), roadMat);
        Road(roads, new Vector3(-9.5f, 0.02f, 3.8f), new Vector3(-3.5f, 0.02f, 1.8f), roadMat);
        Road(roads, new Vector3(-3.5f, 0.02f, 1.8f), new Vector3(3.1f, 0.02f, 5.2f), roadMat);
        Road(roads, new Vector3(3.1f, 0.02f, 5.2f), new Vector3(8.5f, 0.02f, 7.5f), roadMat);
        Road(roads, new Vector3(8.5f, 0.02f, 7.5f), new Vector3(21, 0.02f, 4.0f), roadMat);
        Road(roads, new Vector3(-25, 0.02f, 1.0f), new Vector3(-17, 0.02f, 1.5f), roadMat);
        Road(roads, new Vector3(-17, 0.02f, 1.5f), new Vector3(-8.1f, 0.02f, 1.2f), roadMat);
        Road(roads, new Vector3(-17, 0.02f, 4.8f), new Vector3(-10.5f, 0.02f, -6.7f), roadMat);
        Road(roads, new Vector3(-10.5f, 0.02f, -6.7f), new Vector3(-5.5f, 0.02f, -4.0f), roadMat);
        Road(roads, new Vector3(-5.5f, 0.02f, -4.0f), new Vector3(6.7f, 0.02f, -0.9f), roadMat);
        Road(roads, new Vector3(6.7f, 0.02f, -0.9f), new Vector3(10.7f, 0.02f, -7.4f), roadMat);

        Patch(forests, "Лес северо-запад", new Vector3(-23, 0.02f, 10), new Vector3(5.5f, 0.08f, 1.8f), forestMat);
        Patch(forests, "Лес у Ирпеня", new Vector3(2.5f, 0.02f, 9.0f), new Vector3(4.0f, 0.08f, 2.2f), forestMat);
        Patch(forests, "Лес южнее Киева", new Vector3(13.5f, 0.02f, -8.5f), new Vector3(4.6f, 0.08f, 2.0f), forestMat);
        Patch(forests, "Лес западный", new Vector3(-3.5f, 0.02f, -10.5f), new Vector3(5.0f, 0.08f, 1.8f), forestMat);
        Patch(forests, "Лес северный", new Vector3(14, 0.02f, 12.0f), new Vector3(3.5f, 0.08f, 2.0f), forestMat);

        BuildRiver(rivers, riverMat);
        Bridge("Мост северный", rivers, 5, roadMat);
        Bridge("Мост центральный", rivers, 14, roadMat);
        Bridge("Мост южный", rivers, 21, roadMat);

        // Seven key settlements plus ten small towns, laid out west to east at the requested map scale.
        City(settlements, "Киев", new Vector3(21.0f, 0.02f, 4.0f), 7, 5, urbanMat, urbanLightMat, urbanDarkMat, kyivMat, labelMat, true, true, true);
        City(settlements, "Гостомель", new Vector3(7.5f, 0.02f, 11.0f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);
        City(settlements, "Ирпень", new Vector3(8.5f, 0.02f, 7.5f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);
        City(settlements, "Белогородка", new Vector3(6.7f, 0.02f, -0.9f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);
        City(settlements, "Боярка-Будаевка", new Vector3(10.7f, 0.02f, -7.4f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);
        City(settlements, "Бровары", new Vector3(26.0f, 0.02f, 5.2f), 1, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);
        City(settlements, "Вышгород", new Vector3(19.0f, 0.02f, 11.7f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 12f);

        City(settlements, "Макаров", new Vector3(-17.0f, 0.02f, 4.8f), 3, 3, urbanMat, urbanLightMat, urbanDarkMat, spawnMat, labelMat, false, true, true);
        City(settlements, "Маковище", new Vector3(-13.4f, 0.02f, 4.7f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Колонщина", new Vector3(-9.5f, 0.02f, 3.8f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Бузовая", new Vector3(-3.5f, 0.02f, 1.8f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Дмитровка", new Vector3(3.1f, 0.02f, 5.2f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Ситняки", new Vector3(-23.0f, 0.02f, 1.2f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Калиновка", new Vector3(-17.0f, 0.02f, 1.5f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Севериновка", new Vector3(-8.1f, 0.02f, 1.2f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Мотыжин", new Vector3(-10.5f, 0.02f, -6.7f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Ясногородка", new Vector3(-5.5f, 0.02f, -4.0f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);
        City(settlements, "Мостище", new Vector3(-4.3f, 0.02f, -9.7f), 3, 1, urbanMat, urbanLightMat, urbanDarkMat, townMat, labelMat, labelVisibleAt: 8f);

        SaveSettlementPrefabs(settlements);

        var camGO = new GameObject("Main Camera");
        camGO.tag = "MainCamera";
        camGO.transform.position = new Vector3(0, 38, 0);
        camGO.transform.rotation = Quaternion.Euler(90, 0, 0);
        var cam = camGO.AddComponent<Camera>();
        cam.orthographic = true; cam.orthographicSize = 16.8f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 100f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color32(42, 48, 42, 255);
        camGO.AddComponent<AudioListener>();

        var lightGO = new GameObject("Свет карты");
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);
        var light = lightGO.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.1f;

        EditorSceneManager.SaveScene(scene, ScenePath);
        CreateOperationalMapCameraPrefab.CreateOrRefresh();
        CreateProvinceGridPrefab.CreateOrRefresh();
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Rebuilt Kyiv operational map: " + ScenePath);
    }

    private static Transform Group(Transform parent, string name)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); return go.transform;
    }

    private static Vector3 CellCenter(int col, int row) =>
        new Vector3(-MapWidth * 0.5f + TileSize * 0.5f + col * TileSize, -0.25f,
            MapDepth * 0.5f - TileSize * 0.5f - row * TileSize);

    private static Vector2Int CellIndex(Vector3 position)
    {
        int col = Mathf.RoundToInt((position.x + MapWidth * 0.5f - TileSize * 0.5f) / TileSize);
        int row = Mathf.RoundToInt((MapDepth * 0.5f - TileSize * 0.5f - position.z) / TileSize);
        return new Vector2Int(Mathf.Clamp(col, 0, Columns - 1), Mathf.Clamp(row, 0, Rows - 1));
    }

    private static Vector3 SnapToCellCenter(Vector3 position)
    {
        Vector2Int cell = CellIndex(position);
        Vector3 snapped = CellCenter(cell.x, cell.y);
        snapped.y = position.y;
        return snapped;
    }

    private static void City(Transform parent, string name, Vector3 position, int columns, int rows,
        Material urban, Material urbanLight, Material urbanDark, Material marker, Material label,
        bool capital = false, bool spawn = false, bool showLabelAtOverview = false, float labelVisibleAt = 10f)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.transform.localPosition = SnapToCellCenter(position);

        for (int row = 0; row < rows; row++)
        for (int col = 0; col < columns; col++)
        {
            int offsetX = col - columns / 2;
            int offsetZ = row - rows / 2;
            if (offsetX == 0 && offsetZ == 0) continue;
            int variation = (col * 7 + row * 11 + (col * row % 3)) % 5;
            float height = 0.14f + (variation % 3) * 0.04f;
            Material blockMat = variation == 0 ? urbanDark : (variation == 3 ? urbanLight : urban);
            Cube("Квартал " + row + "-" + col, g.transform,
                new Vector3(offsetX, -0.18f + height * 0.5f, -offsetZ),
                new Vector3(TileSurfaceSize, height, TileSurfaceSize), blockMat);
        }

        Cube(capital ? "Маркер столицы" : (spawn ? "Маркер спавна" : "Маркер города"), g.transform,
            new Vector3(0, 0.08f, 0), new Vector3(TileSurfaceSize, 0.12f, TileSurfaceSize), marker);

        float labelX = 0f;
        float labelZ = -(rows / 2f + 1.25f);
        if (name == "Макаров" || name == "Гостомель" || name == "Белогородка" || name == "Вышгород")
            labelZ = rows / 2f + 1.25f;
        if (name == "Ирпень")
        {
            labelX = columns / 2f + 1.25f;
            labelZ = 0f;
        }

        var labelObject = AddLabel("Название города", g.transform, new Vector3(labelX, 0.24f, labelZ), name,
            capital ? 0.68f : (spawn ? 0.58f : 0.48f), label);
        var labelRenderer = labelObject.GetComponent<Renderer>();
        labelRenderer.enabled = showLabelAtOverview;
        var labelVisibility = g.AddComponent<SettlementLabelVisibility>();
        labelVisibility.Configure(labelRenderer, showLabelAtOverview, labelVisibleAt);
    }

    private static void SaveSettlementPrefabs(Transform settlements)
    {
        EnsureFolder("Assets/_Game/Prefabs/Map");
        EnsureFolder(SettlementPrefabFolder);
        for (int i = 0; i < settlements.childCount; i++)
        {
            GameObject settlement = settlements.GetChild(i).gameObject;
            string path = SettlementPrefabFolder + "/Settlement_" + (i + 1).ToString("00") + ".prefab";
            PrefabUtility.SaveAsPrefabAssetAndConnect(settlement, path, InteractionMode.AutomatedAction);
        }
    }

    private static int RiverColumnForRow(int row)
    {
        if (row < 3) return 53;
        if (row < 6) return 54;
        if (row < 17) return 53;
        if (row < 20) return 52;
        if (row < 23) return 53;
        return 52;
    }

    private static void BuildRiver(Transform parent, Material material)
    {
        int previousCol = RiverColumnForRow(0);
        for (int row = 0; row < Rows; row++)
        {
            int col = RiverColumnForRow(row);
            if (row > 0 && col != previousCol)
                AddRiverCell(parent, previousCol, row, material);
            AddRiverCell(parent, col, row, material);
            previousCol = col;
        }
    }

    private static void AddRiverCell(Transform parent, int col, int row, Material material)
    {
        Vector3 center = CellCenter(col, row);
        center.y = -0.04f;
        Cube("Днепр — клетка " + col + "-" + row, parent, center,
            new Vector3(TileSurfaceSize, 0.10f, TileSurfaceSize), material);
    }

    private static void Bridge(string name, Transform parent, int row, Material material)
    {
        int riverCol = RiverColumnForRow(row);
        for (int col = riverCol - 1; col <= riverCol + 1; col++)
        {
            Vector3 center = CellCenter(col, row);
            center.y = 0.015f;
            Cube(name + " — клетка " + col, parent, center,
                new Vector3(TileSurfaceSize, 0.10f, TileSurfaceSize), material);
        }
    }

    private static void Road(Transform parent, Vector3 from, Vector3 to, Material material)
    {
        Vector2Int start = CellIndex(from);
        Vector2Int end = CellIndex(to);
        int totalX = Mathf.Abs(end.x - start.x);
        int totalZ = Mathf.Abs(end.y - start.y);
        int stepX = end.x >= start.x ? 1 : -1;
        int stepZ = end.y >= start.y ? 1 : -1;
        int movedX = 0;
        int movedZ = 0;
        int col = start.x;
        int row = start.y;
        AddRoadCell(parent, col, row, material);

        while (movedX < totalX || movedZ < totalZ)
        {
            float nextXProgress = movedX < totalX ? (movedX + 1f) / totalX : float.PositiveInfinity;
            float nextZProgress = movedZ < totalZ ? (movedZ + 1f) / totalZ : float.PositiveInfinity;
            if (nextXProgress <= nextZProgress)
            {
                col += stepX;
                movedX++;
            }
            else
            {
                row += stepZ;
                movedZ++;
            }
            AddRoadCell(parent, col, row, material);
        }
    }

    private static void AddRoadCell(Transform parent, int col, int row, Material material)
    {
        int id = row * Columns + col;
        if (!RoadCellIds.Add(id)) return;
        Vector3 center = CellCenter(col, row);
        center.y = -0.12f;
        Cube("Дорога — клетка " + col + "-" + row, parent, center,
            new Vector3(TileSurfaceSize, 0.08f, TileSurfaceSize), material);
    }

    private static void Patch(Transform parent, string name, Vector3 position, Vector3 dimensions, Material material)
    {
        Vector2Int centerCell = CellIndex(position);
        int columns = Mathf.Max(1, Mathf.RoundToInt(dimensions.x / TileSize));
        int rows = Mathf.Max(1, Mathf.RoundToInt(dimensions.z / TileSize));
        for (int row = 0; row < rows; row++)
        for (int col = 0; col < columns; col++)
        {
            int cellCol = centerCell.x + col - columns / 2;
            int cellRow = centerCell.y + row - rows / 2;
            if (cellCol < 0 || cellCol >= Columns || cellRow < 0 || cellRow >= Rows) continue;
            Vector3 center = CellCenter(cellCol, cellRow);
            center.y = -0.065f;
            Cube(name + " — клетка " + col + "-" + row, parent, center,
                new Vector3(TileSurfaceSize, 0.10f, TileSurfaceSize), material);
        }
    }
    private static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, bool keepCollider = false)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; go.transform.SetParent(parent, false);
        go.transform.localPosition = pos; go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>(); r.sharedMaterial = mat;
        var c = go.GetComponent<Collider>(); if (c && !keepCollider) Object.DestroyImmediate(c);
        return go;
    }

    private static GameObject AddLabel(string objectName, Transform parent, Vector3 pos, string text, float size, Material mat) =>
        AddLabel(objectName, parent, pos, text, size, mat.color);

    private static GameObject AddLabel(string objectName, Transform parent, Vector3 pos, string text, float size, Color color)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(90, 0, 0);
        var textMesh = go.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = 48;
        textMesh.fontStyle = FontStyle.Bold;
        textMesh.characterSize = size / 3.2f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = color;
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null)
        {
            textMesh.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }
        return go;
    }

    private static Material Mat(string name, Color color)
    {
        string path = MaterialFolder + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader); AssetDatabase.CreateAsset(m, path);
        }
        m.color = color; EditorUtility.SetDirty(m); return m;
    }
    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        var parts = path.Split('/'); string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
