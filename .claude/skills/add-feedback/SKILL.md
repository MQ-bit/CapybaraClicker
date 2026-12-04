---
name: add-feedback
description: IFeedback을 구현하는 새 피드백(연출) 컴포넌트를 추가할 때 쓴다. "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기", "맞을 때 OO 연출 넣어줘"처럼 카피바라가 맞을 때 재생되는 연출을 새로 만들어 달라는 요청에 쓴다.
---

# add-feedback

카피바라가 맞을 때 `FeedbackContainer`가 재생하는 연출 컴포넌트를 하나 추가한다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/Ingame/FeedBack/IFeedback.cs`, `FeedbackContainer.cs`
- 같은 폴더의 기존 피드백: `FlashFeedback.cs`, `ScaleFeedback.cs`, `SoundFeedback.cs`
- `Assets/01_Script/Ingame/Click/ClickInfo.cs` (`Play`가 받는 값)

폴더 이름은 `FeedBack`(B 대문자)이고, 인터페이스 메서드는 `Play(ClickInfo clickInfo)`다.

## 작업 순서

1. `Play`의 매개변수 `ClickInfo`(`Damage`, `HitPosition`, `ClickType`)로 새 연출을 만들 수 있는지, 어떤 참조(컴포넌트, 프리팹, 카메라 등)와 조절값이 필요한지 확인한다.
2. Capybara, FeedbackContainer, IFeedback, CurrencyManager·UpgradeManager나 기존 피드백을 바꿔야 한다면, 파일을 만들기 전에 멈추고 무엇을 왜 바꿔야 하는지 사용자에게 알린다. 새 스크립트가 하나 더 필요하거나, 새 프리팹이 필요하거나, 프리팹을 고쳐야 할 때도 같은 방식으로 멈춘다. 대미지 숫자는 기존 `Assets/02_Prefab/Ingame/DamageFloater` 프리팹을 `[SerializeField]` 칸으로 받는다.
3. `Assets/01_Script/Ingame/FeedBack/`에 `<이름>Feedback.cs` 파일 하나만 만든다. `.meta`는 Unity가 만든다.
4. 서식 검사를 돌린다.
   ```sh
   dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn
   ```
   서식 오류가 나면 고치고 다시 돌린다.
5. Unity Editor가 연결돼 있으면 다시 컴파일하고 Console을 확인한다.
   ```sh
   unity recompile
   unity command console get
   ```
   연결이 없거나 명령이 실패하면 "컴파일 미확인"으로 보고한다. 컴파일됐다고 추측해서 적지 않는다.

## 구현 규칙

- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백, Capybara, CurrencyManager, UpgradeManager를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 두고 `[Header]`로 묶는다.
- 고정된 참조는 `Awake`에서 한 번 찾는다. 자기 컴포넌트가 필요하면 `[RequireComponent]`를 붙인다.
- 고정된 같은 대상(자기 Transform, 카메라 등)에 Tween을 다시 시작할 때는 `DOKill()`로 이전 Tween을 끊고, `Awake`에서 기억한 기준값으로 되돌린 뒤 시작한다(`ScaleFeedback`, `FlashFeedback` 참고).
- 맞을 때마다 새로 만드는 오브젝트(대미지 숫자 등)는 오브젝트마다 Tween을 따로 갖게 하고, 이전 오브젝트의 Tween은 끊지 않는다. `Instantiate`로 만들고 `Destroy`로 지운다. 오브젝트 풀링은 범위 밖이므로 넣지 않는다.
- 카메라처럼 Capybara 밖에 있는 대상을 움직일 때도 컴포넌트는 Capybara 계층 안에 붙인다(`FeedbackContainer`가 자식까지만 찾는다). 대상은 `Awake`에서 찾는다(예: `Camera.main`).
- Inspector에서 채워야 하는 필수 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError(..., this)`로 어느 칸이 비었는지 알린다.
- 씬과 프리팹은 건드리지 않는다. 붙이고 연결하는 일은 사용자에게 안내한다.
- CLAUDE.md의 코드 규칙을 따른다: `_camelCase` private 필드, Unity 메서드에도 `private`, 중괄호는 새 줄, 클래스 위에 한 줄 설명과 메서드 안 단계마다 한국어 주석.

## 보고할 것

- 새로 만든 파일 경로, 기존 파일을 바꿨는지 여부(바꾸지 않았어야 한다)
- 서식 검사 결과, Console 확인 여부(확인했으면 오류 수, 못 했으면 "컴파일 미확인")
- 붙일 오브젝트(보통 Capybara 프리팹이나 그 자식 `Visual`, `FeedbackContainer`가 자식까지 찾는다), Inspector에서 연결할 칸, Play에서 카피바라를 눌렀을 때 보일 동작
