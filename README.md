# [프로젝트명] — 웹게임(2D) 기반 그래픽 실습

> 컴퓨터그래픽스(2) | 2026학년도 2학기 | 담당교수: 최도현
> 작성자: 20250609 / 설성찬
> 최종 수정일: 2026-09-11

---

## 목차

1. [프로젝트 개요](#1-프로젝트-개요)
2. [개발 환경](#2-개발-환경)
3. [x 주차 별 세부 내용]
4. [실행 방법](#5-실행-방법)
5. [트러블슈팅 기록](#6-트러블슈팅-기록)
6. [참고 자료](#7-참고-자료)

---

## 1. 프로젝트 개요

| 항목 | 내용 |
|---|---|
| 프로젝트명 | 개쩌는 게임 |
| 장르 | 2D 탑뷰 서바이벌 액션 (Vampire Survivors 스타일) |
| 플랫폼 | Web (WebGL2) |
| 조작 | WASD / 방향키 이동, 자동 공격 |
| 한 줄 소개 | 뱀서라이크 이지만 이번은 다릅니다 |

---

## 2. 개발 환경

| 항목 | 값 |
|---|---|
| Unity 버전 | 6000.5.1f1 |
| Render Pipeline | Universal RP (2D Renderer) |
| Input System | New Input System (Input System Package) |
| UI | TextMesh Pro |
| 웹 빌드 | WebGL 2 (WebGPU 실험적 지원 별도) |

---

## 3. 2주차 — 프로젝트 준비 & 웹 빌드

### 3.1 프로젝트 초기 세팅

- [v] Unity 6000.5.1f1로 2D URP 템플릿 프로젝트 생성
- [v] `2주차_StarterProject.unitypackage` 임포트
- [v] `CG2 Starter → Step 1 → Step 2 → Step 3` 순서로 씬 빌드
- [v] ▶ Play 버튼으로 정상 동작 확인 (WASD 이동, 자동 공격, 적 스폰)

### 3.2 씬 구성 요약

```
Player      SpriteRenderer(Order 2) · Rigidbody2D · CircleCollider2D
            PlayerController · HitReceiver · Health · WeaponController

Enemy       SpriteRenderer(Order 1) · Rigidbody2D · CircleCollider2D
            EnemyAI · HitReceiver · Health

Projectile  SpriteRenderer(Order 3) · Rigidbody2D · CircleCollider2D(Trigger)
            Projectile

Canvas      Screen Space - Overlay · HUD(Script)
            HpBar / ExpBar / ScoreText / LevelText / TimeText / GameOverPanel
```

### 3.3 웹 빌드 확인

- [v] `File → Build Profiles → Web → Build And Run`으로 브라우저 실행 확인
- [v] 빌드 소요 시간: 약 ( )분
- [v] 브라우저 정상 실행 여부: (예/아니오)

**웹 빌드 vs 에디터 Play 차이**

| 항목 | 에디터 Play | 웹 빌드 |
|---|---|---|
| 실행 속도 | 즉시 | 1~3분 |
| 확인 목적 | 로직 테스트 | 실제 브라우저 동작 확인 |

### 3.4 GitHub 업로드 체크리스트

- [v] `.gitignore`에 `Library/`, `Temp/`, `Obj/`, `Build/`, `Logs/`, `UserSettings/` 포함 확인
- [v] `Assets/`, `ProjectSettings/`, `Packages/`는 반드시 포함
- [v] 개별 파일 100MB 초과 여부 확인 (대용량은 Git LFS 고려)

## 4. 실행 방법

### 에디터에서 실행

```
1. Unity 6000.5.1f1로 프로젝트 열기
2. Assets/StarterProject/Scenes/SampleScene 열기
3. ▶ Play 버튼 클릭
```

### 웹 빌드 실행

```
1. File → Build Profiles → Web 선택
2. Build And Run 클릭
3. 브라우저에서 자동 실행 확인
```

---

## 5. 트러블슈팅 기록

> 진행 중 겪은 문제와 해결 과정을 기록하세요 (선택 사항이지만 권장).

| 문제 | 원인 | 해결 방법 |
|---|---|---|
| (예: unitypackage 임포트 실패) | (예: 압축 구조 불일치) | (예: 개별 스크립트 수동 교체) |
| | | |

---

## 6. 참고 자료
- 수업 자료: 2주차 PPT


# Week 3

<p>
<h3>SRP On + Atlas On</h3> <br>
프레임이 안정적이고 성능 효율적인거 같음<br>
<image src="Images/SRP On + Atlas On.png"></image>
</p>

<p>
<h3>SRP Off + Atlas On</h3> <br>
프레임이 안정적인거 같긴 한데 좀 성능이 별로임<br>
<image src="Images/SRP On + Atlas On.png"></image>
</p>

<p>
<h3>SRP On + Atlas Off</h3> <br>
성능이 약간 중간인데 프레임이 이상하게 뜀<br>
<image src="Images/SRP On + Atlas On.png"></image>
</p>

<p>
<h3>SRP Off + Atlas Off</h3> <br>
프레임도 뛰고 성능도 별로임. 개판인듯;<br>
<image src="Images/SRP On + Atlas On.png"></image>
</p>

뭔가 SRP는 성능 좋아지는거고, Atlas는 안정성? 인거같다.

# Week 4 — Tilemap 렌더링 최적화

학번: 20250609 / 이름: 설성찬 / 적용일: 2026-10-02 / 측정일시: 미측정

## 적용 내용

- `wk4`의 코드·에셋 패키지 2개를 적용했다. 현재 프로젝트 버전은 Unity **6000.6.0f1**이다.
- 스프라이트 PPU는 이미 모두 64여서 변경이 필요 없었다. 타일은 32px(0.5유닛), Grid Cell Size는 `(0.5, 0.5, 0)`을 사용한다. 이후 PPU를 통일할 때 값이 변경되면 `Assets/CG2Week4/ppu_backup.json`에 원래 값을 보관한다.
- Sorting Layer 순서는 `Ground → Wall → Default → Entity → FX`이다. 기존 캐릭터·프리팹과 씬 조명의 대상 레이어도 갱신한다.
- `Assets/Scenes/SampleScene.unity`: 60×60 바닥, 16가지 연결 규칙의 벽 RuleTile, TilemapCollider2D와 CompositeCollider2D를 사용한다. 기존 CameraFollow에 맵 경계를 적용해 카메라가 맵 밖으로 나가지 않게 했다.
- `Assets/CG2Week4/TilemapLab.unity`: 측정 전용 씬. 기본값은 80×80, Chunk, Single, Auto이다.
- `CG2 Lab → 4주차 측정` 메뉴에서 타일 전용 Atlas를 켜거나 끈다. #1~5는 끄고 #6만 켠다. 기존 3주차 Atlas와 별도로 관리한다.
- Atlas 끄기는 패킹 대상 목록을 비우는 방식이다. `Include in Build`만 끄면 스프라이트의 Atlas 참조가 남아 `atlasRequested wasn't listened to`가 발생할 수 있으므로, 해당 체크박스를 직접 끄지 않고 위 메뉴를 사용한다.

## 측정 순서와 기록표

1. `Assets/CG2Week4/TilemapLab.unity`를 연다.
2. Game 뷰를 **Fixed Resolution 1920×1080**으로 설정하고 Stats를 켠다. Free Aspect로 측정하지 않는다.
3. Hierarchy의 `TilemapLab`을 선택한다. 공통 조건은 Orthographic Size **7**, Random Seed **20260401**, Show Overlay **끔**이다.
4. 아래 표대로 Inspector를 설정하고 Play한다. 약 2초 이상 기다려 Stats의 Draw Calls(Batches와 구분), SetPass, Tris, FPS를 기록한다. Console에도 120프레임 후 측정값이 출력된다. Draw Calls를 별도로 확인해야 하면 Rendering Profiler/Frame Debugger를 함께 사용한다.
5. 매 조건 사이에 반드시 **Stop → 설정 변경 → Play** 순서를 지킨다. #4의 Manual Culling Bounds는 `(4, 4, 4)`, #5는 Use Sprite Renderers Instead를 켜고 Map Size를 **50**으로 낮춘다.
6. #6은 SpriteRenderer 대조군을 끄고 80×80, Chunk, Mixed, Auto로 복구한 뒤 `Atlas 켜기 (#6 Mixed)`를 실행한다. #3과 비교 후 Atlas를 다시 끈다.

실측 전이다. PDF의 예시 수치는 아래 표에 복사하지 않았다. 버전, 렌더링 설정, 하드웨어에 따라 결과가 달라질 수 있다.

| # | 맵 | 렌더 모드 | 텍스처 | 청크 컬링 | DrawCalls | SetPass | Tris | FPS |
|---|---|---|---|---|---|---|---|---|
| 1 | 80×80 | Chunk | Single | Auto | 미측정 | 미측정 | 미측정 | 미측정 |
| 2 | 80×80 | Individual | Single | Auto | 미측정 | 미측정 | 미측정 | 미측정 |
| 3 | 80×80 | Chunk | Mixed | Auto | 미측정 | 미측정 | 미측정 | 미측정 |
| 4 | 80×80 | Chunk | Single | Manual (4,4,4) | 미측정 | 미측정 | 미측정 | 미측정 |
| 5 | 50×50 | SpriteRenderer | Single | — | 미측정 | 미측정 | 미측정 | 미측정 |
| 6 | 80×80 | Chunk | Mixed + Atlas | Auto | 미측정 | 미측정 | 미측정 | 미측정 |

## 핵심 개념과 추가 분석

Chunk는 타일을 묶어 처리해 렌더링 명령 준비 비용을 줄이는 데 유리하다. Individual은 타일별 정렬이 필요한 경우 사용한다. 화면 밖 청크를 제외하는 컬링과 여러 렌더링 작업을 묶는 배칭은 서로 다른 최적화다.

Full Rect 타일 하나는 삼각형 2개다. 타일 Draw 이벤트의 Tris를 2로 나누면 그려진 타일 수를 추정할 수 있다. 전체 프레임의 Tris에는 화면 출력 등 다른 작업도 포함될 수 있으므로 Frame Debugger에서 타일 이벤트를 확인한다.

- #1 대 #2: Tris가 줄더라도 DrawCalls와 CPU 처리 비용이 늘 수 있다. 실측 후 FPS와 함께 비교한다.
- #1 대 #4: 컬링 경계를 늘렸을 때 화면 밖 청크의 Tris가 늘어나는지 확인한다.
- #1 대 #5: 맵 크기가 다르므로 동일 타일 수의 비교가 아님을 명시한다. 개별 오브젝트 관리 비용도 고려한다.
- #3 대 #6: Atlas로 텍스처를 합쳤을 때 Tris가 비슷한 상태에서 DrawCalls가 줄어드는지 확인한다. 실측 차이와 원인은 측정 후 추가한다.
- SRP Batcher는 CPU 렌더링 상태 처리 비용, Atlas는 텍스처 전환, Tilemap Chunk는 타일 그룹 처리에 영향을 준다. Atlas가 FPS 안정성을 무조건 보장하는 것은 아니다.

## 제출 전 확인

- [ ] 6개 조건의 실측값과 측정일시 입력
- [ ] #1, #2, #6의 Game 뷰 Stats 스크린샷 **3장**을 `Images/Week4/`에 저장하고 여기에 삽입
- [ ] #3과 #6의 실제 차이 분석
- [ ] SampleScene에서 이동·벽 충돌·적 스폰·맵 끝 카메라 정지 확인
- [ ] 변경 사항 검토 후 GitHub에 커밋·업로드

PDF에는 스크린샷 개수가 2장/3장으로 혼재하므로, 명시된 조건 #1·#2·#6의 3장을 준비한다. 현재 스크린샷과 성능 실측은 아직 없으며, GitHub 업로드도 수행하지 않았다.

자동 검증: Unity 배치 모드에서 컴파일 및 씬 생성 성공. 바닥 3,600칸, 벽 RuleTile 규칙 16개, CompositeCollider2D 경로 10개를 확인했다. 외곽 벽 내부 지점은 충돌하고 시작 위치는 비어 있음을 검사했다. 실제 Play 조작과 GPU 성능 측정은 별도 확인이 필요하다.

## 12주차 전투 이펙트

### 실행 방법

이 프로젝트의 `Assets/Scenes/SampleScene.unity`에 12주차 효과를 저장했다. Unity에서 씬을 열고 Play하면 된다. **CG2 Lab → 12주차 → 완성본을 현재 씬에 적용·저장**은 현재 씬에 마법진·실험대·적 사망 효과를 다시 연결할 때 사용한다. **1-1**은 시작 그래프로 되돌리는 메뉴다.

Unity 6000.6.0f1에서 `Assets/Scenes/SampleScene.unity`를 열고 Play를 누른다. 플레이어 발밑에는 회전하는 청록색 마법진이 보인다. 적이 사거리에 들어오면 자동으로 발사한다. 명중하면 파란 불꽃이 짧게 튀고, 적의 체력이 0이 되면 불씨가 올라온 뒤 그 자리에서 폭발한다.

| 대상 | 프로젝트 설정 |
|---|---|
| 마법진 | Sprite Unlit Shader Graph. 반지름 0.8, 폭 0.08, 마디 8개. 회전 0.785 rad/s, 맥동 속도 3 rad/s, 밝기 배율 0.4~1. 발밑 Ground 레이어, 순서 100. |
| 파티클 실험대 | 플레이어 시작점 오른쪽 3유닛. Circle, 초당 20개, 수명 1초, 속도 2, 크기 0.25. |
| 사망 연출 | 0.8초 디졸브 중 적의 Sprite Renderer에서 초당 40개의 불씨를 낸다. 디졸브가 끝나면 섬광 1개, 파편 30개, 연기 8개로 구성된 폭발을 생성한다. 연기는 0.05초 늦게 시작한다. |
| 총알 꼬리 | FX 레이어 순서 −1, 폭 0.12→0, 길이 0.15초, 최소 정점 거리 0.05. 풀에서 꺼낼 때 흔적을 지우고, 충돌하면 몸을 숨긴 뒤 꼬리가 사라질 때 풀에 반환한다. |
| 과제 이펙트 | `FX_ImpactSpark`. 살아 있는 적에게 피해를 준 위치에서 청백색 불꽃 6개를 한 번 방출한다. 수명 0.12~0.22초, 속도 2~3.5, 시작 크기 0.08~0.14, 반경 0.03. 짧은 피격과 큰 사망 폭발을 구분한다. |

### 측정

수업 이펙트는 `CG2 Lab → 12주차`에서 편집 모드로 **1-2, 2-2, 3-2**를 실행하고, Play에서 **1-3, 4-1, 4-3, 5-1**을 각각 실행한다. 한 측정이 끝나면 다음 측정을 시작한다. Play를 멈추고 **5-2**에서 결과를 확인한다. 측정 표는 `Library/CG2Week12/`, 캡처는 `Assets/CG2Week12/Captures/`에 저장된다.

| Profiler 마커 | 확인할 프레임 | 기록할 값 |
|---|---|---|
| `CG2 Impact FX` | Play 중 일반 총알이 명중한 프레임. CPU Usage의 Hierarchy에서 검색 | Calls, Total ms, GC Alloc |
| `CG2 Spawn FX` | 5-1에서 폭발 10개를 동시에 생성한 프레임 | 한 번에 걸린 시간과 GC Alloc, 배열 조회를 추가한 경우와 비교 |

### 원본 SampleScene에서 측정한 결과

Unity 6000.6.0f1 Windows 에디터에서 5-2 체크포인트 경고 0개를 확인했다. 표의 수치는 이 PC에서 기록한 값이다.

| 항목 | 결과 |
|---|---|
| #1 마법진 | 475프레임에서 회전 45.0°/초, 맥동 2.03초, 최저/최고 밝기 비율 0.38 |
| #2 방출 | 초당 20개, 수명 1초일 때 동시 20개. 수명 2초일 때 40개. 단발 Burst 20개는 1.2초에 0개 |
| #3 폭발 | 0.03초에 섬광 1개와 파편 30개, 0.1초에 연기 8개. 0.25초에 섬광 0개, 1초에 연기 8개 |
| #4 총알 꼬리 | 발사 30회 중 10회 재사용. 1유닛을 넘는 선 0개, 퇴장 후 꼬리 평균 154 ms |
| #5 사망 | 디졸브 중 불씨 최대 23개. 사망 뒤 801 ms에 폭발, 동시 파티클 최대 39개. 적 10마리를 동시에 처치한 뒤 2초에 폭발 0개 |
| #6 폭발 10개 생성 | 1회차 평균 4.17 ms·400 B, 2회차 평균 4.39 ms·400 B. 배열을 매번 조회하면 각각 5.09 ms·2,640 B와 5.02 ms·2,640 B. 기본 방식의 최대 동시 파티클은 980개와 971개 |
| 추가 과제 피격 불꽃 | 일반 총알이 적에게 명중한 8프레임에서 `CG2 Impact FX` 8회. 총 2.2427 ms·320 B, 한 번 평균 0.2803 ms·40 B |

### Web 검증

Unity Web 개발 빌드와 일반 빌드 모두 원본 SampleScene으로 생성했다. 시간은 화면 상단 중앙, 점수와 레벨은 오른쪽 상단에 표시된다. 원본 씬을 Play하면 같은 배치로 실행된다.

Chrome 158.0.8127.37, Intel Iris Xe, 창 1024×720에서 같은 장면을 조건별로 30초씩 두 번 측정했다. 각 실행의 10초와 20초 시점에 폭발 10개를 동시에 생성했다. 아래 값은 두 회차 순서이며 GC는 폭발이 겹친 1.6초 구간 중 가장 긴 프레임에서 읽었다.

| 설정 | 평균 FPS (1회 / 2회) | 폭발 구간 최장 프레임 (ms) | 해당 프레임 GC (B) |
|---|---|---|---|
| 기본 조명과 그림자 | 59.9 / 59.9 | 22.0 / 21.0 | 401 / 401 |
| 그림자 끔 | 60.0 / 60.0 | 18.0 / 19.0 | 59 / 71 |
| 그림자와 비전역 조명 끔 | 60.0 / 60.0 | 19.0 / 18.0 | 59 / 59 |

일반 빌드의 전체 폴더는 12,548,450 B(12.55 MB)였다. 새 브라우저 컨텍스트에서 로컬 HTTP 주소를 연 뒤 첫 게임 화면까지 4.39초가 걸렸다. 빌드 폴더는 `Builds/Week12WebFinal`(개발), `Builds/Week12Release`(일반)이다. 개발 빌드에서 `?week12bench=A`, `?week12bench=B`, `?week12bench=C` 조건을 선택해 같은 비교를 반복할 수 있다.

[기말 측정 보고서](Data/Week12/Week12-Report.pdf) · [Web 전투 화면](Data/Week12/web-combat.png) · [일반 빌드 첫 화면](Data/Week12/web-release.png) · [전투 영상](Data/Week12/web-combat.webm) · [에디터 측정 원문](Data/Week12/editor-measurements.txt) · [Web 측정표](Data/Week12/web-measurements.csv) · [Web Profiler 시계열](Data/Week12/web-frame-trace.csv) · [에디터 Profiler 마커 기록](Data/Week12/profiler-frames.csv)
