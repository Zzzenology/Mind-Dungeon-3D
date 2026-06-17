using UnityEditor;
using UnityEngine;
using Sample;

public static class InlocuiestePlayer
{
    [MenuItem("Tools/Replace Player with Kid")]
    static void ReplacePlayer()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        string[] matPaths = { "Assets/KidsCharacterFree/Materials/Boy0 (Instance).mat" };

        GameObject player = GameObject.Find("Player");
        if (player == null) { Debug.LogError("No Player found!"); return; }

        GameObject kidPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/KidsCharacterFree/Prefabs/Boy0.prefab");
        if (kidPrefab == null) { Debug.LogError("Missing Boy0.prefab"); return; }

        MeshFilter mf = player.GetComponent<MeshFilter>();
        MeshRenderer mr = player.GetComponent<MeshRenderer>();
        if (mf != null) Undo.DestroyObjectImmediate(mf);
        if (mr != null) Undo.DestroyObjectImmediate(mr);

        GameObject kid = (GameObject)PrefabUtility.InstantiatePrefab(kidPrefab, player.transform);
        kid.name = "KidModel";
        kid.transform.localPosition = new Vector3(0, -0.5f, 0);
        kid.transform.localRotation = Quaternion.Euler(0, 180, 0);
        kid.transform.localScale = Vector3.one;

        if (urpLit != null)
        {
            SkinnedMeshRenderer[] smrs = kid.GetComponentsInChildren<SkinnedMeshRenderer>();
            foreach (var smr in smrs)
                foreach (var mat in smr.sharedMaterials)
                    if (mat != null && mat.shader != urpLit) mat.shader = urpLit;
        }

        Animator anim = kid.GetComponent<Animator>();
        if (anim == null)
        {
            anim = kid.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/KidsCharacterFree/Animators/Boy0.controller");
        }
        if (anim != null) anim.applyRootMotion = false;

        Camera extraCam = kid.GetComponentInChildren<Camera>();
        if (extraCam != null) Undo.DestroyObjectImmediate(extraCam.gameObject);

        KidsScript ks = kid.GetComponent<KidsScript>();
        if (ks != null) Undo.DestroyObjectImmediate(ks);

        CharacterController cc = kid.GetComponent<CharacterController>();
        if (cc != null) Undo.DestroyObjectImmediate(cc);

        Undo.RegisterCreatedObjectUndo(kid, "Replace Player Visual");
        Debug.Log("Player visual replaced with kid. Scripts and collider preserved.");
    }
}
