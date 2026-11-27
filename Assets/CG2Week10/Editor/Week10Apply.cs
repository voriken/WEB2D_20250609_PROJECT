using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class Week10Apply
{
    const string Request = "Library/Week10Apply.request";
    const string Result = "Library/Week10Apply.result.txt";

    static Week10Apply() { EditorApplication.update += Tick; }

    static void Tick()
    {
        if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode) return;
        File.Delete(Request);
        try { Run(); }
        catch (Exception e) { File.WriteAllText(Result, e.ToString()); Debug.LogException(e); }
    }

    public static void Run()
    {
        const string scenePath = "Assets/Scenes/SampleScene.unity";
        var scene = SceneManager.GetSceneByPath(scenePath);
        bool opened = !scene.IsValid() || !scene.isLoaded;
        if (!opened && scene.isDirty)
        {
            Directory.CreateDirectory("Library/Week10ApplyBackup");
            if (!EditorSceneManager.SaveScene(scene, "Library/Week10ApplyBackup/UnsavedSampleScene.unity", true))
                throw new InvalidOperationException("Could not back up unsaved scene changes.");
        }
        if (opened) scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
        var previous = SceneManager.GetActiveScene();
        try
        {
            SceneManager.SetActiveScene(scene);
            Week10Graph.MakeAnswer();
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(Week10Common.GRAPH);
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new Exception("HitFlash shader failed to compile.");
            var material = AssetDatabase.LoadAssetAtPath<Material>(Week10Common.MATERIAL);
            foreach (var property in new[] { "_MainTex", "_FlashColor", "_FlashAmount", "_NormalMap" })
                if (!material.HasProperty(property)) throw new Exception("Missing shader property: " + property);
            var prefab = PrefabUtility.LoadPrefabContents(Week10Common.ENEMY_PREFAB);
            try
            {
                prefab.GetComponent<SpriteRenderer>().sharedMaterial = material;
                PrefabUtility.SaveAsPrefabAsset(prefab, Week10Common.ENEMY_PREFAB);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
            int count = 0;
            foreach (var root in scene.GetRootGameObjects())
                foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
                    if (sr.CompareTag("Player") || sr.CompareTag("Enemy"))
                    {
                        sr.sharedMaterial = material;
                        if (PrefabUtility.IsPartOfPrefabInstance(sr)) PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                        count++;
                    }
            if (count == 0) throw new Exception("No player or enemy found in SampleScene.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new Exception("Could not save SampleScene.");
            AssetDatabase.SaveAssets();
            Week10Code.Checkpoint();
            File.WriteAllText(Result, "SUCCESS\nShader compiled; all four properties present.\nEnemy prefab and " + count + " scene renderers updated.\nSampleScene saved.");
            Debug.Log("[Week10Apply] SUCCESS");
        }
        finally
        {
            if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
