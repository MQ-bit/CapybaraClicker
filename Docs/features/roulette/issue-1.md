# 이슈 1. 룰렛 창을 열고 여섯 칸 보상과 남은 횟수 보기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

| 파일 | 내용 |
| --- | --- |
| `Assets/01_Script/Outgame/Roulette/4.Domain/Roulette.cs` | 엔티티 |
| `Assets/01_Script/Outgame/Roulette/4.Domain/IReadOnlyRoulette.cs` | 읽기 전용 약속 |
| `Assets/01_Script/Outgame/Roulette/4.Domain/IRouletteRepository.cs` | 저장소 약속(`Load`만, `Save`는 이슈 2) |
| `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteReward.cs` | 표 한 줄(직렬화용) |
| `Assets/01_Script/Outgame/Roulette/4.Domain/RouletteRewardTableSO.cs` | 보상 표와 검사(ADR-3) |
| `Assets/01_Script/Outgame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs` | 저장소 구현 |
| `Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs` | 매니저 |
| `Assets/01_Script/Outgame/Roulette/2.UseCase/SpinRouletteUseCase.cs` | 유스케이스(`CanExecute`만) |
| `Assets/01_Script/UI/Roulette/UI_RouletteButton.cs`, `UI_RoulettePopup.cs` | 화면 |
| `Assets/01_Script/Tests/Editor/Roulette/` | 테스트 자리 |
| `Assets/07_Data/RouletteRewardTable.asset` | 정의서 3장의 값. 4단계에서 에디터 API로 만든다 |

### 선언 (본문 없음)

```csharp
// ── 4.Domain ──
// 오늘 돌린 횟수와 마지막으로 돌린 날짜를 가진 룰렛 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Roulette : IReadOnlyRoulette
{
    public int DailySpinCount { get; }                  // 하루 횟수(보상 표에서), 1 이상
    public int SpinCount { get; private set; }          // 저장된 횟수, 0~DailySpinCount
    public DateTime? LastSpinDate { get; private set; } // 시각 없는 날짜, 없으면 null

    public Roulette(int dailySpinCount, int spinCount = 0, DateTime? lastSpinDate = null);

    public int GetTodaySpinCount(DateTime today);  // 마지막 날짜가 오늘이면 SpinCount, 아니면 0
    public int GetRemainingCount(DateTime today);  // DailySpinCount - 오늘 돌린 횟수
    public bool CanSpin(DateTime today);           // 남은 횟수 ≥ 1
}

// 룰렛을 읽기만 하는 약속. 위의 프로퍼티 셋과 메서드 셋만 둔다.
public interface IReadOnlyRoulette
{
    int DailySpinCount { get; }
    int SpinCount { get; }
    DateTime? LastSpinDate { get; }
    int GetTodaySpinCount(DateTime today);
    int GetRemainingCount(DateTime today);
    bool CanSpin(DateTime today);
}

// 룰렛 상태를 불러오는 저장소의 약속.
public interface IRouletteRepository
{
    Roulette Load();
}

// 표 한 줄. 종류, 수량, 가중치를 직렬화 필드(_type, _amount, _weight)로 가진다.
[Serializable]
public class RouletteReward
{
    public CurrencyType Type { get; }
    public double Amount { get; }
    public int Weight { get; }
}

// 여섯 칸 보상과 하루 횟수를 가진 기획 값 표. 읽기만 한다.
[CreateAssetMenu(fileName = "RouletteRewardTable", menuName = "CapybaraClicker/Roulette Reward Table")]
public class RouletteRewardTableSO : ScriptableObject
{
    public const int SliceCount = 6;
    public IReadOnlyList<RouletteReward> Rewards { get; }   // _rewards
    public int DailySpinCount { get; }                       // _dailySpinCount
    public Currency GetReward(int slice);                    // slice 0~5
    public static IReadOnlyList<string> Validate(RouletteRewardTableSO table);
}

// ── 5.Repository ──
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    public PlayerPrefsRouletteRepository(string email, int dailySpinCount);
    public Roulette Load();   // 키 {email}_Roulette_SpinCount, {email}_Roulette_LastSpinDate
}

// ── 3.Manager (EditMode 테스트 대상 아님) ──
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    public IReadOnlyRoulette Current { get; }
    public int DailySpinCount { get; }
    public int RemainingCount { get; }   // 읽을 때마다 오늘 날짜를 한 번 읽어 계산
    public bool CanSpin { get; }
    public Currency GetReward(int slice);
    protected override void OnAwake();
}

// ── 2.UseCase (EditMode 테스트 대상 아님) ──
public class SpinRouletteUseCase
{
    public bool CanExecute();   // Execute는 이슈 2
}

// ── UI (EditMode 테스트 대상 아님) ──
public class UI_RoulettePopup : MonoBehaviour
{
    public void Open();
    public void Close();
}

public class UI_RouletteButton : MonoBehaviour { }   // 누르면 창을 연다
```

