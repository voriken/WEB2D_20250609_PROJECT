using System;
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class Week10SmokeCheck
{
    const string Request = "Library/Week10Smoke.request";
    const string Result = "Library/Week10Smoke.result.txt";
    static GameObject target;
    static HitReceiver hit;
    static Material material;
    static int stage;
    static double next;
    static float previousScale;
    static bool previousBackground;
    static bool previousPause;
    static int frame;

    static Week10SmokeCheck() { EditorApplication.update += Tick; }

    static void Check(bool ok, string message) { if (!ok) throw new Exception(message); }
    static float Amount => material.GetFloat("_FlashAmount");

    static void Tick()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (!File.Exists(Request)) return;
        if (!EditorApplication.isPlaying)
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode) EditorApplication.isPlaying = true;
            return;
        }
        if (stage > 0 && (Time.unscaledTimeAsDouble < next || Time.frameCount < frame + 5)) return;
        try
        {
            switch (stage)
            {
                case 0:
                    previousScale = Time.timeScale;
                    previousBackground = Application.runInBackground;
                    previousPause = EditorApplication.isPaused;
                    Application.runInBackground = true;
                    EditorApplication.isPaused = false;
                    Time.timeScale = 0f;
                    target = new GameObject("Week10 smoke check");
                    var sr = target.AddComponent<SpriteRenderer>();
                    sr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Week10Common.MATERIAL);
                    hit = target.AddComponent<HitReceiver>();
                    material = sr.sharedMaterial;
                    Check(material != AssetDatabase.LoadAssetAtPath<Material>(Week10Common.MATERIAL), "Material was not cloned.");
                    hit.OnHit();
                    Check(Amount > .99f, "Hit did not flash immediately.");
                    break;
                case 1:
                    Check(Amount < .001f, "Flash did not finish with timeScale=0.");
                    hit.OnHit();
                    hit.OnHit();
                    Check(Amount > .99f, "Repeated hit did not restart flash.");
                    hit.enabled = false;
                    Check(Amount < .001f, "Disable did not reset flash.");
                    break;
                case 2:
                    Check(Amount < .001f, "Coroutine continued after disable.");
                    hit.enabled = true;
                    hit.OnHit();
                    Check(Amount > .99f, "Re-enabled component failed to flash.");
                    target.SetActive(false);
                    Check(Amount < .001f, "Pool deactivation did not reset flash.");
                    break;
                case 3:
                    target.SetActive(true);
                    Check(Amount < .001f, "Pooled object retained flash.");
                    hit.OnHit();
                    Check(Amount > .99f, "Pooled object failed to flash again.");
                    UnityEngine.Object.Destroy(target);
                    break;
                case 4:
                    Check(material == null, "Cloned material was not destroyed.");
                    Finish("SUCCESS: immediate flash, timeScale=0 recovery, repeated hits, disable cancellation, pool reuse, material cleanup.");
                    return;
            }
            stage++;
            next = Time.unscaledTimeAsDouble + .4;
            frame = Time.frameCount;
        }
        catch (Exception e) { Finish("FAIL: " + e); }
    }

    static void Finish(string result)
    {
        if (target != null) UnityEngine.Object.Destroy(target);
        Time.timeScale = previousScale;
        Application.runInBackground = previousBackground;
        EditorApplication.isPaused = previousPause;
        File.Delete(Request);
        File.WriteAllText(Result, result);
        stage = 0;
        next = 0;
        EditorApplication.isPlaying = false;
        Debug.Log("[Week10SmokeCheck] " + result);
    }
}
