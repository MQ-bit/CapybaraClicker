# 이슈 4. HUD `RedDot`과 앱 복귀 갱신 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 4, `prd.md`(ADR-5). 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다.

### 기존 변경

- `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` — 마지막으로 확인한 「받을 수 있는가」를 기억하고, 앱 복귀 때 다시 판정한다.

```csharp
// 마지막으로 확인한 「오늘 받을 수 있는가」. 앱 복귀 때 이 값과 비교해 달라졌을 때만 알린다(ADR-5).
private bool _lastCanClaim;

// 앱이 앞으로 돌아오면 오늘 날짜로 다시 판정한다.
private void OnApplicationFocus(bool hasFocus);
```

- `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` — `RedDot`을 켜고 끈다. 변경 이벤트 구독은 `Start`, 해제는 `OnDestroy`에서 `null` 확인 뒤에 한다. 시작할 때 현재 값으로 한 번 맞춘다.

```csharp
[SerializeField] private GameObject _redDot;
```

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `AttendanceManager.OnApplicationFocus` | `hasFocus`가 `false`(뒤로 감) | 아무 일 없음 |
| `AttendanceManager.OnApplicationFocus` | 초기화 전(`_attendance`가 없음) | 아무 일 없음 |
| `AttendanceManager.OnApplicationFocus` | 받을 수 있는 상태가 `_lastCanClaim`과 같다(같은 날, 시작 때, Game 뷰 포커스) | 아무 일 없음 |
| `AttendanceManager.OnApplicationFocus` | 받을 수 있는 상태가 달라졌다 | `_lastCanClaim`을 바꾸고 `OnAttendanceChanged`를 한 번 낸다 |
| `AttendanceManager.TryClaim` | 수령했다 | `_lastCanClaim`을 `false`로 맞춘다(같은 날 복귀 때 다시 알리지 않게) |

### 이슈·PRD가 정한 것과 추천해 정한 것(승인됨)

이슈·PRD가 정한 것:

- 앱 복귀는 `AttendanceManager`가 `OnApplicationFocus`로 감지하고, 받을 수 있는 상태가 달라졌을 때만 변경 이벤트를 한 번 낸다(ADR-5). 열린 창은 같은 이벤트로 갱신된다.
- 날짜를 옮기는 확인 도구는 넣지 않는다.
- 앱이 계속 앞에 있는 채로 자정을 넘기는 경우는 갱신되지 않아도 된다(허용된 한계).

추천해 정한 것:

- `RedDot`은 매니저의 `CanClaim`을 읽어 켜고 끈다. 값을 읽고 이벤트를 구독하는 일이라 매니저를 바로 쓴다(`outgame.md`).
- EditMode 시나리오가 없어 Red와 Green은 건너뛰고 4단계(화면 연결)에서 만든다(승인됨).

## 테스트 시나리오

없다. 이 이슈에는 EditMode로 확인할 새 규칙이 없다. 「받을 수 있는가」를 날짜별로 판정하는 규칙은 이슈 1과 3의 테스트가 다루고, 앱 복귀 감지와 이벤트는 MonoBehaviour 안의 동작이라 아래 Play로 확인한다(ADR-5, ADR-6).

## Play로 확인 (시나리오 아님)

기기 날짜는 시스템 시계를 바꿔서 확인한다. 날짜를 옮기는 도구는 넣지 않는다.

- Given 오늘 아직 수령하지 않은 계정, When `GameScene`이 시작된다, Then HUD 출석 버튼에 `RedDot`이 켜져 있다.
- Given `RedDot`이 켜져 있다, When 출석 창에서 수령한다, Then `RedDot`이 꺼진다.
- Given 오늘 수령을 마쳐 `RedDot`이 꺼져 있다, When 기기 날짜를 다음 날로 바꾸고 앱 창에서 다른 창으로 갔다가 돌아온다, Then `RedDot`이 한 번 켜진다(깜박이거나 두 번 갱신되지 않는다).
- Given 출석 창이 열려 있고 오늘 수령을 마친 상태, When 기기 날짜를 다음 날로 바꾸고 앱 포커스를 잃었다가 돌아온다, Then 열려 있는 창이 `RedDot`과 같은 시점에 갱신되어 새 오늘 받을 칸이 켜지고 `ClaimButton`이 활성이며 메시지가 기본 문구가 된다.
- Given 같은 날, When 앱 포커스를 잃었다가 돌아온다, Then `RedDot`과 창에 아무 변화가 없다(불필요한 갱신이 없다).
- Given Play를 시작한다, When 시작 때나 에디터에서 Game 뷰의 포커스가 바뀐다, Then 불필요한 갱신이나 오류가 나지 않는다.
- Given 출석 창을 연 채 앱이 계속 앞에 있고 그 사이 날짜가 바뀌었다, When 화면을 본다, Then 화면이 갱신되지 않아도 된다(허용된 한계). 이때 `ClaimButton`을 누르면 오늘 날짜로 다시 판정해 받을 수 있으면 수령되고 이미 받았으면 막힌다.
- Given 날짜가 바뀐 뒤 창을 닫았다 다시 연다, When 창이 열린다, Then 현재 값으로 맞는다.
- Given 세로 화면(1080×2400), When HUD를 본다, Then `RedDot`이 출석 버튼 위에서 잘리거나 겹치지 않는다.

## 완료 조건 대조

이슈 4에는 EditMode 완료 조건이 없어 대조할 시나리오가 없다. 판정 규칙은 이슈 1·3의 `CanClaim` 테스트가 지킨다.
