# 이슈 1. 출석 창을 열고 7일 보상 보기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 1, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

| 파일 | 내용 |
| --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | 엔티티 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 읽기 전용 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | 저장소 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IDateProvider.cs` | 날짜 공급 약속 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/DeviceDateProvider.cs` | 기기 날짜 구현(ADR-1) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceReward.cs` | 보상 한 줄(직렬화용) |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | 보상 표와 검사(ADR-2) |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | 저장소 구현 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | 매니저 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 유스케이스 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs`, `UI_AttendanceButton.cs` | 화면(이름은 추천) |
| `Assets/01_Script/Tests/Editor/Attendance/` | 테스트 자리 |
| `Assets/07_Data/AttendanceRewardTable.asset` | 정의서 3장의 7칸 값. 테스트를 받은 뒤 사용자가 Editor에서 만든다 |

### 선언 (본문 없음)

```csharp
// ── 4.Domain ──
// 출석 상태 하나(받은 칸 수, 마지막 수령 날짜)와 읽기 규칙을 가진 엔티티. 규칙은 오늘 날짜를 인자로 받는다.
public class Attendance : IReadOnlyAttendance
{
    public const int DayCount = 7;                 // 한 바퀴의 칸 수

    public int ClaimedCount { get; private set; }  // 0~7
    public DateTime? LastClaimDate { get; private set; } // 시각 없는 날짜, 없으면 null

    public Attendance(int claimedCount = 0, DateTime? lastClaimDate = null);

    public bool CanClaim(DateTime today);
    public int? GetClaimableDay(DateTime today);   // 1~7, 오늘 받았으면 null
    public int GetCheckedCount(DateTime today);
}

// 출석을 읽기만 하는 약속. 상태를 바꾸는 메서드는 넣지 않는다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    bool CanClaim(DateTime today);
    int? GetClaimableDay(DateTime today);
    int GetCheckedCount(DateTime today);
}

public interface IAttendanceRepository
{
    // 저장된 출석 상태를 돌려준다. 값이 없으면 0칸, 날짜 없음이다.
    Attendance Load();
}

public interface IDateProvider
{
    DateTime Today { get; }   // 시각 없는 오늘 날짜
}

public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }   // 기기 시계의 오늘
}

// 보상 한 줄. 종류와 수량을 직렬화 필드로 가진다(UpgradeSpec과 같은 방식).
[Serializable]
public class AttendanceReward
{
    public CurrencyType Type { get; }
    public double Amount { get; }
}

// 7칸 보상 기획 값 표 ScriptableObject. 읽기만 한다.
public class AttendanceRewardTableSO : ScriptableObject
{
    public IReadOnlyList<AttendanceReward> Rewards { get; }

    // day(1~7)칸의 보상.
    public Currency GetReward(int day);

    // 틀린 점을 모두 모아 돌려준다. 비어 있으면 통과다.
    public static IReadOnlyList<string> Validate(AttendanceRewardTableSO table);
}

// ── 5.Repository ──
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);
    public Attendance Load();
}

// ── 3.Manager (EditMode 테스트 대상 아님) ──
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;  // 이슈 1에서는 선언만, 발행은 이슈 2·4

    public IReadOnlyAttendance Current { get; }
    public bool CanClaim { get; }       // 읽을 때마다 오늘 날짜를 한 번 읽어 계산(ADR-3)
    public int? ClaimableDay { get; }
    public int CheckedCount { get; }
    public Currency GetReward(int day);

    protected override void OnAwake();
}

// ── 2.UseCase (EditMode 테스트 대상 아님) ──
public class ClaimAttendanceUseCase
{
    public bool CanExecute();    // Execute는 이슈 2
}
```

### 기존 변경

