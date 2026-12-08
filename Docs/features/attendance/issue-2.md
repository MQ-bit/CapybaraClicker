# 이슈 2. 오늘 출석 보상 받기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 2, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다. 이슈 1에서 만든 클래스에 멤버를 더한다.

### 기존 변경

```csharp
// ── 4.Domain ──
public class Attendance : IReadOnlyAttendance
{
    // 오늘 받을 수 있으면 ClaimedCount를 ClaimedCount % 7 + 1로, LastClaimDate를 today.Date로 바꾸고 true를 돌려준다.
    public bool TryClaim(DateTime today);
}

public interface IAttendanceRepository
{
    // 받은 칸 수와 마지막 수령 날짜를 함께 저장한다.
    void Save(IReadOnlyAttendance attendance);
}

// ── 5.Repository ──
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 날짜는 yyyy-MM-dd(InvariantCulture)로 쓰고 PlayerPrefs.Save()로 바로 기록한다.
    public void Save(IReadOnlyAttendance attendance);
}

// ── 3.Manager (EditMode 테스트 대상 아님) ──
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 오늘 날짜를 한 번 읽어 수령하고, 저장하고, 변경 이벤트를 한 번 낸다.
    public bool TryClaim();
}

// ── 2.UseCase (EditMode 테스트 대상 아님) ──
public class ClaimAttendanceUseCase
{
    // CanExecute 확인 → 오늘 칸의 보상을 먼저 읽어 둠 → AttendanceManager.TryClaim → CurrencyManager.Add(읽어 둔 보상).
    public bool Execute();
}
```

- `IReadOnlyAttendance`에는 더하지 않는다(상태를 바꾸는 메서드는 넣지 않는다).
- 화면(`UI_AttendancePopup`)의 `ClaimButton` 연결은 시그니처가 아니라 4단계(화면 연결)에서 한다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `Attendance.TryClaim` | 마지막 수령 날짜가 오늘이다(같은 날 두 번째) | `false`, `ClaimedCount`와 `LastClaimDate`는 그대로 |
| `Attendance.TryClaim` | 받을 수 있다 | `true`, `ClaimedCount`는 `ClaimedCount % 7 + 1`, `LastClaimDate`는 `today.Date` |
| `PlayerPrefsAttendanceRepository.Save` | `attendance`가 `null` | `ArgumentNullException` |
| `PlayerPrefsAttendanceRepository.Save` | `LastClaimDate`가 `null` | 날짜 키에 빈 문자열을 쓴다(`Load`가 날짜 없음으로 읽는 값) |
| `PlayerPrefsAttendanceRepository.Save` | 현재 문화권이 무엇이든 | 날짜는 `yyyy-MM-dd`, `InvariantCulture` |
| `AttendanceManager.TryClaim` | 오늘 받을 수 없다 | `false`, 저장과 이벤트 없음 |
| `AttendanceManager.TryClaim` | 저장소가 없다(로그인하지 않음) | 저장만 건너뛴다(`UpgradeManager.TryLevelUp`과 같음) |
| `ClaimAttendanceUseCase.Execute` | `CanExecute`가 `false` | `false`, 아무것도 바꾸지 않음 |

### 이슈·PRD가 정한 것과 추천해 정한 것(승인됨)

이슈·PRD가 정한 것:

- 수령 규칙은 `ClaimedCount % 7 + 1`, 같은 날 두 번째는 거부한다.
- 저장은 두 값을 함께 하고 `PlayerPrefs.Save()`로 바로 기록한다. 날짜는 `yyyy-MM-dd`, `InvariantCulture`다(ADR-6 Consequences: 두 값이 함께 바뀌므로 한 번에 저장).
- Manager는 수령 한 번에 날짜를 한 번만 읽는다(ADR-4).
- 유스케이스 순서는 `CanExecute` → 보상 먼저 읽기 → 출석 기록 → 보상 지급이다.

추천해 정한 것:

