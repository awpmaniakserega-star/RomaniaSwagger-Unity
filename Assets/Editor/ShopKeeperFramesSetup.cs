using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ShopKeeperFramesSetup
{
    [MenuItem("RomaniaSwagger/Setup 2D Keeper Frames (Full Smooth)")]
    public static void Setup()
    {
        var allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (var go in allObjects)
        {
            if (go.name == "ShopKeeper3DStage" && go.scene.IsValid())
                Object.DestroyImmediate(go);
        }

        string folder = "Assets/Art/keeper";
        if (!Directory.Exists(folder))
        {
            Debug.LogError("[ShopKeeperFramesSetup] Папка Assets/Art/keeper не найдена!");
            return;
        }

        string[] files = Directory.GetFiles(folder, "frame_*.png");
        var sortedFiles = new List<string>(files);
        sortedFiles.Sort((a, b) => ExtractNumber(Path.GetFileNameWithoutExtension(a)).CompareTo(ExtractNumber(Path.GetFileNameWithoutExtension(b))));

        var sprites = new List<Sprite>();
        foreach (var f in sortedFiles)
        {
            string assetPath = f.Replace("\\", "/");
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer != null)
            {
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; dirty = true; }
                if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; dirty = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; dirty = true; }
                if (dirty) importer.SaveAndReimport();
            }
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp != null) sprites.Add(sp);
        }

        if (sprites.Count == 0)
        {
            Debug.LogError("[ShopKeeperFramesSetup] Не удалось загрузить спрайты из Assets/Art/keeper!");
            return;
        }

        GameObject keeperObj = null;
        foreach (var go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.name == "ShopKeeper" && go.scene.IsValid()) { keeperObj = go; break; }
        }

        if (keeperObj == null)
        {
            Debug.LogError("[ShopKeeperFramesSetup] Объект ShopKeeper не найден в сцене!");
            return;
        }

        var raw = keeperObj.GetComponent<RawImage>();
        if (raw != null) Object.DestroyImmediate(raw);

        var img = keeperObj.GetComponent<Image>();
        if (img == null) img = keeperObj.AddComponent<Image>();
        img.sprite = sprites[0];
        img.preserveAspect = true;
        img.color = Color.white;

        var anim = keeperObj.GetComponent<UISpriteAnimator>();
        if (anim == null) anim = keeperObj.AddComponent<UISpriteAnimator>();
        anim.SetFrames(sprites.ToArray(), 20f);

        EditorUtility.SetDirty(keeperObj);
        EditorSceneManager.MarkSceneDirty(keeperObj.scene);
        EditorSceneManager.SaveOpenScenes();

        Debug.Log($"[ShopKeeperFramesSetup] Готово! Подключено {sprites.Count} плавных кадров (курение + снимание очков, 20 FPS).");
    }

    private static int ExtractNumber(string name)
    {
        var m = Regex.Match(name, @"\d+");
        return m.Success ? int.Parse(m.Value) : 0;
    }
}
