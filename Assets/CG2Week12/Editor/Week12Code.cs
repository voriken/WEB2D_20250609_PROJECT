using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using C = Week12Common;
using Object = UnityEngine.Object;

/// <summary>
/// 12주차 — 5-2 체크포인트 · (막혔을 때) 단계별 정답 · 되돌리기.
///   정답 메뉴는 단계마다 따로 있다(3단계 폭발 값 · 4단계 = Projectile · EnemyAI 불씨 · 폭발). 1단계 그래프는 정답 메뉴 없이 직접 잇는다.
///   원본 코드는 1-1을 처음 누를 때 Backup에 한 번만 남긴다 — 직접 고친 코드도 '되돌리기'로 돌아온다.
/// </summary>
public static class Week12Code
{
    const string ANSWERS = C.ROOT + "/Editor/Answers";
    const string BACKUP = C.ROOT + "/Backup";

    public static void BackupOnce()
    {
        Directory.CreateDirectory(BACKUP);
        foreach (var t in new[] { C.ENEMY_AI, C.PROJECTILE })
        {
            var bak = $"{BACKUP}/{Path.GetFileName(t)}.bytes";
            if (!File.Exists(bak) && File.Exists(t)) File.Copy(t, bak);
        }
    }

    static string Ok(bool ok, string good, string bad) => ok ? "✓ " + good : "⚠ " + bad;
    static int _warn;
    static string W(bool ok, string good, string bad) { if (!ok) _warn++; return Ok(ok, good, bad); }

