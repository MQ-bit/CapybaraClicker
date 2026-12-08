# 이슈 3. 하루씩 이어 받고 7일 한 바퀴 돌기 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 3, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없다.

### 기존 변경

없다. 이슈 3이 요구하는 규칙은 이미 있다.

| 완료 조건의 규칙 | 이미 있는 곳 |
| --- | --- |
| 날짜가 바뀌면 다음 칸, 거른 날에도 진행 유지 | `Attendance.CanClaim`(날짜만 비교), `Attendance.GetClaimableDay`(`ClaimedCount % 7 + 1`): 이슈 1 |
| 7칸을 받은 날은 7칸 체크, 다음 날은 체크 0(새 바퀴) | `Attendance.GetCheckedCount`: 이슈 1 |
| 수령하면 다음 칸, 7 다음은 1 | `Attendance.TryClaim`: 이슈 2 |
| 창을 열 때마다 현재 값으로 다시 그림 | `UI_AttendancePopup.OnEnable` → `Refresh`: 이슈 1 |

### 실패하는 경우

새로 정할 것이 없다. 이슈 1·2의 표를 그대로 따른다.

### 이슈·PRD가 정한 것과 추천해 정한 것(승인됨)

이슈·PRD가 정한 것:

- 날짜 경계는 시각을 무시하고 날짜만 비교한다.
- 새 바퀴의 체크 비움은 표시 규칙(`GetCheckedCount`)이고 저장하지 않는다.
- 엔티티는 오늘 날짜를 인자로 받는다(ADR-4).

추천해 정한 것:

- 규칙이 이미 있어 Red에서 새 테스트가 처음부터 통과한다. 그래도 완료 조건의 값을 특성화 테스트로 더해 고정한다(A안, 승인됨).
- 이슈 1·2에 같은 값의 테스트가 이미 있는 조건은 새로 만들지 않고 아래 대조표에서 그 테스트를 가리킨다. 같은 이름이 되어 컴파일이 깨지기 때문이다.

## 테스트 시나리오

테스트 자리:

- `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs` (`CanClaim`, `GetClaimableDay`, `GetCheckedCount`, `TryClaim`)
- `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs` (수령 전후에 읽는 보상. `AttendanceRewardTable.asset`을 읽는다)

날짜 값은 테스트 안에서 고정한 날짜를 직접 넘긴다. `DateTime.Today`를 쓰지 않는다.

### 정상

- [x] [정상] `Attendance.CanClaim` — 1칸이고 마지막 수령이 어제이면 `true`를 돌려준다
- [x] [정상] `Attendance.GetClaimableDay` — 1칸이고 마지막 수령이 어제이면 2를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 1칸이고 마지막 수령이 어제이면 오늘 수령한 뒤 `ClaimedCount`는 2다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 에셋에서 2칸이고 마지막 수령이 어제인 출석의 오늘 받을 칸으로 읽으면 젬 5다
- [x] [정상] `Attendance.GetClaimableDay` — 2칸이고 마지막 수령이 어제인 출석을 오늘 수령한 뒤 오늘 받을 칸은 `null`이다
- [x] [정상] `AttendanceRewardTableSO.GetReward` — 에셋에서 2칸이고 마지막 수령이 어제인 출석을 오늘 수령한 뒤 내일 받을 칸으로 읽으면 골드 100이다

### 경계

- [x] [경계] `Attendance.CanClaim` — 2칸이고 마지막 수령이 사흘 전이면 `true`를 돌려준다
- [x] [경계] `Attendance.GetClaimableDay` — 2칸이고 마지막 수령이 사흘 전이면 3을 돌려준다(1로 돌아가지 않는다)
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 오늘 0시이고 `today`가 오늘 23시 59분 59초이면 `false`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 마지막 수령이 오늘 0시이고 `today`가 내일 0시이면 `true`를 돌려준다
- [x] [경계] `Attendance.GetCheckedCount` — 6칸이고 마지막 수령이 어제인 출석을 오늘 수령한 뒤 오늘 체크로 보일 칸 수는 7이다
- [x] [경계] `Attendance.CanClaim` — 6칸이고 마지막 수령이 어제인 출석을 오늘 수령한 뒤 오늘은 `false`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 7칸이고 마지막 수령이 오늘이면 `false`를 돌려준다
- [x] [경계] `Attendance.CanClaim` — 7칸이고 마지막 수령이 어제이면 `true`를 돌려준다