- 이름 `TryClaim`은 업그레이드의 `Upgrade.TryLevelUp`, `UpgradeManager.TryLevelUp`을 따랐다.
- `Save`는 상태를 바꾸지 않으므로 `IReadOnlyAttendance`를 받는다.

## 테스트 시나리오

테스트 자리:

- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (`TryClaim`)
- `Assets/01_Script/Tests/Editor/Attendance/PlayerPrefsAttendanceRepositoryTests.cs` (`Save`와 `Load`. 테스트용 이메일의 키는 테스트가 끝나면 지우고, 바꾼 문화권은 되돌린다)
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs` (수령 전에 읽는 보상)

날짜 값은 테스트 안에서 고정한 날짜를 직접 넘긴다. `DateTime.Today`를 쓰지 않는다.

### 정상

- [x] [정상] `Attendance.TryClaim` — 0칸이고 날짜가 없으면 오늘 수령할 때 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 0칸이고 날짜가 없으면 오늘 수령한 뒤 `ClaimedCount`는 1이다
- [x] [정상] `Attendance.TryClaim` — 0칸이고 날짜가 없으면 오늘 수령한 뒤 `LastClaimDate`는 오늘이다
- [x] [정상] `Attendance.TryClaim` — 0칸이고 날짜가 없으면 오늘 수령한 뒤 `CanClaim(오늘)`은 `false`다
- [x] [정상] `Attendance.TryClaim` — 3칸이고 마지막 수령이 어제이면 오늘 수령한 뒤 `ClaimedCount`는 4다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 이메일 `a@test.com`으로 1칸과 2026-03-05를 저장하면 `a@test.com_Attendance_ClaimedCount`는 정수 1이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Save` — 이메일 `a@test.com`으로 1칸과 2026-03-05를 저장하면 `a@test.com_Attendance_LastClaimDate`는 문자열 `2026-03-05`다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 1칸과 2026-03-05를 저장한 뒤 같은 이메일로 불러오면 `ClaimedCount`는 1이다
- [x] [정상] `PlayerPrefsAttendanceRepository.Load` — 1칸과 2026-03-05를 저장한 뒤 같은 이메일로 불러오면 `LastClaimDate`는 2026-03-05다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 1~7일차 수량이 골드 1~7로 모두 다른 표에서, 3칸이고 마지막 수령이 어제인 출석의 오늘 받을 칸으로 읽으면 골드 4다

### 경계

- [x] [경계] `Attendance.TryClaim` — 6칸이고 마지막 수령이 어제이면 오늘 수령한 뒤 `ClaimedCount`는 7이다
- [x] [경계] `Attendance.TryClaim` — 7칸이고 마지막 수령이 어제이면 오늘 수령한 뒤 `ClaimedCount`는 1이다(새 바퀴)
- [x] [경계] `Attendance.TryClaim` — 시각이 든 날짜(오늘 14시 30분)로 수령하면 `LastClaimDate`는 시각이 0시인 오늘이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Save` — 현재 문화권이 `ar-SA`일 때 2026-03-05를 저장하면 날짜 키는 문자열 `2026-03-05`다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 현재 문화권이 `ar-SA`일 때 2026-03-05를 저장하고 불러오면 `LastClaimDate`는 2026-03-05다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로 3칸을 저장한 뒤 이메일 B로 불러오면 `ClaimedCount`는 0이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로 3칸을 저장한 뒤 이메일 B로 불러오면 `LastClaimDate`는 `null`이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 이메일 A로 3칸을 저장하고 B로 불러온 뒤 A로 불러오면 `ClaimedCount`는 3이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Load` — 0칸이고 날짜가 없는 출석을 저장하고 불러오면 `LastClaimDate`는 `null`이다
- [x] [경계] `PlayerPrefsAttendanceRepository.Save` — 0칸이고 날짜가 없는 출석을 이메일 `a@test.com`으로 저장하면 `a@test.com_Attendance_LastClaimDate` 키가 빈 문자열로 있다

### 예외

