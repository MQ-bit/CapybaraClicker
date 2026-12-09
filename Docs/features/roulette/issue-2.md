# 이슈 2. 룰렛을 돌려 젬 받기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 2, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없음. 이슈 1에서 만든 파일에 멤버를 더한다.

### 기존 변경

| 파일 | 더하는 것 |
| --- | --- |
| `Assets/01_Script/Outgame/Roulette/4.Domain/Roulette.cs` | `TrySpin` |
| `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteRewardTableSO.cs` | `TotalWeight`, `PickSlice` |
| `Assets/01_Script/Outgame/Roulette/4.Domain/IRouletteRepository.cs` | `Save` |
| `Assets/01_Script/Outgame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs` | `Save` |
| `Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs` | `_repository` 필드, `OnRouletteChanged`, `OnSpun`, `TrySpin` |
| `Assets/01_Script/Outgame/Roulette/2.UseCase/SpinRouletteUseCase.cs` | `Execute` |
| `Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs` | `SpinButton` 연결, DOTween 돌리기, 결과·다 돌림 문구, `_wheel` 필드(Play로 확인) |

### 선언 (본문 없음)

```csharp
// Roulette
public bool TrySpin(DateTime today);            // 남은 횟수가 있으면 SpinCount = 오늘 돌린 횟수 + 1, LastSpinDate = today.Date

// RouletteRewardTableSO
public int TotalWeight { get; }                 // 여섯 줄 가중치 합
public int PickSlice(int roll);                 // roll(0 이상 TotalWeight 미만)을 누적 가중치로 칸 0~5로 바꾼다(ADR-1)

// IRouletteRepository / PlayerPrefsRouletteRepository
void Save(IReadOnlyRoulette roulette);          // 두 값을 함께 적고 PlayerPrefs.Save(). 날짜는 yyyy-MM-dd, InvariantCulture

// RouletteManager
private IRouletteRepository _repository;        // 로그인하지 않았으면 null
public event Action<IReadOnlyRoulette> OnRouletteChanged;
public event Action<int> OnSpun;                // 돌린 칸 번호
public bool TrySpin(out int slice);             // 날짜 한 번 읽기 → Random.Range(0, TotalWeight) → PickSlice → 엔티티 → 저장 → OnRouletteChanged → OnSpun

// SpinRouletteUseCase
public bool Execute();                          // CanExecute → manager.TrySpin(out slice) → CurrencyManager.Add(GetReward(slice))

// UI_RoulettePopup (새 직렬화 필드 하나)
[SerializeField] private RectTransform _wheel;  // Panel/Wheel
```

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Roulette.TrySpin` | 오늘 남은 횟수 0 | `false`, `SpinCount`·`LastSpinDate` 그대로 |
| `RouletteRewardTableSO.PickSlice` | `roll` < 0 또는 ≥ `TotalWeight` | `ArgumentOutOfRangeException`(허용 범위를 메시지에) |
| `PlayerPrefsRouletteRepository.Save` | `roulette`가 null | `ArgumentNullException` (출석과 같다) |
| `RouletteManager.TrySpin` | 오늘 돌릴 수 없음 | `false`, `slice` = -1, 저장·이벤트 없음 |
| `RouletteManager.TrySpin` | 로그인 안 함(저장소 null) | 저장만 건너뛰고 돌린다 (출석과 같다) |
| `SpinRouletteUseCase.Execute` | 돌릴 수 없음 | `false`, 보상 지급 없음 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: Execute 순서와 `bool` 반환, `OnSpun`의 칸 번호(ADR-5). 굴린 값 범위와 예외(ADR-1). DOTween을 팝업 안에 둔다(ADR-8). 3초, 5바퀴, 칸 k는 `-(30+60k) - 1800`도.
- 내가 추천해 정한 것(사용자 승인):
  - `TrySpin(out int slice)`: Manager 안에서 정한 칸을 UseCase가 받아 보상을 줘야 하는데 Execute는 `bool`만 돌려줘야 해서(ADR-5) C# Try 패턴을 쓴다.
  - `TotalWeight`, `PickSlice`: 이슈 1의 `slice`와 말을 맞춘다.
  - 이벤트 순서 `OnRouletteChanged` → `OnSpun`: 반대면 도는 중에 `Refresh`가 버튼을 다시 켠다. 도는 중 변경 이벤트를 미루는 일은 이슈 3이다.
  - 결과 문구의 {종류}는 팝업 안의 private 대응(Gold→골드, Gem→젬)으로 쓴다. 프로젝트에 재화의 한국어 이름이 없다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Roulette/`의 기존 파일 `RouletteTests.cs`, `RouletteRewardTableTests.cs`, `PlayerPrefsRouletteRepositoryTests.cs` 끝에 더한다.

