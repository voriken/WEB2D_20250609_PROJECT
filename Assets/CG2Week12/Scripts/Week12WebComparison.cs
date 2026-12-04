#if UNITY_WEBGL && DEVELOPMENT_BUILD && !UNITY_EDITOR
using System;
using System.Linq;
using System.Collections;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The three 30-second runs in the final-report exercise are opt-in on the development build.
public class Week12WebComparison : MonoBehaviour
{
    [Serializable]
    class Result
    {
        public string condition;
        public int frames, overlappingExplosions, lightsChanged, shadowsChanged;
        public double seconds, maxFrameMs, worstFrameAtSeconds;
        public long worstFrameGC;
        public double burstWorstMs, burstWorstAtSeconds;
        public long burstWorstGC = -1;
        public bool hasGC, hasCpu;
        public float[] cpuMaxMs = new float[300];
    }
    readonly Result result = new Result();
    ProfilerRecorder gc, mainThread;
    GameObject explosion;
    Health player;
    double start, last, lastBurst;
    int nextBurst = 10;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!Uri.TryCreate(Application.absoluteURL, UriKind.Absolute, out var url)) return;
        string condition = url.Query.TrimStart('?').Split('&').FirstOrDefault(p =>
            p == "week12bench=A" || p == "week12bench=B" || p == "week12bench=C");
        if (condition == null) return;
        var test = new GameObject("Week 12 Web comparison").AddComponent<Week12WebComparison>();
        test.result.condition = condition.Substring(condition.Length - 1);
        UnityEngine.Random.InitState(12);
    }

    IEnumerator Start()
    {
        yield return null; // Scene spawners build their initial pools in Start.
        player = GameObject.FindWithTag("Player").GetComponent<Health>();
        explosion = Resources.FindObjectsOfTypeAll<ParticleSystem>()
            .FirstOrDefault(ps => ps.name == "FX_Explosion" && !ps.gameObject.scene.IsValid())?.gameObject;
        if (!explosion) { Debug.LogError("Week12 comparison requires the FX_Explosion prefab"); enabled = false; yield break; }
        foreach (var light in FindObjectsByType<Light2D>(FindObjectsInactive.Include))
        {
            if (light.lightType == Light2D.LightType.Global) continue;
            if (result.condition != "A" && light.shadowsEnabled)
            { light.shadowsEnabled = false; result.shadowsChanged++; }
            if (result.condition == "C" && light.enabled)
            { light.enabled = false; result.lightsChanged++; }
        }
        gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread");
        yield return new WaitForSecondsRealtime(3);
        start = last = Time.realtimeSinceStartupAsDouble;
        Debug.Log("WEEK12_START " + result.condition);
    }

    void Update()
    {
        if (start == 0) return;
        var now = Time.realtimeSinceStartupAsDouble;
        var elapsed = now - start;
        // Align the previous frame's allocation counter with the observed frame interval.
        double interval = 1000 * (now - last);
        if (result.frames > 0 && interval > result.maxFrameMs)
        {
            result.maxFrameMs = interval;
            result.worstFrameAtSeconds = elapsed;
            result.worstFrameGC = gc.Valid && gc.Count > 0 ? gc.LastValue : -1;
        }
        if (lastBurst > 0 && last - lastBurst < 1.6 && interval > result.burstWorstMs)
        {
            result.burstWorstMs = interval;
            result.burstWorstAtSeconds = elapsed;
            result.burstWorstGC = gc.Valid && gc.Count > 0 ? gc.LastValue : -1;
        }
        if (mainThread.Valid && mainThread.Count > 0)
        {
            int bin = Mathf.Clamp((int)(elapsed * 10), 0, result.cpuMaxMs.Length - 1);
            result.cpuMaxMs[bin] = Mathf.Max(result.cpuMaxMs[bin], mainThread.LastValue * 0.000001f);
        }
        result.frames++;
        last = now;
        if (player.CurrentHp < player.MaxHp) player.Heal(player.MaxHp);
        if (Time.timeScale == 0 && CG2Pause.IsPaused) Time.timeScale = 1;
        if (elapsed >= nextBurst && nextBurst <= 20)
        {
            for (int i = 0; i < 10; i++)
            {
                var angle = i * Mathf.PI / 5;
                var offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * 1.75f;
                Instantiate(explosion, player.transform.position + offset, Quaternion.identity);
            }
            lastBurst = now;
            result.overlappingExplosions += 10;
            nextBurst += 10;
        }
        if (elapsed < 30) return;
        result.seconds = elapsed;
        result.hasGC = gc.Valid && gc.Count > 0 && result.worstFrameGC >= 0;
        result.hasCpu = mainThread.Valid && mainThread.UnitType.ToString() == "TimeNanoseconds" && result.cpuMaxMs.Any(v => v > 0);
        Debug.Log("WEEK12_RESULT " + JsonUtility.ToJson(result));
        Destroy(gameObject);
    }

    void OnDestroy() { if (gc.Valid) gc.Dispose(); if (mainThread.Valid) mainThread.Dispose(); }
}
#endif