없다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance` 생성자 | `claimedCount`가 0 미만이거나 7 초과 | `ArgumentOutOfRangeException`(메시지에 허용 범위 0~7) |
| `Attendance.CanClaim` | `LastClaimDate`가 `null`이거나 오늘이 아니다(과거·미래 모두) | `true` |
| `Attendance.CanClaim` | `LastClaimDate`가 오늘이다 | `false` |
| `GetClaimableDay` | 받을 수 없다(오늘 받음) | `null`(상태는 그대로) |
| `GetClaimableDay` | 받을 수 있다 | `ClaimedCount % 7 + 1` |
| `GetCheckedCount` | `ClaimedCount`가 7이고 오늘 받지 않았다(새 바퀴 첫 열람) | `0` |
| `GetCheckedCount` | 그 밖의 모든 경우 | `ClaimedCount` |
| `AttendanceRewardTableSO.GetReward` | `day`가 1~7 밖이거나 표 항목 수가 모자라다 | `ArgumentOutOfRangeException` |
| `AttendanceRewardTableSO.Validate` | `table`이 `null`(연결 안 됨) | 「연결되지 않았습니다」 한 줄이 든 목록 |
| `AttendanceRewardTableSO.Validate` | 항목 수가 7이 아니다 | 「항목 수가 7이어야 합니다(현재 N개)」가 든 목록 |
| `AttendanceRewardTableSO.Validate` | 수량이 0 이하(또는 NaN·무한대)인 항목이 있다 | 칸 번호와 이유가 든 목록 |
| `AttendanceRewardTableSO.Validate` | 종류가 Gold·Gem이 아닌 항목이 있다(예: `Count`) | 칸 번호와 이유가 든 목록 |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 `null`이거나 빈 문자열 | `ArgumentException`(`PlayerPrefsUpgradeRepository`와 같음) |
| `PlayerPrefsAttendanceRepository.Load` | 저장된 값이 없다 | `new Attendance()`(0칸, 날짜 없음) |
| `PlayerPrefsAttendanceRepository.Load` | 값이 깨졌다 | 이슈 5에서 정한다. 이슈 1은 다루지 않는다 |
| `AttendanceManager.OnAwake` | 보상 표 검사에서 틀린 점이 있다 | `InvalidOperationException`(틀린 점을 모두 붙임) |
| `AttendanceManager.OnAwake` | 로그인한 계정이 없다 | 경고 로그, `LoginScene` 열기, 기본 상태(0칸)로 둠 |
| `ClaimAttendanceUseCase.CanExecute` | — | `AttendanceManager.CanClaim`을 그대로 돌려준다 |

### 이슈·PRD가 정한 것과 추천해 정한 것(승인됨)

이슈·PRD가 정한 것:

- 엔티티가 날짜를 인자로 받고 `IDateProvider`를 들지 않는다(ADR-4).
- `DeviceDateProvider`는 `4.Domain`에 두고 Manager가 `Awake`에서 만든다(ADR-1).
- 보상 표 검사는 `AttendanceRewardTableSO`에 둔다(ADR-2).
- Manager가 파생 값을 내어 준다(ADR-3).
- 저장 키는 `{이메일}_Attendance_ClaimedCount`, `{이메일}_Attendance_LastClaimDate`다.
- `Load`는 한 번에 상태를 돌려준다(ADR-6).

추천해 정한 것:

- `Validate`는 던지지 않고 틀린 점의 목록을 돌려준다. Manager가 모아 한 번에 예외로 던진다.
- `LastClaimDate`는 `DateTime?`, 오늘 받을 칸은 `int?`(`null`이면 없음)다.
- 날짜는 시각을 무시하고 `.Date`로만 비교한다. 생성자도 `.Date`로 맞춰 저장한다.
- `ClaimedCount`는 0~7이다. 7칸을 받은 날 7이 되고 다음 수령 때 1로 돌아간다. 생성자가 이 범위를 검사한다.
- `7`은 `Attendance.DayCount` 상수 하나다. 보상 표 검사도 이 값을 쓴다.
- 새 이름 `AttendanceReward`, `GetClaimableDay`, `GetCheckedCount`, `Current`는 `prd.md` 5장 용어를 옮긴 것이다.
- 저장 날짜 형식은 `yyyy-MM-dd` 문자열이다.
- 테스트에서 보상 표는 `ScriptableObject.CreateInstance`와 `JsonUtility.FromJsonOverwrite`로 만든다.
- 보상 값 읽기 테스트는 실제 `AttendanceRewardTable.asset`을 읽는다.
- Manager의 자기 초기화는 `CLAUDE.md`와 `UpgradeManager`를 따라 `Awake` 대신 `OnAwake`에 둔다.

## 테스트 시나리오

테스트 자리:

- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (엔티티)
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs` (보상 표)
- `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` (생성자만. `PlayerPrefs`를 건드리는 `Load`는 EditMode로 확인하지 않는다)

날짜 값은 테스트 안에서 고정한 날짜를 직접 넘긴다. `DateTime.Today`를 쓰지 않는다.

### 정상

