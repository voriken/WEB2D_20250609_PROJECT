using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.U2D;

// Command-line setup for this project's existing starter scene.
public static class Week4Integration
{
    const string AtlasPath = "Assets/CG2Week4/Week4Tiles.spriteatlasv2";

    public static void Apply()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        UnifyPpu();
        CG2ProjectSetup.EnsureSortingLayers();
        CG2ProjectSetup.MigrateExistingRenderers();
        CG2Diagnostics.RepairAllLight2DTargetLayers();
        GameMapBuilder.BuildMedium();
        ValidateGame();
        EditorSceneManager.SaveOpenScenes();
        if (!File.Exists("Assets/CG2Week4/TilemapLab.unity"))
            TilemapLabSceneBuilder.BuildScene();
        SetAtlas(false);
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("[Week4Integration] COMPLETE: game map, camera bounds, lab scene and atlas ready.");
    }

    [Serializable] class PpuEntry { public string path; public float ppu; }
    [Serializable] class PpuBackup { public List<PpuEntry> entries = new(); }

    static void UnifyPpu()
    {
        const string backupPath = "Assets/CG2Week4/ppu_backup.json";
        var backup = File.Exists(backupPath)
            ? JsonUtility.FromJson<PpuBackup>(File.ReadAllText(backupPath)) : new PpuBackup();
        var folders = new[] { "Assets/StarterProject/Art", "Assets/Sprites", "Assets/CG2Week4/Art" }
            .Where(AssetDatabase.IsValidFolder).ToArray();
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", folders))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (AssetImporter.GetAtPath(path) is not TextureImporter ti ||
                ti.textureType != TextureImporterType.Sprite || Mathf.Approximately(ti.spritePixelsPerUnit, 64)) continue;
            if (!backup.entries.Exists(e => e.path == path))
                backup.entries.Add(new PpuEntry { path = path, ppu = ti.spritePixelsPerUnit });
            File.WriteAllText(backupPath, JsonUtility.ToJson(backup, true));
            ti.spritePixelsPerUnit = 64;
            ti.SaveAndReimport();
        }
        AssetDatabase.Refresh();
    }

    [MenuItem("CG2 Lab/4주차 측정/Atlas 끄기 (#1~5)")]
    public static void AtlasOff() => SetAtlas(false);

    [MenuItem("CG2 Lab/4주차 측정/Atlas 켜기 (#6 Mixed)")]
    public static void AtlasOn() => SetAtlas(true);

    static void SetAtlas(bool enabled)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Play를 정지한 후 Atlas 설정을 변경하세요.");
            return;
        }
        var existing = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath);
        var packables = existing != null ? existing.GetPackables() : Array.Empty<UnityEngine.Object>();
        var atlas = File.Exists(AtlasPath) ? SpriteAtlasAsset.Load(AtlasPath) : null;
        if (atlas == null)
        {
            atlas = new SpriteAtlasAsset();
        }
        // Excluding a packed atlas only disables automatic loading; sprites still request it.
        // For the unpacked control, remove its inputs instead of disabling loading.
        atlas.Remove(packables);
        if (enabled)
            atlas.Add(new UnityEngine.Object[] { AssetDatabase.LoadAssetAtPath<DefaultAsset>("Assets/CG2Week4/Art") });
        SpriteAtlasAsset.Save(atlas, AtlasPath);
        AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = (SpriteAtlasImporter)AssetImporter.GetAtPath(AtlasPath);
        importer.packingSettings = new SpriteAtlasPackingSettings
            { padding = 4, enableRotation = false, enableTightPacking = false };
        importer.textureSettings = new SpriteAtlasTextureSettings
            { readable = false, generateMipMaps = false, sRGB = true, filterMode = FilterMode.Point };
        importer.SetPlatformSettings(new TextureImporterPlatformSettings
            { name = "DefaultTexturePlatform", maxTextureSize = 2048,
              textureCompression = TextureImporterCompression.Uncompressed });
        importer.includeInBuild = true;
        importer.SaveAndReimport();
        var saved = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(AtlasPath);
        if (!((SpriteAtlasImporter)AssetImporter.GetAtPath(AtlasPath)).includeInBuild ||
            saved == null || saved.GetPackables().Length != (enabled ? 1 : 0))
            throw new InvalidOperationException("Atlas toggle did not persist.");
        Debug.Log($"[Week4] Tile Atlas {(enabled ? "ON (#6)" : "OFF (#1~5)")}. Stop → Play 후 Stats를 측정하세요.");
    }

    public static void VerifyAtlas()
    {
        try { SetAtlas(true); }
        finally { SetAtlas(false); }
        Debug.Log("[Week4Integration] VALIDATED: Atlas V2 ON/OFF persisted; default OFF.");
    }

    public static void ValidateGame()
    {
        var ground = GameObject.Find("CG2 GameMap/Tilemap_Ground").GetComponent<Tilemap>();
        var wall = GameObject.Find("CG2 GameMap/Tilemap_Wall").GetComponent<Tilemap>();
        if (ground.GetUsedTilesCount() != 16 || ground.cellBounds.size != new Vector3Int(60, 60, 1))
            throw new InvalidOperationException("Ground map or tile references are invalid.");
        var rule = AssetDatabase.LoadAssetAtPath<RuleTile>("Assets/CG2Week4/Tiles/wall_rule.asset");
        if (rule == null || rule.m_TilingRules.Count != 16 || rule.m_DefaultSprite == null)
            throw new InvalidOperationException("Wall RuleTile is invalid.");
        wall.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
        var collider = wall.GetComponent<CompositeCollider2D>();
        collider.GenerateGeometry();
        Physics2D.SyncTransforms();
        if (collider.pathCount == 0 || !collider.OverlapPoint(new Vector2(-14.75f, 0.25f)) ||
            collider.OverlapPoint(Vector2.zero))
            throw new InvalidOperationException("Wall collision / spawn opening is invalid.");
        if (Camera.main.GetComponent<CameraFollow>() == null)
            throw new InvalidOperationException("CameraFollow missing.");
        Debug.Log($"[Week4Integration] VALIDATED: 3600 ground cells, 16 wall rules, {collider.pathCount} collider paths; border solid, spawn clear.");
    }
}
