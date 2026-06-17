using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class ConvertMaterialeURP
{
    [MenuItem("Tools/Convert Monster Materials to URP")]
    static void ConvertMaterials()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            Debug.LogError("URP/Lit shader not found! Is URP installed?");
            return;
        }

        string[] materialPaths = {
            "Assets/RPG Monster DUO PBR Polyart/Materials/PolyartDefault.mat",
            "Assets/RPG Monster DUO PBR Polyart/Materials/PBRDefault.mat",
            "Assets/RPG Monster DUO PBR Polyart/Materials/Stage.mat"
        };

        foreach (string path in materialPaths)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Debug.LogWarning("Material not found: " + path);
                continue;
            }

            if (mat.shader.name != urpLit.name)
            {
                mat.shader = urpLit;
                EditorUtility.SetDirty(mat);
                Debug.Log("Converted " + mat.name + " to URP/Lit");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Material conversion complete!");
    }
}