- [x] [정상] `Attendance` 생성자 — 3칸과 어제 날짜로 만들면 `ClaimedCount`는 3이고 `LastClaimDate`는 어제다
- [x] [정상] `Attendance.CanClaim` — 0칸이고 날짜가 없으면 `true`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 0칸이고 날짜가 없으면 1을 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 0칸이고 날짜가 없으면 0을 돌려준다
- [x] [정상] `Attendance.CanClaim` — 3칸이고 마지막 수령이 오늘이면 `false`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸이고 마지막 수령이 오늘이면 `null`을 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸이고 마지막 수령이 오늘이면 3을 돌려준다
- [x] [정상] `Attendance.CanClaim` — 3칸이고 마지막 수령이 어제이면 `true`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 3칸이고 마지막 수령이 어제이면 4를 돌려준다
- [x] [정상] `Attendance.GetCheckedCount` — 3칸이고 마지막 수령이 어제이면 3을 돌려준다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 1일차를 읽으면 골드 100이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 3일차를 읽으면 젬 5다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — `AttendanceRewardTable.asset`에서 7일차를 읽으면 젬 100이다
- [x] [정상] `AttendanceRewardTableSO.Validate` — 항목 7개, 수량 모두 0 초과, 종류 Gold 또는 Gem인 표는 빈 목록을 돌려준다
- [x] [정상] `AttendanceRewardTableSO.Validate` — `AttendanceRewardTable.asset`은 빈 목록을 돌려준다

### 경계

- [x] [경계] `Attendance` 생성자 — 0칸과 7칸은 예외 없이 만들어진다
- [x] [경계] `Attendance` 생성자 — 시각이 들어 있는 날짜(예: 14시 30분)를 주면 `LastClaimDate`는 시각이 0시인 같은 날이다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 한참 전 과거(7일 전)이면 `true`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 미래(내일)이면 `true`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 오늘 0시이고 `today`가 오늘 14시 30분이면 `false`를 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 마지막 수령이 미래이면 `ClaimedCount % 7 + 1`을 돌려준다(3칸이면 4)
- [x] [경계] `Attendance.GetClaimableDay` — 7칸이고 마지막 수령이 어제이면 1을 돌려준다(새 바퀴)
- [x] [경계] `Attendance.GetCheckedCount` — 7칸이고 마지막 수령이 어제이면 0을 돌려준다(새 바퀴 첫 열람)
- [x] [경계] `Attendance.GetCheckedCount` — 7칸이고 마지막 수령이 오늘이면 7을 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 7칸이고 마지막 수령이 오늘이면 `null`을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.GetReward` — 1일차와 7일차(양 끝)는 예외 없이 읽힌다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 6개이면 항목 수가 7이어야 한다는 이유가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 항목이 8개이면 항목 수가 7이어야 한다는 이유가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량이 0인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [경계] `AttendanceRewardTableSO.Validate` — 수량이 0보다 아주 조금 큰 항목(0.5)만 있는 표는 빈 목록을 돌려준다

### 예외

- [x] [예외] `Attendance` 생성자 — `claimedCount`가 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `Attendance` 생성자 — `claimedCount`가 8이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — `day`가 0이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — `day`가 8이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] `AttendanceRewardTableSO.GetReward` — 7칸 표에서 `day`가 8이면 던지는 `ArgumentOutOfRangeException`의 메시지에 허용 범위 `1~7`이 든다
- [x] [예외] `AttendanceRewardTableSO.Validate` — `null`을 주면 연결되지 않았다는 한 줄이 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 음수인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 수량이 NaN인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 종류가 `Count`인 항목이 있으면 그 칸 번호가 든 목록을 돌려준다
- [x] [예외] `AttendanceRewardTableSO.Validate` — 항목이 6개이고 수량이 0인 항목도 있으면 두 가지 이유가 모두 목록에 든다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 `null`이면 `ArgumentException`을 던진다
- [x] [예외] `PlayerPrefsAttendanceRepository` 생성자 — 이메일이 빈 문자열이면 `ArgumentException`을 던진다

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager`, `ClaimAttendanceUseCase`, `UI_*`: 싱글톤 MonoBehaviour와 화면이라 EditMode로 확인하지 않는다. 아래 「Play로 확인」에서 확인한다.
- `PlayerPrefsAttendanceRepository.Load`: `PlayerPrefs`를 건드려 EditMode 테스트로 두지 않는다(`PlayerPrefsUpgradeRepository`도 테스트가 없다). 값이 없을 때 0칸으로 시작하는 것은 「Play로 확인」의 새 계정 조건에서 본다.
- `DeviceDateProvider.Today`: 실행 때마다 값이 달라 EditMode로 고정해 확인할 수 없다.

