using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using C = Week8Common;

/// <summary>8주차 PDF의 편집 모드 실습 값을 현재 게임 씬에 적용한다. 측정 결과는 생성하지 않는다.</summary>
public static class Week8ApplyPdf
{
    const string ProjectilePath = "Assets/StarterProject/Prefabs/Projectile.prefab";
    const string RendererPath = "Assets/Settings/Renderer2D.asset";
    const string WallRulePath = "Assets/CG2Week4/Tiles/wall_rule.asset";
    const string ResultPath = C.ROOT + "/PDF_적용결과.txt";
    static readonly Color GroundColor = new Color32(115, 140, 255, 255);
    static readonly Color EntityColor = new Color32(178, 199, 255, 255);
    static readonly Color WarmColor = new Color32(255, 171, 89, 255);
    static readonly Color LampColor = new Color32(166, 209, 255, 255);

    [MenuItem(C.MENU + "0. PDF 설정 전체 적용", priority = 0)]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[PDF 적용] Play를 멈춘 뒤 실행하세요.");
            return;
        }

        string backup = null;
        int undoGroup = -1;
        try
        {
            Scene scene = SceneManager.GetActiveScene();
            Preflight(scene);
            backup = Backup(scene);
            Undo.IncrementCurrentGroup();
            undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("8주차 PDF 설정 적용");

            // PDF 7~8쪽: 원본을 백업하고 그림을 밝힌 뒤 조명으로 어둠을 만든다.
            Week8Field.Repaint();
            ConfigureAmbient();

            // PDF 11~12쪽: 횃불, 두 가로등, 투사체의 작은 빛.
            ConfigureTorch();
            Week8Lights.MakeLamps();
            foreach (var lamp in GameObject.Find(C.LAMPS).GetComponentsInChildren<Light2D>())
            {
                lamp.color = LampColor;
                SetShadows(lamp, true);
                EditorUtility.SetDirty(lamp);
            }
            ConfigureProjectile();

            // PDF 17~20쪽: 기둥 70칸과 CompositeCollider2D를 쓰는 캐스터.
            Week8Shadow.Pillars();
            ConfigureCaster();

            // PDF 23쪽: 플레이어 자식 랜턴. 비교 키 L/K는 CheckTorch에서 생성한다.
            Week8Lights.Lantern();
            var lantern = C.Named(C.LANTERN);
            lantern.color = WarmColor;
            SetShadows(lantern, true);
            EditorUtility.SetDirty(lantern);
            ConfigureRenderer();
            PlayerSettings.colorSpace = ColorSpace.Linear;

            Verify();
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene), "게임 씬 저장에 실패했습니다.");
            AssetDatabase.SaveAssets();
            WriteResult(scene, backup);
            AssetDatabase.ImportAsset(ResultPath);
            Undo.CollapseUndoOperations(undoGroup);
            SceneView.RepaintAll();
            Debug.Log("[PDF 적용 완료] 환경광 2개 · 횃불 · 가로등 2개 · 투사체 불빛 · 기둥 6개 · Composite 그림자 · 플레이어 랜턴을 적용하고 저장했습니다.\n" +
                      "측정과 영상은 아직 실행하지 않았습니다. 결과: " + ResultPath + "\n적용 전 백업: " + backup);
        }
        catch (Exception ex)
        {
            if (undoGroup >= 0) Undo.CollapseUndoOperations(undoGroup);
            Debug.LogError("[PDF 적용 중단] " + ex.Message +
                (backup == null ? "\n필수 항목을 먼저 준비하세요." : "\n일부 변경이 남아 있을 수 있습니다. 적용 전 백업: " + backup));
            Debug.LogException(ex);
        }
    }

    static void Preflight(Scene scene)
    {
        Require(scene.IsValid() && scene.isLoaded && !string.IsNullOrEmpty(scene.path), "저장된 게임 씬을 여세요 (Assets/Scenes/SampleScene.unity).");
        Require(SceneManager.sceneCount == 1, "게임 씬 하나만 열어 두세요.");
        Require(GameObject.FindWithTag("Player") != null, "Player 태그의 플레이어가 없습니다.");
        var wall = GameObject.Find("Tilemap_Wall");
        Require(wall != null && wall.GetComponent<Tilemap>() != null, "Tilemap_Wall 타일맵이 없습니다.");
        Require(wall.GetComponent<CompositeCollider2D>() != null && wall.GetComponent<TilemapCollider2D>() != null,
            "벽에 TilemapCollider2D와 CompositeCollider2D가 필요합니다 (4주차 설정).");
        foreach (string path in new[] { C.GROUND_PNG, C.WALL_PNG, ProjectilePath, RendererPath, WallRulePath })
            Require(File.Exists(path), "필수 파일이 없습니다: " + path);
        Require(AssetDatabase.LoadAssetAtPath<TileBase>(WallRulePath) != null, "wall_rule 타일을 읽을 수 없습니다.");
        Require(AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath) != null, "Renderer2D 설정을 읽을 수 없습니다.");
        foreach (string name in new[] { "Ground", "Wall", "Default", "Entity", "FX" })
            Require(SortingLayer.layers.Any(layer => layer.name == name), "Sorting Layer가 없습니다: " + name);
        Require(ColliderProviderType() != null, "이 URP 버전의 Composite 그림자 제공자를 찾지 못했습니다.");
    }

    static string Backup(Scene scene)
    {
        string folder = C.BACKUP + "/PDF_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        Directory.CreateDirectory(folder);
        Require(EditorSceneManager.SaveScene(scene, folder + "/BeforePdf.unity", true), "적용 전 씬 백업에 실패했습니다.");
        foreach (string path in new[] { C.GROUND_PNG, C.WALL_PNG, ProjectilePath, RendererPath, "ProjectSettings/ProjectSettings.asset" })
        {
            string dest = folder + "/" + path + ".bytes";
            Directory.CreateDirectory(Path.GetDirectoryName(dest));
            File.Copy(path, dest, false);
        }
        File.WriteAllText(folder + "/복구방법.txt",
            "BeforePdf.unity는 실행 직전 씬의 복사본입니다.\nAssets 및 ProjectSettings 아래 *.bytes는 표시된 원래 경로의 파일 백업입니다.\n" +
            "전체 복구 시 씬과 해당 파일들을 함께 복원하세요. 메타 파일은 교체하지 않습니다.\n원래 씬: " + scene.path, Encoding.UTF8);
        return folder;
    }

    static Light2D Light(string name)
    {
        var light = C.Named(name);
        if (light != null) { Undo.RecordObject(light, "PDF 조명 설정"); return light; }
        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "PDF 조명 만들기");
        return Undo.AddComponent<Light2D>(go);
    }

    static void ConfigureAmbient()
    {
        var ground = Light(C.GROUND_LIGHT);
        var entity = Light(C.ENTITY_LIGHT);
        ground.lightType = entity.lightType = Light2D.LightType.Global;
        ground.enabled = entity.enabled = true;
        ground.blendStyleIndex = entity.blendStyleIndex = 0;
        ground.color = GroundColor;
        ground.intensity = 0.06f;
        entity.color = EntityColor;
        entity.intensity = 0.15f;
        SetLayers(ground, "Ground", "Wall");
        SetLayers(entity, "Default", "Entity", "FX");
        EditorUtility.SetDirty(ground);
        EditorUtility.SetDirty(entity);
    }

    static void ConfigureTorch()
    {
        var torch = C.FindTorch() ?? Light(C.TORCH);
        var mouse = torch.GetComponent("CG2MouseLight");
        if (mouse != null) Undo.DestroyObjectImmediate(mouse);
        Undo.RecordObject(torch.gameObject, "횃불 이름");
        Undo.RecordObject(torch.transform, "횃불 위치");
        Undo.RecordObject(torch, "횃불 설정");
        torch.name = C.TORCH;
        torch.transform.position = new Vector3(-5f, 0f, 0f);
        torch.lightType = Light2D.LightType.Point;
        torch.enabled = true;
        torch.blendStyleIndex = 0;
        torch.color = WarmColor;
        torch.intensity = 2.5f;
        torch.pointLightInnerRadius = 0.5f;
        torch.pointLightOuterRadius = 9f;
        torch.pointLightInnerAngle = torch.pointLightOuterAngle = 360f;
        torch.falloffIntensity = 0.15f;
        C.ApplyToAllLayers(torch);
        C.SetLightSerialized(torch, Light2D.NormalMapQuality.Accurate, 1f, true, 1f, 0.3f);
        SetShadows(torch, true);
        Week8Lights.CheckTorch();
        EditorUtility.SetDirty(torch);
    }

    static void ConfigureProjectile()
    {
        var root = PrefabUtility.LoadPrefabContents(ProjectilePath);
        try
        {
            var child = root.transform.Find("Projectile Glow");
            if (child == null)
            {
                child = new GameObject("Projectile Glow").transform;
                child.SetParent(root.transform, false);
            }
            var light = child.GetComponent<Light2D>() ?? child.gameObject.AddComponent<Light2D>();
            light.enabled = true;
            light.lightType = Light2D.LightType.Point;
            light.blendStyleIndex = 0;
            light.color = new Color(0.45f, 0.9f, 1f);
            light.intensity = 1.5f;
            light.pointLightInnerRadius = 0f;
            light.pointLightOuterRadius = 2.5f;
            light.pointLightInnerAngle = light.pointLightOuterAngle = 360f;
            C.ApplyToAllLayers(light);
            C.SetLightSerialized(light, Light2D.NormalMapQuality.Disabled, 1f, false, 0.75f, 0.3f);
            PrefabUtility.SaveAsPrefabAsset(root, ProjectilePath, out bool success);
            Require(success, "투사체 프리팹 저장에 실패했습니다.");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static Type ColliderProviderType() => typeof(ShadowCaster2D).Assembly.GetType(
        "UnityEngine.Rendering.Universal.ShadowShape2DProvider_Collider2D");

    static void ConfigureCaster()
    {
        var wall = GameObject.Find("Tilemap_Wall");
        var composite = wall.GetComponent<CompositeCollider2D>();
        wall.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
        composite.GenerateGeometry();
        var caster = wall.GetComponent<ShadowCaster2D>() ?? Undo.AddComponent<ShadowCaster2D>(wall);
        Undo.RecordObject(caster, "Composite 그림자 설정");
        caster.castingOption = ShadowCaster2D.ShadowCastingOptions.CastShadow;
        var settings = new SerializedObject(caster);
        Property(settings, "m_ShadowShape2DProvider").managedReferenceValue = Activator.CreateInstance(ColliderProviderType(), true);
        Property(settings, "m_ShadowShape2DComponent").objectReferenceValue = composite;
        var source = Property(settings, "m_ShadowCastingSource");
        int providerIndex = Array.IndexOf(source.enumNames, "ShapeProvider");
        Require(providerIndex >= 0, "그림자 ShapeProvider 설정을 찾지 못했습니다.");
        source.enumValueIndex = providerIndex;
        settings.ApplyModifiedProperties();
        SetLayers(caster, SortingLayer.layers.Select(layer => layer.name).ToArray());
        caster.enabled = false;
        caster.enabled = true;
        EditorUtility.SetDirty(caster);
    }

    static void SetShadows(Light2D light, bool on)
    {
        Undo.RecordObject(light, "PDF 그림자 설정");
        C.SetLightSerialized(light, Light2D.NormalMapQuality.Accurate, 1f, on, 1f, 0.3f);
        var settings = new SerializedObject(light);
        Property(settings, "m_ShadowSoftnessFalloffIntensity").floatValue = 0.5f;
        settings.ApplyModifiedProperties();
    }

    static void SetLayers(UnityEngine.Object target, params string[] names)
    {
        var settings = new SerializedObject(target);
        var property = Property(settings, "m_ApplyToSortingLayers");
        property.arraySize = names.Length;
        for (int i = 0; i < names.Length; i++)
            property.GetArrayElementAtIndex(i).intValue = SortingLayer.NameToID(names[i]);
        settings.ApplyModifiedProperties();
    }

    static void ConfigureRenderer()
    {
        var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(RendererPath);
        var settings = new SerializedObject(renderer);
        Property(settings, "m_LightRenderTextureScale").floatValue = 0.5f;
        Property(settings, "m_MaxLightRenderTextureCount").intValue = 16;
        Property(settings, "m_MaxShadowRenderTextureCount").intValue = 1;
        // Blend Style 0 = Multiply (URP 17.6).
        var blend = Property(settings, "m_LightBlendStyles").GetArrayElementAtIndex(0).FindPropertyRelative("blendMode");
        int multiplyIndex = Array.IndexOf(blend.enumNames, "Multiply");
        Require(multiplyIndex >= 0, "Multiply 블렌드 모드를 찾지 못했습니다.");
        blend.enumValueIndex = multiplyIndex;
        settings.ApplyModifiedProperties();
    }

    static void Verify()
    {
        Require(Mathf.Approximately(C.Named(C.GROUND_LIGHT).intensity, 0.06f), "바닥 환경광 검증 실패");
        Require(Mathf.Approximately(C.Named(C.ENTITY_LIGHT).intensity, 0.15f), "캐릭터 환경광 검증 실패");
        var wall = GameObject.Find("Tilemap_Wall");
        var composite = wall.GetComponent<CompositeCollider2D>();
        Require(composite.shapeCount > 0, "CompositeCollider2D 도형이 0개입니다. 벽 콜라이더 설정을 확인하세요.");
        var source = Property(new SerializedObject(wall.GetComponent<ShadowCaster2D>()), "m_ShadowShape2DComponent");
        Require(source.objectReferenceValue == composite, "Casting Source 검증 실패");
        var tilemap = wall.GetComponent<Tilemap>();
        foreach (var p in Week8Shadow.PILLARS)
            for (int x = 0; x < p[2]; x++)
                for (int y = 0; y < p[3]; y++)
                    Require(tilemap.HasTile(new Vector3Int(p[0] + x, p[1] + y, 0)), "기둥 타일 검증 실패");
        foreach (string name in new[] { C.TORCH, "Street Lamp 1", "Street Lamp 2", C.LANTERN })
        {
            var light = C.Named(name);
            Require(light != null && light.shadowsEnabled && Mathf.Approximately(light.shadowIntensity, 1f), name + " 그림자 검증 실패");
        }
        Require(C.Named(C.LANTERN).transform.parent == GameObject.FindWithTag("Player").transform, "랜턴의 부모가 플레이어가 아닙니다.");
        Week8Lights.CheckAmbient();
        Week8Shadow.Check();
    }

    static void WriteResult(Scene scene, string backup)
    {
        var report = new StringBuilder();
        report.AppendLine("8주차 PDF 씬 설정 적용 결과 — " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        report.AppendLine("씬: " + scene.path);
        report.AppendLine("적용 전 백업: " + backup);
        report.AppendLine("필드: 원본에서 다시 칠하기, 테마 씬 톤 끄기 (테마가 없으면 건너뜀)");
        report.AppendLine("환경광: Ground/Wall RGB 115,140,255 · 0.06 / Default/Entity/FX RGB 178,199,255 · 0.15");
        report.AppendLine("횃불: (-5,0) · RGB 255,171,89 · 2.5 · 반경 0.5/9 · Falloff 0.15");
        report.AppendLine("가로등: (-9,4.5), (9,-4.5) · RGB 166,209,255 · 1.8 · 각도 20/100 · 반경 9");
        report.AppendLine("투사체: 반경 2.5 · 1.5 · 노멀맵/그림자 끔");
        report.AppendLine("기둥: 6개 위치 70칸 · CompositeCollider2D · 도형 수 " + GameObject.Find("Tilemap_Wall").GetComponent<CompositeCollider2D>().shapeCount);
        report.AppendLine("랜턴: Player 자식 · RGB 255,171,89 · 1.8 · 반경 0.5/7 · Falloff 0.15");
        report.AppendLine("횃불/가로등 2개/랜턴: Shadows 켬 · Strength 1 · Softness 0.3 · Shadow Falloff 0.5");
        report.AppendLine("Linear · Multiply · Light Render Scale 0.5 · Light/Shadow Render Textures 16/1");
        report.AppendLine("Play 중 L=조명 비교, K=그림자 비교, WASD=플레이어 이동");
        report.AppendLine();
        report.AppendLine("측정 #1~#6, 전후 캡처, GIF/영상은 이 메뉴에서 실행하지 않습니다.");
        report.AppendLine("PDF의 예시 측정값은 실제 결과로 기록하지 않았습니다.");
        report.AppendLine("#1은 적용 전 상태에서 측정해야 합니다. 적용 후에는 Play 중 1-4/2-4/3-3/4-2/5-1/5-2로 측정과 캡처를 실행할 수 있습니다.");
        File.WriteAllText(ResultPath, report.ToString(), Encoding.UTF8);
    }

    static SerializedProperty Property(SerializedObject settings, string name)
    {
        var property = settings.FindProperty(name);
        Require(property != null, "Unity 직렬화 속성이 없습니다: " + name);
        return property;
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
