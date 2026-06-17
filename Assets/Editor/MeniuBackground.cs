using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class MeniuBackground
{
    [MenuItem("Tools/Add Background to Menu Scene")]
    static void AddBackground()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("No Canvas found in the scene!");
            return;
        }

        Texture2D bgTex = AssetDatabase.LoadAssetAtPath<Texture2D>(
            "Assets/imagini/imaginefundalmeniu.png");
        if (bgTex == null)
        {
            Debug.LogError("imaginefundalmeniu.png not found!");
            return;
        }

        Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
            "Assets/imagini/imaginefundalmeniu.png");
        if (bgSprite == null)
        {
            TextureImporter importer = AssetImporter.GetAtPath(
                "Assets/imagini/imaginefundalmeniu.png") as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
                bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(
                    "Assets/imagini/imaginefundalmeniu.png");
            }
        }
        if (bgSprite == null)
        {
            Debug.LogError("Could not load imaginefundalmeniu.png as Sprite!");
            return;
        }

        GameObject existing = GameObject.Find("FundalMeniu");
        if (existing != null) Undo.DestroyObjectImmediate(existing);

        GameObject bg = new GameObject("FundalMeniu");
        bg.transform.SetParent(canvas.transform, false);
        Image img = bg.AddComponent<Image>();
        img.sprite = bgSprite;
        img.color = Color.white;
        img.raycastTarget = false;

        RectTransform rt = bg.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.SetAsFirstSibling();

        Undo.RegisterCreatedObjectUndo(bg, "Add Menu Background");
        Debug.Log("Menu background added!");
    }
}