### 정상
- [x] [정상] Roulette.TrySpin — 하루 횟수 3이고 처음 상태에서 오늘 날짜로 돌리면 true를 돌려준다
- [x] [정상] Roulette.TrySpin — 하루 횟수 3이고 처음 상태에서 오늘 날짜로 돌리면 오늘 1회, 마지막 날짜 오늘, 남은 횟수 2가 된다
- [x] [정상] RouletteRewardTableSO.TotalWeight — 가중치가 35, 25, 20, 12, 6, 2인 표면 100이다
- [x] [정상] PlayerPrefsRouletteRepository.Save — 2회와 2026년 3월 5일을 저장하면 이메일이 붙은 횟수 키에 정수 2가 생긴다
- [x] [정상] PlayerPrefsRouletteRepository.Save — 2회와 2026년 3월 5일을 저장하면 이메일이 붙은 날짜 키에 2026-03-05 글자가 생긴다
- [x] [정상] PlayerPrefsRouletteRepository.Load — 2회와 2026년 3월 5일을 저장한 이메일로 불러오면 2회와 2026년 3월 5일이 돌아온다

### 경계
- [x] [경계] Roulette.TrySpin — 하루 횟수 3에 2회이고 마지막 날짜가 오늘일 때 돌리면 true를 돌려준다
- [x] [경계] Roulette.TrySpin — 하루 횟수 3에 2회이고 마지막 날짜가 오늘일 때 돌리면 오늘 3회, 남은 횟수 0, 돌릴 수 없음이 된다
- [x] [경계] Roulette.TrySpin — 3회이고 마지막 날짜가 어제일 때 오늘 날짜로 돌리면 true를 돌려준다
- [x] [경계] Roulette.TrySpin — 3회이고 마지막 날짜가 어제일 때 오늘 날짜로 돌리면 오늘 1회, 마지막 날짜 오늘이 된다
- [x] [경계] Roulette.TrySpin — 처음 상태에서 오늘 15시로 돌리면 마지막 날짜는 시각 없는 오늘이다
- [x] [경계] RouletteRewardTableSO.PickSlice — 가중치 35, 25, 20, 12, 6, 2인 표에서 굴린 값 0, 34, 35, 59, 60, 79, 80, 91, 92, 97, 98, 99면 칸 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5다
- [x] [경계] PlayerPrefsRouletteRepository.Save — 현재 문화권이 ar-SA일 때 2026년 3월 5일을 저장하면 날짜 키에 2026-03-05 글자가 생긴다
- [x] [경계] PlayerPrefsRouletteRepository.Load — 현재 문화권이 ar-SA일 때 저장하고 불러오면 2026년 3월 5일이 돌아온다
- [x] [경계] PlayerPrefsRouletteRepository.Load — 이메일 A로 2회를 저장하고 이메일 B로 불러오면 0회와 날짜 없음이다
- [x] [경계] PlayerPrefsRouletteRepository.Load — 이메일 A로 2회를 저장하고 이메일 B로 불러온 뒤 A로 불러오면 2회다

### 예외
- [x] [예외] Roulette.TrySpin — 하루 횟수 3에 3회이고 마지막 날짜가 오늘일 때 다시 돌리면 false를 돌려준다
- [x] [예외] Roulette.TrySpin — 하루 횟수 3에 3회이고 마지막 날짜가 오늘일 때 다시 돌리면 3회와 마지막 날짜가 그대로다
- [x] [예외] RouletteRewardTableSO.PickSlice — 굴린 값 -1 또는 100이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] PlayerPrefsRouletteRepository.Save — 저장할 룰렛이 null이면 ArgumentNullException을 던진다

## Play로 확인 (시나리오 아님)

