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
