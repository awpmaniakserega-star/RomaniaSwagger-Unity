using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class Level1Setup
{
    [MenuItem("Tools/RomaniaSwagger/Setup Level 1")]
    public static void BuildLevel1()
    {
        Camera cam = Camera.main;
        if (cam == null) { Debug.LogError("Main Camera не найдена!"); return; }

        float camSize = cam.orthographicSize;
        float horizonY = -0.4f;
        float floorBottom = -camSize;
        float floorH = horizonY - floorBottom;
        float startLeftX = -camSize * cam.aspect - 1f;
        float levelEndX = 55f;
        float camMaxX = levelEndX - camSize * cam.aspect - 2f;

        var oldFloor = GameObject.Find("Level1_Floor");
        if (oldFloor != null) Object.DestroyImmediate(oldFloor);
        var oldBg = GameObject.Find("Level1_CastleBG");
        if (oldBg != null) Object.DestroyImmediate(oldBg);

        // Бесшовный ковёр
        var floorRoot = new GameObject("Level1_Floor");
        Sprite startSpr = LoadSprite("Assets/Art/floor_cover_1_start.png");
        Sprite tileSpr = LoadSprite("Assets/Art/floor_cover_1_seamless.png");
        float cursorX = startLeftX;

        if (startSpr != null)
        {
            float sc = floorH / startSpr.bounds.size.y;
            float w = startSpr.bounds.size.x * sc;
            CreateTile(floorRoot.transform, "FloorStart", startSpr, cursorX + w * 0.5f, floorBottom + floorH * 0.5f, sc, -5);
            cursorX += w - 0.02f;
        }
        if (tileSpr != null)
        {
            float sc = floorH / tileSpr.bounds.size.y;
            float w = tileSpr.bounds.size.x * sc;
            int idx = 0;
            while (cursorX < levelEndX)
            {
                CreateTile(floorRoot.transform, "FloorTile_" + idx++, tileSpr, cursorX + w * 0.5f, floorBottom + floorH * 0.5f, sc, -5);
                cursorX += w - 0.02f;
            }
        }

        // Один цельный анимированный фон замка
        var bgRoot = new GameObject("Level1_CastleBG");
        var bgComp = bgRoot.AddComponent<AnimatedCastleBG>();
        bgComp.horizonY = horizonY;
        bgComp.fps = 22f;
        bgComp.extraWidth = 1.12f;
        bgComp.verticalOffset = 0f;
        bgComp.levelStartX = 0f;
        bgComp.levelEndX = camMaxX;

        string bgDir = "Assets/Art/castle_bg";
        if (Directory.Exists(bgDir))
        {
            var files = Directory.GetFiles(bgDir, "f_*.jpg")
                .OrderBy(f => {
                    var m = Regex.Match(Path.GetFileNameWithoutExtension(f), @"\d+");
                    return m.Success ? int.Parse(m.Value) : 0;
                }).ToArray();

            bgComp.frames = files.Select(f => LoadSprite(f.Replace("\\", "/"))).Where(s => s != null).ToArray();
        }

        // Настройка границ ковра по ногам героя и камеры
        var player = Object.FindAnyObjectByType<PlayerController2D>();
        if (player != null)
        {
            float halfH = 0.8f;
            if (player.spriteRenderer != null && player.spriteRenderer.sprite != null)
                halfH = player.spriteRenderer.bounds.extents.y;

            player.minCarpetY = floorBottom + halfH + 0.05f;
            player.maxCarpetY = horizonY + halfH - 0.1f;
            if (player.minCarpetY > player.maxCarpetY)
                player.minCarpetY = player.maxCarpetY;

            player.transform.position = new Vector3(-3f, (player.minCarpetY + player.maxCarpetY) * 0.5f, 0f);
            if (player.spriteRenderer != null) player.spriteRenderer.sortingOrder = 10;

            var follow = cam.GetComponent<CameraFollow2D>();
            if (follow == null) follow = cam.gameObject.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = 0f;
            follow.maxX = camMaxX;
        }

        Debug.Log($"Level 1 обновлён! Кадров замка: {(bgComp.frames != null ? bgComp.frames.Length : 0)}");
    }

    static Sprite LoadSprite(string path)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp != null && imp.textureType != TextureImporterType.Sprite)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void CreateTile(Transform parent, string name, Sprite spr, float x, float y, float scale, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.localScale = new Vector3(scale, scale, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spr;
        sr.sortingOrder = order;
    }
}
