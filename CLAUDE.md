# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 `Assets/00_Scene`의 `LoginScene`(빌드 0번)과 `GameScene`(빌드 1번) 둘이다. 게임은 `LoginScene`에서 시작한다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 룰렛, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | Gold, Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 `Assets` 아래의 번호 폴더에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab` 아래 Ingame(Stage, Capybara, Duck, DamageFloater, HitEffect)과 UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다.
- `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---` 네 묶음이다. 새 오브젝트는 맞는 묶음 아래에 둔다. 단, 씬이 바뀌어도 남는 `AccountManager`는 `DontDestroyOnLoad`를 쓰므로 `LoginScene`의 루트에 둔다.
  - Main Camera와 Global Light 2D는 묶음 밖, BGM은 Manager 아래, EventSystem은 UI 아래에 둔다.
  - Stage, Capybara, Duck 프리팹은 `--- Game ---` 아래에 둔다.
  - Capybara는 루트에 Box Collider 2D, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다.

## UI

- 제공된 UI 프리팹과 자식 이름을 그대로 쓴다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 쓴다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 LILITAONE-REGULAR와 ONE-Mobile-POP SDF 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System(`com.unity.inputsystem`)만 쓴다. 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 `InputSystemUIInputModule`을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드는 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에는 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

함수를 나눌 때:

- 재사용하지 않는 코드는 과하게 추상화하지 않는다. 메서드를 나누더라도 원래 메서드에서 1~2단계 깊이까지만 분리한다.

## 싱글톤 설계

### 언제 쓰나

- 게임 전체에서 하나만 있어야 하고, 여러 곳에서 같은 상태를 봐야 하는 것만 싱글톤으로 만든다. 지금 대상은 CurrencyManager(재화)와 UpgradeManager(업그레이드·파워)이고, 이후 계정·저장, 출석처럼 게임 전체 상태를 가진 매니저만 추가한다.
- 씬 안에서 서로 참조할 수 있는 오브젝트(Capybara, Duck, UI 프리팹)는 싱글톤으로 만들지 않는다. 인스펙터 참조나 `FindAnyObjectByType`으로 연결한다.
- 편해서 싱글톤으로 만들지 않는다. 새로 만들기 전에 기존 매니저가 맡을 일인지 먼저 본다.

### 무엇을 맡기나

- 싱글톤은 상태와 규칙을 가진다. 연출, UI 갱신, 입력 처리는 넣지 않는다. 예: CurrencyManager는 골드를 더하고 쓸 수 있는지 판단하고, 화면에 숫자를 그리는 일은 HUD가 한다.
- 상태는 private으로 두고 읽기 프로퍼티와 의도가 드러나는 메서드(`Add`, `TrySpend`)로만 바꾼다. 바깥에서 값을 직접 대입하게 열지 않는다.
- 규칙(0 이하 무시, 모자라면 실패)은 호출하는 쪽이 아니라 싱글톤 안에서 한 번만 검사한다.

### 의존 방향

- 매니저는 UI를 몰라야 한다. 매니저 코드에 UI 클래스, TextMeshPro, uGUI 타입을 쓰지 않고, UI를 필드로 들고 있거나 찾아서 부르지 않는다.
- Ingame·Outgame·UI 코드가 싱글톤을 부른다. 싱글톤은 Ingame 오브젝트(Capybara, Duck)도 직접 알지 않는다.
- 상태가 바뀐 것은 `event Action`을 쓰는 옵저버 패턴으로 알린다. 매니저는 값을 바꾼 뒤 이벤트만 발생시키고, UI가 구독해서 스스로 갱신한다.
  - 예: CurrencyManager의 `public event Action<Currency> OnCurrencyChanged;`를 UI_Currency가 구독해 `Refresh`한다.
  - UI는 `Update`에서 매 프레임 값을 다시 그리지 않고, 이벤트가 올 때만 갱신한다.
  - 구독은 `Start`에서 하고 처음 한 번 직접 갱신한다. 해제는 `OnDestroy`에서 하며, 매니저가 먼저 사라졌을 수 있으니 `Instance`가 null인지 확인한다.
- 싱글톤끼리 서로 부르는 것은 한 방향만 허용한다. 서로를 부르게 되면 역할을 다시 나눈다.

### 생명주기

- 싱글톤은 `Core/SingletonBehaviour<T>`를 상속하고, GameScene의 `--- Manager ---` 아래에 미리 배치한다. 코드에서 자동 생성하지 않는다.
- 자식의 자기 초기화는 `protected override void OnAwake()`에 둔다. `SingletonBehaviour`의 `Awake`가 살아남은 인스턴스에서만 한 번 부르므로 `base` 호출이나 `Instance` 확인이 필요 없다.
- `Awake`·`OnDestroy`를 직접 override해야 하면 `private` 대신 `protected override`로 쓰고 `base`를 먼저 호출한다. `Awake`의 초기화 코드는 `if (Instance != this) return;` 뒤에 둔다.
- 싱글톤 오브젝트에는 그 매니저 하나만 붙인다. 중복으로 생기면 GameObject째 파괴된다.
- 다른 클래스는 `Start`부터 `Instance`를 쓴다. 자기 초기화는 `Awake`, 남과의 연결은 `Start`에서 한다.
- 씬이 하나이므로 `DontDestroyOnLoad`는 쓰지 않는다.

## 인게임 구조

인게임 코드(`Assets/01_Script/Ingame`)를 만들거나 고치기 전에 `.claude/rules/ingame.md`를 읽고 따른다.

## 아웃게임 구조

아웃게임 코드(`Assets/01_Script/Outgame`, `Assets/01_Script/UI`)를 만들거나 고치기 전에 `.claude/rules/outgame.md`를 읽고 따른다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.
- C# 파일을 만들거나 고친 뒤에는 `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 돌려 통과시킨다.
- `4.Domain`이나 명세 코드를 고친 뒤에는 EditMode 테스트를 돌려 모두 통과해야 끝난 것이다. 테스트가 실패하면 테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다.
- 자동 테스트는 EditMode만 쓰고 `Assets/01_Script/Tests/Editor`에 둔다. PlayMode 테스트는 쓰지 않으며, EditMode로 확인할 수 없는 것은 Play에서 확인한다.

## TDD 이슈 사이클

`docs/features/{기능}/issues.md`의 이슈는 한 이슈씩 이 순서로 만든다. N은 이슈 번호다.

1. `/test-scenarios N`: 시그니처와 테스트 시나리오를 정한다 (Skill)
2. `/tdd-red N`: 실패하는 테스트와 stub을 쓴다 (Skill)
3. `/tdd-green N`: 테스트가 모두 통과하는 만큼만 구현한다 (Skill)
4. 화면 연결과 Play 확인: Green이 만들지 않은 화면을 연결하고, 「Play로 확인」 완료 조건은 사람이 Play에서 본다
5. `ac-verifier` 에이전트: 완료 조건을 따로 검증한다. 테스트 통과가 완료 조건 충족은 아니다
6. `/tdd-refactor N`: 테스트를 지키며 구조를 고친다. 테스트가 깨지면 바로 되돌린다
7. 커밋

단계마다 사람이 결과를 본다. 사람이 부르지 않은 다음 단계를 스스로 시작하지 않는다.
완료 조건 검증이나 Play에서 빠진 곳이 나오면, EditMode 테스트로 확인할 수 있는 것은 실패하는 테스트부터 더한다(2단계로 돌아간다).
