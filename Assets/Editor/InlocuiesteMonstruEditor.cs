using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;

public static class InlocuiesteMonstruEditor
{
    [MenuItem("Tools/Setup Monster (One Click)")]
    static void SetupComplet()
    {
        CreazaController();
        ConvertMaterials();
        InlocuiesteMonstru();
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.Refresh();
        Debug.Log("=== SETUP COMPLET! Scene saved. ===");
    }

    static void ConvertMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) return;

        string[] materialPaths = {
            "Assets/RPG Monster DUO PBR Polyart/Materials/PolyartDefault.mat",
            "Assets/RPG Monster DUO PBR Polyart/Materials/PBRDefault.mat",
            "Assets/RPG Monster DUO PBR Polyart/Materials/Stage.mat"
        };

        foreach (string path in materialPaths)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null && mat.shader.name != urpLit.name)
            {
                mat.shader = urpLit;
                EditorUtility.SetDirty(mat);
            }
        }
        AssetDatabase.SaveAssets();
    }

    static void CreazaController()
    {
        CreeazaControllerMonstru.CreateController();
    }

    [MenuItem("Tools/Replace Monster with TurtleShell")]
    static void InlocuiesteMonstru()
    {
        GameObject monstruVechi = GameObject.Find("Monstru");
        if (monstruVechi == null)
        {
            Debug.LogError("Nu am gasit un GameObject numit 'Monstru' in scena!");
            return;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/RPG Monster DUO PBR Polyart/Prefabs/PolyartDefault/TurtleShellPolyart.prefab");

        if (prefab == null)
        {
            Debug.LogError("Nu am gasit TurtleShellPolyart.prefab la calea specificata!");
            return;
        }

        Vector3 pozitie = monstruVechi.transform.position;
        Quaternion rotatie = Quaternion.Euler(0f, 180f, 0f);

        ViataPlayerInamic vpi = Object.FindAnyObjectByType<ViataPlayerInamic>();

        GameObject monstruNou = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        monstruNou.name = "Monstru";
        monstruNou.transform.position = pozitie;
        monstruNou.transform.rotation = rotatie;
        monstruNou.transform.localScale = Vector3.one * 2.5f;

        Animator anim = monstruNou.GetComponent<Animator>();
        if (anim == null)
        {
            anim = monstruNou.AddComponent<Animator>();
        }
        anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/RPG Monster DUO PBR Polyart/Animators/TurtleShellGame.controller");

        if (monstruNou.GetComponent<AnimatieMonstru>() == null)
        {
            monstruNou.AddComponent<AnimatieMonstru>();
        }

        if (vpi != null)
        {
            SerializedObject so = new SerializedObject(vpi);
            so.FindProperty("obiectMonstru3D").objectReferenceValue = monstruNou;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(vpi);
        }

        Undo.DestroyObjectImmediate(monstruVechi);
        Undo.RegisterCreatedObjectUndo(monstruNou, "Replace Monster");

        Debug.Log("Monstru inlocuit cu TurtleShellPolyart! Pozitie: " + pozitie + ", Scala: 2.5");
    }

    [MenuItem("Tools/Add AnimatieMonstru to Existing Monster")]
    static void AdaugaAnimatieMonstru()
    {
        GameObject monstru = GameObject.Find("Monstru");
        if (monstru == null)
        {
            Debug.LogError("Nu am gasit un GameObject numit 'Monstru' in scena!");
            return;
        }

        if (monstru.GetComponent<AnimatieMonstru>() != null)
        {
            Debug.Log("AnimatieMonstru exista deja pe Monstru!");
            return;
        }

        Animator anim = monstru.GetComponent<Animator>();
        if (anim == null)
        {
            anim = monstru.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/RPG Monster DUO PBR Polyart/Animators/TurtleShellGame.controller");
            Debug.Log("Animator adaugat cu TurtleShell.controller.");
        }

        Undo.AddComponent<AnimatieMonstru>(monstru);

        ViataPlayerInamic vpi = Object.FindAnyObjectByType<ViataPlayerInamic>();
        if (vpi != null)
        {
            SerializedObject so = new SerializedObject(vpi);
            var prop = so.FindProperty("animatieMonstru");
            if (prop != null && prop.objectReferenceValue == null)
            {
                prop.objectReferenceValue = monstru.GetComponent<AnimatieMonstru>();
                so.ApplyModifiedProperties();
                EditorUtility.SetDirty(vpi);
            }
        }

        Debug.Log("AnimatieMonstru adaugat la Monstru si conectat la ViataPlayerInamic!");
    }

    [MenuItem("Tools/Switch Monster to Game Controller")]
    static void SchimbaController()
    {
        GameObject monstru = GameObject.Find("Monstru");
        if (monstru == null)
        {
            Debug.LogError("Nu am gasit un GameObject numit 'Monstru' in scena!");
            return;
        }

        Animator anim = monstru.GetComponent<Animator>();
        if (anim == null)
        {
            Debug.LogError("Monstrul nu are Animator!");
            return;
        }

        RuntimeAnimatorController gameCtrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
            "Assets/RPG Monster DUO PBR Polyart/Animators/TurtleShellGame.controller");

        if (gameCtrl == null)
        {
            Debug.LogError("TurtleShellGame.controller nu exista! Ruleaza mai intai 'Create Game Controller for Monster'.");
            return;
        }

        anim.runtimeAnimatorController = gameCtrl;
        EditorUtility.SetDirty(anim);
        Debug.Log("Controller schimbat la TurtleShellGame. Monstrul va sta pe loc in IdleBattle.");
    }
}