## Play로 확인 (시나리오 아님)

- Given 로그인한 새 계정, When `GameScene`에서 출석 버튼을 누른다, Then 출석 창이 열리고 7칸에 `1일차\n+100 골드`부터 `7일차\n+100 젬`까지 보상 표의 글이 보인다(프리팹에 박힌 임시 글이 아니다).
- Given 출석 창이 열린 새 계정, When 칸을 본다, Then 1일차 칸에 `ReadyBg`와 `Highlight`가 켜지고 나머지 6칸은 아무 표시가 없으며 `Check`와 `DoneCover`는 없다.
- Given 출석 창이 열린 새 계정, When 버튼과 메시지를 본다, Then `ClaimButton`이 활성이고 `MessageText`가 「오늘 출석 보상을 받으세요.」다. (수령 누름은 이슈 2에서 연결하므로 이 이슈에서는 누르면 아무 일도 없다.)
- Given 출석 창이 열렸다, When 화면을 본다, Then `Confetti`, `Sparkle`, `FxGlow`, `FxRays`가 보이지 않는다.
- Given 출석 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 닫은 뒤 출석 버튼을 다시 누르면 다시 열린다.
- Given 로그인 없이 `GameScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`이 시작된다, When 창을 열지 않고 그냥 둔다, Then 출석 창은 자동으로 열리지 않는다.
- Given 보상 표 에셋의 항목을 6개로 줄였다, When `GameScene`을 Play한다, Then 시작할 때 Console에 어떤 규칙을 어겼는지 적힌 예외가 난다. 에셋을 정상 값으로 되돌리면 예외 없이 창이 정상으로 열린다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 0칸·날짜 없음 → 받을 수 있고, 오늘 받을 칸 1, 체크 0 | `CanClaim`·`GetClaimableDay`·`GetCheckedCount`의 0칸 날짜 없음 세 줄 |
| 3칸·마지막 수령 오늘 → 받을 수 없고, 칸 없음, 체크 3 | 마지막 수령이 오늘인 `CanClaim`·`GetClaimableDay`·`GetCheckedCount` 세 줄 |
| 3칸·마지막 수령 어제 → 받을 수 있고, 칸 4, 체크 3 | 마지막 수령이 어제인 `CanClaim`·`GetClaimableDay`·`GetCheckedCount` 세 줄 |
| 마지막 수령이 오늘이 아닌 날짜(과거·미래) → 받을 수 있다 | 경계의 과거(7일 전)와 미래(내일) `CanClaim` 두 줄 |
| 1·3·7일차 보상이 골드 100, 젬 5, 젬 100 | 정상의 `GetReward` 1·3·7일차 세 줄 |
| 항목 7개·수량 0 초과·종류 Gold 또는 Gem → 검사 통과 | 정상의 `Validate` 통과 두 줄(만든 표와 실제 에셋) |
| 항목 6개 또는 8개 → 항목 수 이유로 실패 | 경계의 `Validate` 6개, 8개 두 줄 |
| 수량 0 또는 음수 → 실패 | 경계의 수량 0, 예외의 수량 음수 두 줄 |
| 종류가 Gold·Gem이 아님(`Count`) → 실패 | 예외의 `Validate` 종류 `Count` 한 줄 |
| 보상 표가 연결되지 않음 → 실패 | 예외의 `Validate(null)` 한 줄 |

완료 조건 밖에서 더한 것(시그니처의 경계·예외에서 나온 것):

- `Attendance` 생성자의 값 보관, 0칸·7칸 허용, 시각 제거, -1·8 예외: 시그니처 「실패하는 경우」의 생성자 줄이다.
- 7칸 상태의 `GetClaimableDay`·`GetCheckedCount` 네 줄(어제 받음, 오늘 받음): 같은 읽기 규칙의 경계다. 새 바퀴가 실제로 도는 동작은 이슈 3이지만 규칙은 이 메서드에 이미 들어 있다.
- 오늘 0시와 `today` 14시 30분의 `CanClaim`, 미래 날짜의 `GetClaimableDay`: 날짜 비교 방식(`.Date`)과 시계 조작 허용 규칙의 경계다.
- `GetReward`의 0과 8 예외, `Validate`의 NaN, 수량 0.5 통과, 여러 틀린 점 모으기: 시그니처의 `GetReward`와 `Validate` 줄이다.
- `PlayerPrefsAttendanceRepository` 생성자의 `null`·빈 문자열 예외: 시그니처의 저장소 줄이다.