- Given 젬 0인 로그인한 새 계정과 열린 룰렛 창, When `SpinButton`을 누른다, Then 판(`Wheel`)이 시계 방향으로 돌다가 감속해 약 3초 뒤 멈추고, `Ring`, `Pin`, `Hub`는 돌지 않는다.
- Given 위 돌리기, When 판이 멈춘다, Then `Pin` 아래 칸의 가운데에 멈추고, HUD 젬이 그 칸의 `Amount` 수만큼 늘어 있으며, `MessageText`는 「젬 {그 수}개를 받았어요!」다.
- Given 위 돌리기, When 판이 도는 동안 본다, Then `SpinButton`과 `CloseButton`을 누를 수 없고 `MessageText`는 비어 있다. 멈춘 뒤 두 버튼을 다시 누를 수 있다.
- Given 위 돌리기, When `RemainingText`를 본다, Then 「남은 횟수: 2/3」이다.
- Given 같은 계정, When 두 번 더 돌린다, Then `RemainingText`는 「남은 횟수: 0/3」, `SpinButton`은 누를 수 없고, `MessageText`는 마지막 결과 문구 그대로다. 창을 닫았다 다시 열면 `MessageText`는 「오늘은 다 돌렸어요. 내일 또 오세요!」다.
- Given 오늘 3번을 다 돌렸다, When Play를 멈췄다가 같은 계정으로 다시 시작해 창을 연다, Then 「남은 횟수: 0/3」과 누를 수 없는 `SpinButton`이 유지되고 젬도 그대로다.
- Given 계정 A로 3번을 다 돌렸다, When Play를 다시 시작해 계정 B로 로그인해 창을 연다, Then B는 「남은 횟수: 3/3」이다. 다시 A로 로그인하면 「남은 횟수: 0/3」이다.
- Given 3번을 다 돌린 계정, When Play를 멈추고 기기 날짜를 다음 날로 바꾼 뒤 다시 시작해 창을 연다, Then 「남은 횟수: 3/3」, 「룰렛을 돌려 보세요!」이고 다시 돌릴 수 있다. 확인 뒤 기기 날짜를 되돌린다.
- Given 여러 계정이나 여러 날에 걸쳐 열 번 넘게 돌렸다, When 멈춘 칸을 본다, Then 매번 같은 칸이 아니다(실제 난수 호출).

## 완료 조건 대조

| 이슈의 자동 테스트 완료 조건 | 덮는 시나리오 | 상태 |
| --- | --- | --- |
| 처음 상태에서 돌리면 성공, 오늘 1회, 날짜 오늘, 남은 2 | 정상 `TrySpin` 처음 true, 처음 상태 | 새 동작 |
| 2회·오늘에서 돌리면 성공, 3회, 남은 0, 돌릴 수 없음 | 경계 `TrySpin` 2회 오늘 true, 상태 | 새 동작 |
| 3회·오늘에서 다시 돌리면 거부, 값 그대로 | 예외 `TrySpin` 3회 오늘 false, 그대로 | 새 동작 |
| 3회·어제에서 돌리면 성공, 오늘 1회, 날짜 오늘 | 경계 `TrySpin` 어제 true, 상태 | 새 동작 |
| 가중치 합 100 | 정상 `TotalWeight` | 새 동작 |
| 굴린 값 12개 → 칸 0~5 | 경계 `PickSlice` 12개 | 새 동작 |
| 굴린 값 -1·100 → 예외 | 예외 `PickSlice` | 새 동작 |
| 저장하면 이메일 키 두 개가 생긴다 | 정상 `Save` 횟수 키, 날짜 키 | 새 동작 |
| 저장한 값을 같은 이메일로 불러온다 | 정상 `Load` 저장 뒤 | 새 동작 |
| 문화권 ar-SA에서도 같은 글자와 날짜 | 경계 `Save` ar-SA, `Load` ar-SA | 새 동작 |
| 이메일 A의 저장이 B에 보이지 않고 A는 그대로 | 경계 `Load` B, A | 새 동작 |
| (유스케이스 순서와 `UnityEngine.Random` 호출) | 없음. 이슈가 Play로 확인한다고 정했다 | — |

완료 조건 밖에서 더한 것:
- 경계 `TrySpin` 15시: 시그니처의 `LastSpinDate = today.Date`(시각을 버린다)를 확인한다.
- 예외 `Save` null: 시그니처의 실패하는 경우(출석과 같다).

뒤 이슈 몫이라 뺀 것:
- 도는 중에 온 변경 이벤트를 멈춘 뒤로 미루기, 앱 복귀 때 변경 이벤트: 이슈 3.
- 깨진 저장값(범위 밖 횟수, 읽지 못하는 날짜, 0회인데 날짜 있음 등)을 처음 상태로 불러오기: 이슈 4.