### 예외

없다. 시그니처에 새 실패 동작이 없다.

### EditMode 시나리오를 만들지 않는 것

- 새 바퀴의 체크 비움과 7칸 체크가 창에 나오는 것, 기기 날짜를 바꾼 뒤 창을 다시 여는 것: 화면이라 아래 「Play로 확인」에서 확인한다.
- 유스케이스가 보상을 기록 전에 읽는 순서: 싱글톤 MonoBehaviour라 Play로 확인한다(3번째 Play 확인).

## Play로 확인 (시나리오 아님)

기기 날짜를 바꿔 가며 확인한다. 날짜를 바꾼 뒤에는 창을 닫았다가 다시 연다.

- Given 오늘 1일차를 수령했다, When 기기 날짜를 하루 뒤로 바꾸고 창을 닫았다 다시 연다, Then 1일차 칸은 체크로 남고 2일차 칸에 `ReadyBg`와 `Highlight`가 켜지며 `ClaimButton`이 활성이고 메시지는 기본 문구다.
- Given 위 상태, When 수령한다, Then 골드가 100 늘고 2일차 칸이 체크된다.
- Given 2칸을 받은 상태, When 기기 날짜를 이틀 뒤(하루 거름)로 바꾸고 수령한다, Then 3일차 칸이 열리고 젬이 5 늘어난다. 4일차 보상(골드 100)이 지급되지 않는다. (유스케이스의 "보상을 기록 전에 읽는다" 순서를 확인한다.)
- Given 6칸을 받은 상태, When 다음 날 7일차를 수령한다, Then 젬이 100 늘고 7칸이 모두 체크로 보이며 버튼이 비활성이고 메시지는 「오늘 보상을 받았어요. 내일 또 오세요!」다.
- Given 7일차를 받은 날, When 기기 날짜를 하루 뒤로 바꾸고 창을 열었다 닫았다 한다, Then 체크가 모두 비워져 1일차 칸이 오늘 받을 칸이 된다. 수령하면 1일차 보상(골드 100)이 지급되고 1일차만 체크된다.
- Given 수령을 마친 상태, When 기기 날짜를 과거로 돌리고 창을 연다, Then 받을 수 있는 상태가 된다(시계 조작은 막지 않는다).
- Given 7일차를 받은 날과 그다음 날의 창, When 세로 화면(1080×2400)에서 본다, Then 7칸 체크와 비운 상태 모두 배치가 어긋나지 않는다.

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 덮는 시나리오 |
| --- | --- |
| 1칸 어제 → 받을 수 있고 받을 칸 2, 수령하면 `ClaimedCount` 2 | 정상 1~3줄 |
| 2칸 사흘 전 → 받을 수 있고 받을 칸 3(1로 돌아가지 않음) | 경계 1~2줄 |
| 00:00 수령 → 그날 23:59:59는 받을 수 없음, 다음 날 00:00:00은 받을 수 있음 | 경계 3~4줄 |
| 6칸 어제 → 수령하면 `ClaimedCount` 7, 체크 7, 더 받을 수 없음 | 경계 5~6줄, 이슈 2의 `TryClaim_6칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_7이다` |
| 7칸 오늘 → 체크 7, 받을 수 없음, 받을 칸 없음 | 경계 7줄, 이슈 1의 `GetCheckedCount_7칸이고_마지막_수령이_오늘이면_7을_돌려준다`, `GetClaimableDay_7칸이고_마지막_수령이_오늘이면_null을_돌려준다` |
| 7칸 어제 → 체크 0, 받을 칸 1, 받을 수 있음, 수령하면 `ClaimedCount` 1 | 경계 8줄, 이슈 1의 `GetCheckedCount_7칸이고_마지막_수령이_어제이면_0을_돌려준다_새_바퀴_첫_열람`, `GetClaimableDay_7칸이고_마지막_수령이_어제이면_1을_돌려준다_새_바퀴`, 이슈 2의 `TryClaim_7칸이고_마지막_수령이_어제이면_오늘_수령한_뒤_ClaimedCount는_1이다_새_바퀴` |
| 2칸 → 수령 전 받을 칸 보상 젬 5, 수령 뒤 받을 칸 없음, 다음 날 골드 100 | 정상 4~6줄 |

완료 조건 밖에서 더한 것: 없다.
