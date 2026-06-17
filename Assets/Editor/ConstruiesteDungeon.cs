using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public static class ConstruiesteDungeon
{
    [MenuItem("Tools/Fix Dungeon Textures")]
    static void FixTextures()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        string[][] data = {
            new[] { "Assets/StylizedHandPaintedDungeon(Free)/Materials/Dungeon_Mat_01.mat",
                    "Assets/StylizedHandPaintedDungeon(Free)/Textures/Dungeon_01_Diffuse.tga" },
            new[] { "Assets/StylizedHandPaintedDungeon(Free)/Materials/Dungeon_Mat_02.mat",
                    "Assets/StylizedHandPaintedDungeon(Free)/Textures/Dungeon_02_Diffuse.tga" }
        };

        foreach (var d in data)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(d[0]);
            if (mat == null) continue;
            if (mat.shader != urpLit) mat.shader = urpLit;
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(d[1]);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            EditorUtility.SetDirty(mat);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Dungeon textures assigned to URP materials.");
    }

    [MenuItem("Tools/Delete All Lamps")]
    static void DeleteLamps()
    {
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go != null && (go.name.StartsWith("Lamp") || go.name == "Lights"))
                Undo.DestroyObjectImmediate(go);
        }
        Debug.Log("All lamps deleted.");
    }

    [MenuItem("Tools/Delete All Dungeon Pieces")]
    static void DeleteAll()
    {
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null) continue;
            string n = go.name;
            if (n == "DungeonRoom" || n.StartsWith("Wall") || n.StartsWith("Floor") ||
                n.StartsWith("Pillar") || n.StartsWith("Lamp") || n.StartsWith("Door"))
                Undo.DestroyObjectImmediate(go);
        }
        Debug.Log("All dungeon pieces deleted.");
    }

    [MenuItem("Tools/Build 1 Wall")]
    static void BuildOneWall()
    {
        FixTextures();

        GameObject wallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/StylizedHandPaintedDungeon(Free)/Prefabs/Wall.prefab");
        if (wallPrefab == null) { Debug.LogError("Missing Wall.prefab"); return; }

        var wall = (GameObject)PrefabUtility.InstantiatePrefab(wallPrefab);
        wall.name = "Wall_1";
        wall.transform.position = new Vector3(0, 0, 5);
        wall.transform.rotation = Quaternion.Euler(0, 0, 0);

        Undo.RegisterCreatedObjectUndo(wall, "Build 1 Wall");
        Selection.activeGameObject = wall;
        Debug.Log("1 wall built at (0, 0, 5).");
    }

    [MenuItem("Tools/Light Up Existing Lamps")]
    static void LightUpLamps()
    {
        int count = 0;
        foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null || !go.name.StartsWith("Lamp")) continue;
            Light l = go.GetComponent<Light>();
            if (l == null) l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 100f;
            l.intensity = 80f;
            l.color = new Color(1f, 0.85f, 0.5f);
            count++;
        }

        Light dirLight = Object.FindAnyObjectByType<Light>();
        if (dirLight != null && dirLight.type == LightType.Directional)
        {
            dirLight.intensity = 0.05f;
            dirLight.color = new Color(0.7f, 0.7f, 0.8f);
        }

        Debug.Log(count + " lamps lit up. Directional light dimmed.");
    }

    [MenuItem("Tools/Build Ceiling Above Walls")]
    static void BuildCeiling()
    {
        FixTextures();

        GameObject floorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/StylizedHandPaintedDungeon(Free)/Prefabs/Floor.prefab");
        if (floorPrefab == null) { Debug.LogError("Missing Floor.prefab"); return; }

        GameObject[] all = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        float maxY = 0f;
        int count = 0;

        foreach (var go in all)
        {
            if (go == null) continue;
            if (go.name.StartsWith("Wall"))
            {
                Vector3 p = go.transform.position;
                if (p.x < minX) minX = p.x;
                if (p.x > maxX) maxX = p.x;
                if (p.z < minZ) minZ = p.z;
                if (p.z > maxZ) maxZ = p.z;
                if (p.y > maxY) maxY = p.y;
                count++;
            }
        }

        if (count == 0)
        {
            Debug.LogError("No Wall objects found! Build walls first.");
            return;
        }

        float wallHeight = maxY + 4f;
        float tileSize = 4f;
        float pad = 1f;

        int tx = Mathf.CeilToInt((maxX - minX + pad * 2) / tileSize);
        int tz = Mathf.CeilToInt((maxZ - minZ + pad * 2) / tileSize);
        float sx = minX - pad;
        float sz = minZ - pad;

        GameObject ceilingRoot = new GameObject("Ceiling");
        for (int x = 0; x <= tx; x++)
            for (int z = 0; z <= tz; z++)
            {
                var tile = (GameObject)PrefabUtility.InstantiatePrefab(floorPrefab, ceilingRoot.transform);
                tile.transform.position = new Vector3(sx + x * tileSize, wallHeight, sz + z * tileSize);
                tile.transform.rotation = Quaternion.Euler(180, 0, 0);
            }

        Undo.RegisterCreatedObjectUndo(ceilingRoot, "Build Ceiling");
        Selection.activeGameObject = ceilingRoot;
        Debug.Log("Ceiling built above " + count + " walls at height " + wallHeight);
    }

    [MenuItem("Tools/Build Dungeon Room")]
    static void BuildDungeon()
    {
        DeleteAll();

        GameObject root = new GameObject("DungeonRoom");

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            player.transform.position = new Vector3(0, 1f, -5f);
            player.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        GameObject monstru = GameObject.Find("Monstru");
        if (monstru != null)
        {
            monstru.transform.position = new Vector3(0, 0f, 10f);
            monstru.transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            canvas.transform.position = new Vector3(0, 4f, 5f);
        }

        Undo.RegisterCreatedObjectUndo(root, "Reset Positions");
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Positions reset.");
    }
}