### 기존 변경

없다. 오늘 날짜는 출석의 `IDateProvider`·`DeviceDateProvider`를 그대로 쓴다(ADR-2).

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Roulette` 생성자 | `dailySpinCount` < 1 | `ArgumentOutOfRangeException` |
| `Roulette` 생성자 | `spinCount` < 0 또는 > `dailySpinCount` | `ArgumentOutOfRangeException`(허용 범위를 메시지에) |
| `Roulette.GetTodaySpinCount`·`GetRemainingCount`·`CanSpin` | 마지막 날짜가 오늘이 아님(과거·미래 모두) | 오늘 돌린 횟수 0으로 본다(시계 조작 방어 없음) |
| `RouletteRewardTableSO.GetReward` | `slice` < 0 또는 > 5 | `ArgumentOutOfRangeException` |
| `RouletteRewardTableSO.Validate` | 표가 null, 줄이 6개가 아님, 수량 ≤ 0(NaN 포함), 가중치 < 1, 종류가 Gold·Gem이 아님, 하루 횟수 < 1 | 틀린 점을 모두 목록으로 돌려준다(비어 있으면 통과) |
| `PlayerPrefsRouletteRepository` 생성자 | 이메일이 null이거나 비었음 | `ArgumentException` |
| `PlayerPrefsRouletteRepository.Load` | 저장값이 없음 | `Roulette(dailySpinCount, 0, null)` |
| `RouletteManager.OnAwake` | `Validate`가 틀린 점을 돌려줌 | 모두 적어 `InvalidOperationException` |
| `RouletteManager.OnAwake` | 로그인한 계정이 없음 | 경고 로그, `LoginScene`을 연다. 저장소 없이 `Roulette(dailySpinCount)`를 든다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: 엔티티가 오늘 날짜를 인자로 받는다(ADR-4). 한 에셋에 여섯 줄, 하루 횟수, `SliceCount` 상수, 정적 `Validate`(ADR-3). 저장 키와 기본값(정의서 4장). 로그인 없음 처리(정의서 6장).
- 내가 추천해 정한 것(사용자 승인):
  - 하루 횟수를 엔티티와 저장소 생성자로 받는다. `issues.md` 이슈 4는 「Manager가 저장소를 만들 때 하루 횟수를 넘긴다」고 했지만, 이슈 1의 `Load`가 이미 `Roulette`를 만들어야 하므로 이슈 1에서 넘긴다. 이슈 4는 깨짐 판단만 더한다.
  - `GetTodaySpinCount`라는 이름: `SpinCount`는 저장값이라 어제 것일 수 있어 「오늘」을 이름에 넣었다.
  - `OnRouletteChanged`는 이슈 1에서 선언하지 않는다. 이슈 1은 창을 열 때만 다시 그리므로 이벤트를 내는 이슈 2에서 더한다.
  - `Weight`는 `int`, `Amount`는 출석과 같이 `double`이다.

## 테스트 시나리오

테스트 자리:
- `Assets/01_Script/Tests/Editor/Roulette/RouletteTests.cs`
- `Assets/01_Script/Tests/Editor/Roulette/RouletteRewardTableTests.cs`
- `Assets/01_Script/Tests/Editor/Roulette/PlayerPrefsRouletteRepositoryTests.cs`

### 정상
- [x] [정상] Roulette 생성자 — 하루 횟수 3, 2회, 마지막 날짜 2026년 1월 15일 15시로 만들면 하루 횟수 3, 2회, 시각 없는 2026년 1월 15일을 가진다
- [x] [정상] Roulette.GetTodaySpinCount — 처음 상태 0회 날짜 없음이면 0을 돌려준다
- [x] [정상] Roulette.GetRemainingCount — 하루 횟수 3이고 처음 상태면 3을 돌려준다
- [x] [정상] Roulette.CanSpin — 처음 상태면 true를 돌려준다
- [x] [정상] Roulette.GetTodaySpinCount — 2회이고 마지막 날짜가 오늘이면 2를 돌려준다
- [x] [정상] Roulette.GetRemainingCount — 하루 횟수 3에 2회이고 마지막 날짜가 오늘이면 1을 돌려준다
- [x] [정상] RouletteRewardTableSO.GetReward — 보상 표 에셋에서 칸 0, 3, 5를 읽으면 젬 1, 젬 5, 젬 30이다
- [x] [정상] RouletteRewardTableSO.DailySpinCount — 보상 표 에셋의 하루 횟수는 3이다
- [x] [정상] RouletteRewardTableSO.Validate — 정의서 3장의 여섯 줄과 하루 횟수 3인 표면 빈 목록을 돌려준다
- [x] [정상] PlayerPrefsRouletteRepository.Load — 저장값이 없는 이메일이면 0회와 날짜 없음을 돌려준다

### 경계
- [x] [경계] Roulette 생성자 — 하루 횟수 3에 0회와 3회면 만들어진다
- [x] [경계] Roulette.CanSpin — 하루 횟수 3에 2회이고 마지막 날짜가 오늘이면 true를 돌려준다
- [x] [경계] Roulette.GetRemainingCount — 하루 횟수 3에 3회이고 마지막 날짜가 오늘이면 0을 돌려준다
- [x] [경계] Roulette.CanSpin — 하루 횟수 3에 3회이고 마지막 날짜가 오늘이면 false를 돌려준다
- [x] [경계] Roulette.GetTodaySpinCount — 3회이고 마지막 날짜가 어제면 0을 돌려준다
- [x] [경계] Roulette.GetRemainingCount — 하루 횟수 3에 3회이고 마지막 날짜가 어제면 3을 돌려준다
- [x] [경계] Roulette.CanSpin — 3회이고 마지막 날짜가 어제 또는 내일이면 true를 돌려준다
- [x] [경계] Roulette.GetTodaySpinCount — 2회이고 마지막 날짜가 오늘 0시일 때 오늘 23시 59분 59초로 물으면 2를 돌려준다
- [x] [경계] RouletteRewardTableSO.Validate — 가중치가 모두 1이고 하루 횟수가 1이면 가중치 합이 100이 아니어도 빈 목록을 돌려준다
- [x] [경계][추가][이미 됨] Roulette.GetTodaySpinCount — 3회이고 마지막 날짜가 내일이면 0을 돌려준다
- [x] [경계][추가][이미 됨] Roulette.GetRemainingCount — 하루 횟수 3에 3회이고 마지막 날짜가 내일이면 3을 돌려준다

### 예외
- [x] [예외] Roulette 생성자 — 하루 횟수 0이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Roulette 생성자 — 하루 횟수 3에 -1회 또는 4회면 ArgumentOutOfRangeException을 던진다
- [x] [예외] RouletteRewardTableSO.GetReward — 칸 -1 또는 6이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] RouletteRewardTableSO.Validate — 줄이 5개 또는 7개면 줄 수가 6이어야 한다는 오류를 돌려준다
- [x] [예외] RouletteRewardTableSO.Validate — 수량이 0 또는 -1인 줄이 있으면 그 칸 번호가 든 오류를 돌려준다
- [x] [예외] RouletteRewardTableSO.Validate — 가중치가 0인 줄이 있으면 그 칸 번호가 든 오류를 돌려준다
- [x] [예외] RouletteRewardTableSO.Validate — 종류가 Count인 줄이 있으면 그 칸 번호가 든 오류를 돌려준다
- [x] [예외] RouletteRewardTableSO.Validate — 하루 횟수가 0이면 하루 횟수 오류를 돌려준다
- [x] [예외] RouletteRewardTableSO.Validate — 표가 null이면 연결되지 않았다는 오류 하나를 돌려준다
- [x] [예외] PlayerPrefsRouletteRepository 생성자 — 이메일이 null이거나 비었으면 ArgumentException을 던진다

## Play로 확인 (시나리오 아님)

- Given 로그인한 새 계정, When `GameScene`에서 `UI_RouletteButton`을 누른다, Then `UI_RoulettePopup`이 열리고 `Amount0`~`Amount5`에 보상 표의 수량(1, 2, 3, 5, 10, 30)이 보인다. 에셋에서 칸 5의 수량을 50으로 바꿔 Play하면 `Amount5`가 50이다(프리팹에 박힌 임시 글자가 아니다). 확인 뒤 30으로 되돌린다.
- Given 룰렛 창이 열린 새 계정, When 글자와 버튼을 본다, Then `RemainingText`는 「남은 횟수: 3/3」, `MessageText`는 「룰렛을 돌려 보세요!」이고 `SpinButton`은 누를 수 있다. (돌리기는 이슈 2에서 연결하므로 이 이슈에서는 누르면 아무 일도 없다.)
- Given 룰렛 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 닫은 뒤 `UI_RouletteButton`을 다시 누르면 다시 열린다.
- Given 룰렛 창이 열렸다, When 창 위를 누른다, Then 카피바라가 맞지 않는다.
- Given 로그인 없이 `GameScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`이 시작된다, When 그냥 둔다, Then 룰렛 창은 자동으로 열리지 않는다.
- Given 보상 표 에셋의 줄을 5개로 줄였다, When `GameScene`을 Play한다, Then 시작할 때 Console에 어떤 규칙을 어겼는지 적힌 예외가 난다. 에셋을 되돌리면 예외 없이 창이 정상으로 열린다.

## 완료 조건 대조

| 이슈의 자동 테스트 완료 조건 | 덮는 시나리오 | 상태 |
| --- | --- | --- |
| 처음 상태면 오늘 0회, 남은 3, 돌릴 수 있다 | 정상 `GetTodaySpinCount` 처음, `GetRemainingCount` 처음, `CanSpin` 처음 | 새 동작 |
| 2회·오늘이면 오늘 2회, 남은 1, 돌릴 수 있다 | 정상 `GetTodaySpinCount` 2회, `GetRemainingCount` 2회, 경계 `CanSpin` 2회 | 새 동작 |
| 3회·오늘이면 남은 0, 돌릴 수 없다 | 경계 `GetRemainingCount` 3회 오늘, `CanSpin` 3회 오늘 | 새 동작 |
| 3회·어제 또는 내일이면 오늘 0회, 남은 3, 돌릴 수 있다 | 경계 `GetTodaySpinCount` 어제, `GetRemainingCount` 어제, `CanSpin` 어제 또는 내일, 경계[추가] `GetTodaySpinCount` 내일, `GetRemainingCount` 내일 | 섞임(추가 2줄은 이미 됨) |
| 오늘 0시와 23시 59분 59초는 같은 날 | 경계 `GetTodaySpinCount` 0시와 23시 59분 59초 | 새 동작 |
| -1회 또는 4회로 만들면 예외 | 예외 생성자 -1회 또는 4회 | 새 동작 |
| 에셋의 칸 0, 3, 5 보상과 하루 횟수 3 | 정상 `GetReward` 에셋, `DailySpinCount` 에셋 | 새 동작 |
| 칸 -1 또는 6이면 예외 | 예외 `GetReward` | 새 동작 |
| 규칙에 맞는 표는 통과(합이 100이 아니어도) | 정상 `Validate` 정의서 값, 경계 `Validate` 가중치 모두 1 | 새 동작 |
| 줄 5개·7개 실패 | 예외 `Validate` 줄 수 | 새 동작 |
| 수량 0·음수 실패 | 예외 `Validate` 수량 | 새 동작 |
| 가중치 0 실패 | 예외 `Validate` 가중치 | 새 동작 |
| 종류가 Gold·Gem이 아니면 실패 | 예외 `Validate` 종류 | 새 동작 |
| 하루 횟수 0 실패 | 예외 `Validate` 하루 횟수 | 새 동작 |
| 표가 연결되지 않으면 실패 | 예외 `Validate` null | 새 동작 |
| 저장값 없는 이메일은 0회, 날짜 없음 | 정상 `Load` 저장값 없음 | 새 동작 |

완료 조건 밖에서 더한 것:
- 정상 `Roulette` 생성자의 값과 시각 버리기: 엔티티가 받은 값을 그대로 들고, 날짜의 시각을 버리는지 확인한다.
- 경계 `Roulette` 생성자 0회와 3회: 예외가 나는 범위의 바로 안쪽이다.
- 예외 `Roulette` 생성자 하루 횟수 0: 시그니처의 실패하는 경우.
- 예외 `PlayerPrefsRouletteRepository` 생성자 이메일 없음: 시그니처의 실패하는 경우(출석과 같다).

뒤 이슈 몫이라 뺀 것:
- 돌리기(`TrySpin`)와 그 뒤의 횟수·날짜: 이슈 2.
- 가중치 합과 굴린 값으로 칸 고르기: 이슈 2.
- 저장(`Save`), 저장 키에 값이 생기는지, 계정별 분리, 문화권: 이슈 2.
- 저장값이 범위 밖(-1회, 4회), 날짜를 읽지 못함, 「0회 ⇔ 날짜 없음」 어김: 이슈 4. 이슈 1의 `Load`는 값이 없을 때만 다룬다.
- 앱 복귀 때 남은 횟수 비교: 이슈 3.