- [x] [예외] `Attendance.TryClaim` — 1칸이고 마지막 수령이 오늘이면 다시 수령할 때 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 1칸이고 마지막 수령이 오늘이면 다시 수령해도 `ClaimedCount`는 1 그대로다
- [x] [예외] `Attendance.TryClaim` — 1칸이고 마지막 수령이 오늘이면 다시 수령해도 `LastClaimDate`는 오늘 그대로다
- [x] [예외] `PlayerPrefsAttendanceRepository.Save` — `null`을 저장하면 `ArgumentNullException`을 던진다

### EditMode 시나리오를 만들지 않는 것

- `AttendanceManager.TryClaim`, `ClaimAttendanceUseCase.Execute`, `UI_AttendancePopup`의 `ClaimButton`: 싱글톤 MonoBehaviour와 화면이라 EditMode로 확인하지 않는다. 아래 「Play로 확인」에서 확인한다. 유스케이스의 「보상을 기록 전에 읽는다」 순서는 이슈 3의 Play로 확인한다(이슈 2 완료 조건의 괄호).

## Play로 확인 (시나리오 아님)

- Given 골드 0인 로그인한 새 계정과 열린 출석 창, When `ClaimButton`을 누른다, Then HUD 골드가 100이 된다.
- Given 위 수령 직후, When 창을 본다, Then 1일차 칸에 `Check`와 `DoneCover`가 켜지고 `ReadyBg`와 `Highlight`는 꺼진다. 2일차 칸은 아무 표시가 없다. `ClaimButton`은 비활성이고 `MessageText`는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 위 수령 직후, When 창을 닫지 않고 본다, Then 체크, 버튼, 메시지가 수령 즉시 함께 바뀌어 있다.
- Given 오늘 수령을 마쳤다, When 비활성인 `ClaimButton`을 누르려 한다, Then 눌리지 않고 골드는 늘지 않는다.
- Given 오늘 수령을 마쳤다, When Play를 멈췄다가 같은 계정으로 다시 시작해 창을 연다, Then 1일차 체크와 비활성 버튼이 유지되고 골드도 100 그대로다.
- Given 수령 순간, When 화면을 본다, Then 수령 연출(`Confetti` 등)은 나타나지 않는다.
- Given 계정 A로 수령을 마쳤다, When Play를 다시 시작해 다른 계정 B로 로그인해 출석 창을 연다, Then B는 처음 출석(1일차가 오늘 받을 칸, 버튼 활성)이다. 다시 A로 로그인하면 A의 1일차 체크가 유지돼 있다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 처음 출석 → 수령하면 `ClaimedCount` 1, `LastClaimDate` 오늘, 더 받을 수 없음 | 정상의 `TryClaim` 0칸 날짜 없음 네 줄 |
| 오늘 이미 수령 → 같은 날 다시 수령하면 거부, 두 값 그대로 | 예외의 `TryClaim` 1칸·오늘 세 줄 |
| `a@test.com`으로 1칸·2026-03-05 저장 → 두 키가 정수 1과 `2026-03-05` | 정상의 `Save` 두 줄 |
| 위처럼 저장 → 같은 이메일로 불러오면 같은 값 | 정상의 `Load` 두 줄 |
| 문화권 `ar-SA` → 같은 `yyyy-MM-dd` 문자열로 저장되고 같은 날짜로 돌아옴 | 경계의 `ar-SA` 두 줄 |
| 이메일 A로 3칸 저장 → B는 0칸·날짜 없음, A는 3칸 | 경계의 이메일 A·B 세 줄 |
| 3칸 → 수령 전에 읽는 오늘 칸의 보상은 4일차 보상 | 정상의 `GetReward` 수량이 모두 다른 표 한 줄 |

완료 조건 밖에서 더한 것(시그니처의 경계·예외에서 나온 것):

- `TryClaim`의 3칸→4, 6칸→7, 7칸→1, 시각 제거: 수령 규칙 `ClaimedCount % 7 + 1`과 `today.Date`의 경계다. 7칸→1이 새 바퀴로 화면에 나오는 것은 이슈 3이다.
- `Save`의 날짜 없음 저장과 `null` 예외: 시그니처 「실패하는 경우」의 `Save` 줄이다.