    [MenuItem(C.MENU + "5-2. 체크포인트 — 셰이더 · 파티클 · 꼬리 · 사망 연출 · 성능", priority = 52)]
    public static void Checkpoint()
    {
        if (C.Busy("5-2")) return;
        _warn = 0;
        var sb = new StringBuilder("[검증] 5-2 체크포인트 — 12주차\n");
        // 1단계
        var sh = AssetDatabase.LoadAssetAtPath<Shader>(C.GRAPH);
        bool graph = sh != null && !ShaderUtil.ShaderHasError(sh);
        bool polar = Week12Lab.GraphHas(C.GRAPH, "PolarCoordinatesNode"), time = Week12Lab.GraphHas(C.GRAPH, "TimeNode"), sine = Week12Lab.GraphHas(C.GRAPH, "SineNode");
        var c12 = C.Load("c12");
        var circle = GameObject.FindWithTag("Player")?.transform.Find(C.CIRCLE)?.GetComponent<SpriteRenderer>();
        var circleMat = AssetDatabase.LoadAssetAtPath<Material>(C.MATERIAL);
        bool placed = circle && circle.enabled && circle.gameObject.activeInHierarchy && circle.sprite && circleMat
                 && circle.sharedMaterial == circleMat && circleMat.shader == sh
                 && circle.sortingLayerName == "Ground" && circle.sortingOrder == 100;
        sb.AppendLine("        [씬]      " + W(placed, "Player 발밑 마법진 연결", "SampleScene의 마법진 스프라이트·머티리얼·정렬 확인"));
        sb.AppendLine($"        [셰이더]  {W(graph, "SG_MagicCircle 컴파일", "SG_MagicCircle 없음 · 오류 (1-1)")}  {W(polar && time && sine, "Polar · Time · Sine", "Polar · Time · Sine 노드 중 없는 것이 있다")}  {W(c12 == "111", "링 · 마디 · 텍스처 0장 (1-2)", "1-2 검사를 통과하지 못했다")}  {W(C.Load("m1_ok") == "1", "회전 · 맥동 (#1)", "#1 안 했거나 ⚠")}");
        // 2 · 3단계
        var fx = AssetDatabase.LoadAssetAtPath<GameObject>(C.EXPLOSION);
        bool layers = fx != null && Week12Lab.LAYERS.All(n => fx.transform.Find(n)?.GetComponent<ParticleSystem>() != null);
        int[] counts = { 1, 30, 8 };
        bool bursts = layers && Week12Lab.LAYERS.Select((n, i) =>
        {
            var e = fx.transform.Find(n).GetComponent<ParticleSystem>().emission;
            return e.enabled && e.burstCount == 1 && e.GetBurst(0).count.constant == counts[i]
                   && Mathf.Approximately(e.GetBurst(0).time, n == "Smoke" ? 0.05f : 0f);
        }).All(ok => ok);
        var lab = GameObject.Find(C.LAB)?.GetComponent<ParticleSystem>();
        bool labReady = lab && lab.shape.enabled && lab.shape.shapeType == ParticleSystemShapeType.Circle
                        && lab.emission.enabled && lab.emission.rateOverTime.constant == 20 && lab.emission.burstCount == 0
                        && lab.main.loop && lab.main.startLifetime.constant == 1;
        sb.AppendLine($"        [파티클]  {W(labReady, "실험대 Rate 20 · 수명 1", "씬 실험대 설정 확인")}  {W(C.Load("m2") != "", "#2 측정 기록", "#2 미측정")}  {W(layers, "FX_Explosion 층 3개", "폭발의 세 층 확인")}  {W(bursts, "섬광 1 · 파편 30 · 연기 8", "층별 Burst 시각·개수 확인")}  {W(C.Load("m3_ok") == "1", "층마다 다른 시간 (#3)", "#3 미측정 또는 실패")}");
        // 4단계
        var proj = AssetDatabase.LoadAssetAtPath<GameObject>(C.PROJECTILE_PREFAB);
        var trail = proj ? proj.GetComponent<TrailRenderer>() : null;
        var shot = proj ? proj.GetComponent<Projectile>() : null;
        var impact = shot ? new SerializedObject(shot).FindProperty("impactFx")?.objectReferenceValue as ParticleSystem : null;
        bool hitBurst = impact && !impact.main.loop && impact.main.stopAction == ParticleSystemStopAction.Destroy
                        && impact.emission.burstCount == 1 && impact.emission.GetBurst(0).count.constant == 6;
        sb.AppendLine("        [과제]    " + W(hitBurst, "피격 불꽃 6개 · 자동 제거", "Projectile의 impactFx와 Burst 설정 확인"));
        bool clear = C.CodeHas(C.PROJECTILE, ".Clear()");
        var enemy = AssetDatabase.LoadAssetAtPath<GameObject>(C.ENEMY_PREFAB);
        bool embers = enemy && enemy.transform.Find("Embers")?.GetComponent<ParticleSystem>() != null;
        var ai = enemy ? enemy.GetComponent("EnemyAI") : null;
        bool deathFx = ai && fx && new SerializedObject(ai).FindProperty("deathFx")?.objectReferenceValue == fx;
        sb.AppendLine($"        [꼬리]    {W(trail != null, $"Trail Renderer (Time {(trail ? trail.time : 0):0.00})", "Projectile 프리팹에 Trail Renderer 없음")}  {W(clear, "Init에서 Clear()", "Projectile.cs에 Clear() 없음")}  {W(C.Load("m4_ok") == "1", "긴 선 0 · 꼬리가 줄어든다 (#4)", "#4 안 했거나 ⚠")}");
        sb.AppendLine($"        [사망]    {W(embers, "Embers", "Enemy 프리팹에 Embers 없음 (4-2)")}  {W(deathFx, "deathFx = FX_Explosion", "EnemyAI.deathFx 비어 있음 (4-2)")}  {W(C.Load("m5_ok") == "1", "불씨 → 0.8초에 폭발 (#5)", "#5 안 했거나 ⚠")}");
        // 5단계
        string m6 = C.Load("m6_ok");
        sb.AppendLine("        [성능]    " + W(m6 == "1", "Profiler 폭발 비용 · GC Alloc · 동시 100개 이상 (#6)", m6 == "" ? "#6 미측정" : "#6 측정 기준 미달"));
        // 13주차 준비
        var flash = AssetDatabase.LoadAssetAtPath<Material>(C.FX_FLASH_MAT);
        float fmax = flash && flash.HasProperty("_Tint") ? flash.GetColor("_Tint").maxColorComponent : 0;
        sb.AppendLine($"        [13주차]  {(fmax > 1.01f ? $"✓ 섬광 HDR (가장 밝은 채널 {fmax:0.0})" : "ℹ 섬광 Tint가 1 이하 — Bloom이 번지지 않는다")}");
        sb.AppendLine($"        경고 {_warn}개");
        sb.Append("        ── Web 확인 ── File → Build Profiles → Web → Build And Run → 브라우저에서 마법진 · 총알 꼬리 · 폭발이 보이는지");
        C.Save("checkpoint", sb.ToString());
        if (_warn == 0) Debug.Log(sb.ToString()); else Debug.LogWarning(sb.ToString());
    }

    // ────────────────────────────────────────────────────────── 막혔을 때

    static void Put(string target, string answer) => File.WriteAllText(target, File.ReadAllText($"{ANSWERS}/{answer}"));

    [MenuItem(C.MENU + "(막혔을 때) 4단계 정답 코드 — Projectile · EnemyAI", priority = 98)]
    public static void Answer4()
    {
        if (C.Busy("4단계 정답")) return;
        if (!EditorUtility.DisplayDialog("4단계 정답", "Projectile.cs(꼬리)와 EnemyAI.cs(불씨 · 폭발 Instantiate)를 4단계 정답으로 바꿉니다.\n원본은 Assets/CG2Week12/Backup에 있습니다.", "바꾸기", "취소")) return;
        BackupOnce();
        Put(C.PROJECTILE, "Projectile.cs.txt");
        Put(C.ENEMY_AI, "EnemyAI_4.cs.txt");
        var proj = PrefabUtility.LoadPrefabContents(C.PROJECTILE_PREFAB);
        bool had = proj.GetComponent<TrailRenderer>() != null;
        if (!had) { Week12Lab.AddTrail(proj); PrefabUtility.SaveAsPrefabAsset(proj, C.PROJECTILE_PREFAB); }
        PrefabUtility.UnloadPrefabContents(proj);
        AssetDatabase.Refresh();
        Debug.Log($"[막혔을 때] Projectile · EnemyAI → 4단계 정답{(had ? "" : " · Projectile 프리팹에 Trail Renderer(정답 값)도 붙였다")}. 컴파일이 끝나면 4-2 → Play → 4-1 · 4-3");
    }

    // ────────────────────────────────────────────────────────── 되돌리기

    [MenuItem(C.MENU + "되돌리기 — 코드 (EnemyAI · Projectile 원본)", priority = 91)]
    public static void RevertCode()
    {
        if (C.Busy("되돌리기")) return;
        if (!EditorUtility.DisplayDialog("되돌리기", "EnemyAI.cs · Projectile.cs를 12주차 시작 상태로 되돌립니다.", "되돌리기", "취소")) return;
        int n = 0;
        foreach (var t in new[] { C.ENEMY_AI, C.PROJECTILE })
        {
            var bak = $"{BACKUP}/{Path.GetFileName(t)}.bytes";
            if (!File.Exists(bak)) continue;
            File.Copy(bak, t, true); n++;
        }
        AssetDatabase.Refresh();
        Debug.Log(n > 0 ? $"[되돌리기] 코드 {n}개를 12주차 시작 상태로" : "[되돌리기] Backup에 원본이 없다 — 1-1을 누른 적이 없으면 고친 것이 없다");
    }

    [MenuItem(C.MENU + "되돌리기 — 프리팹 · 씬 (꼬리 · 불씨 · 실험대 · 마법진)", priority = 92)]
    public static void RevertAssets()
    {
        if (C.Busy("되돌리기")) return;
        var sb = new StringBuilder("[되돌리기] ");
        var proj = PrefabUtility.LoadPrefabContents(C.PROJECTILE_PREFAB);
        var tr = proj.GetComponent<TrailRenderer>();
        if (tr) { Object.DestroyImmediate(tr); PrefabUtility.SaveAsPrefabAsset(proj, C.PROJECTILE_PREFAB); sb.Append("Projectile Trail 제거 · "); }
        PrefabUtility.UnloadPrefabContents(proj);
        var enemy = PrefabUtility.LoadPrefabContents(C.ENEMY_PREFAB);
        var em = enemy.transform.Find("Embers");
        bool changed = false;
        if (em) { Object.DestroyImmediate(em.gameObject); changed = true; sb.Append("Enemy Embers 제거 · "); }
        var ai = enemy.GetComponent("EnemyAI");
        var p = ai ? new SerializedObject(ai) : null; var prop = p?.FindProperty("deathFx");
        if (prop != null && prop.objectReferenceValue != null) { prop.objectReferenceValue = null; p.ApplyModifiedPropertiesWithoutUndo(); changed = true; sb.Append("deathFx 비움 · "); }
        if (changed) PrefabUtility.SaveAsPrefabAsset(enemy, C.ENEMY_PREFAB);
        PrefabUtility.UnloadPrefabContents(enemy);
        int sceneEnemies = 0;
        foreach (var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
        {
            if (b == null || b.GetType().Name != "EnemyAI") continue;
            var e = b.transform.Find("Embers");
            if (e) { Undo.DestroyObjectImmediate(e.gameObject); sceneEnemies++; }
            var so = new SerializedObject(b); var dp = so.FindProperty("deathFx");
            if (dp != null && dp.objectReferenceValue != null) { dp.objectReferenceValue = null; so.ApplyModifiedProperties(); }
        }
        if (sceneEnemies > 0) sb.Append($"씬의 적 {sceneEnemies}마리 Embers 제거 · ");
        var lab = GameObject.Find(C.LAB);
        if (lab) { Undo.DestroyObjectImmediate(lab); sb.Append(C.LAB + " 제거 · "); }
        var player = GameObject.FindWithTag("Player");
        var circle = player ? player.transform.Find(C.CIRCLE) : null;
        if (circle) { Undo.DestroyObjectImmediate(circle.gameObject); sb.Append(C.CIRCLE + " 제거 · "); }
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        sb.Append("씬을 저장하면 끝 (그래프 · 머티리얼 · FX_Explosion 에셋은 남긴다)");
        Debug.Log(sb.ToString());
    }
}
