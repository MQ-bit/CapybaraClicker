# 이슈 4. 깨진 저장값을 처음 상태로 복원 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 4, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없음.

### 기존 변경

- `Assets/01_Script/Outgame/Roulette/5.Repository/PlayerPrefsRouletteRepository.cs` — `Roulette Load()`의 시그니처는 그대로 두고 동작만 바꾼다. 저장값이 깨졌으면 예외 대신 `new Roulette(_dailySpinCount)`(0회, 날짜 없음)를 돌려준다. 날짜는 `DateTime.TryParseExact`(`yyyy-MM-dd`, `CultureInfo.InvariantCulture`)로 읽는다.
- `Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs` — 바꿀 것 없음. 이슈 2에서 이미 저장소에 `_rewardTable.DailySpinCount`를 넘긴다(ADR-3).

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `PlayerPrefsRouletteRepository.Load` | `SpinCount`가 0보다 작거나 하루 횟수보다 큼 | 0회, 날짜 없음을 돌려준다 |
| `PlayerPrefsRouletteRepository.Load` | 날짜 글자를 `yyyy-MM-dd`로 읽지 못함 | 0회, 날짜 없음을 돌려준다 |
| `PlayerPrefsRouletteRepository.Load` | 0회인데 날짜가 있음 | 0회, 날짜 없음을 돌려준다 |
| `PlayerPrefsRouletteRepository.Load` | 1회 이상인데 날짜가 없음 | 0회, 날짜 없음을 돌려준다 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: 깨짐의 기준 네 가지(정의서 4장), 하나라도 깨지면 둘 다 처음 상태, 하루 횟수는 Manager가 넘긴다(ADR-3).
- 내가 추천해 정한 것(사용자 승인): 날짜는 `TryParseExact`로 읽어 예외 없이 깨짐을 판단한다. 저장할 때와 같은 형식과 문화권이라 문화권에 따라 결과가 바뀌지 않는다.

## 테스트 시나리오

테스트 자리: `Assets/01_Script/Tests/Editor/Roulette/PlayerPrefsRouletteRepositoryTests.cs` (기존 파일 끝에 더한다)

### 정상

없음. 정상 저장값을 그대로 불러오는 것은 이슈 2의 `Load_2회와_2026년_3월_5일을_저장한_이메일로_불러오면_…` 테스트가 덮는다.

### 경계

- [x] [경계][이미 됨] PlayerPrefsRouletteRepository.Load — 하루 횟수 3에 3회와 2026-03-05가 저장돼 있으면 3회와 2026-03-05를 돌려준다

### 예외

- [x] [예외] PlayerPrefsRouletteRepository.Load — 날짜 2026-03-05와 함께 저장된 횟수가 마이너스 1 또는 4이면 0회와 날짜 없음을 돌려준다
- [x] [예외] PlayerPrefsRouletteRepository.Load — 2회와 함께 저장된 날짜 글자가 abc 또는 2026-13-45이면 0회와 날짜 없음을 돌려준다
- [x] [예외] PlayerPrefsRouletteRepository.Load — 0회인데 날짜 2026-03-05가 저장돼 있으면 0회와 날짜 없음을 돌려준다
- [x] [예외] PlayerPrefsRouletteRepository.Load — 2회인데 날짜 글자가 비어 있으면 0회와 날짜 없음을 돌려준다

## Play로 확인 (시나리오 아님)

- Given 에디터에서 한 계정의 `{이메일}_Roulette_SpinCount`를 7로 바꿔 넣었다, When 그 계정으로 로그인해 룰렛 창을 연다, Then Console에 예외가 없고 「남은 횟수: 3/3」이며 돌릴 수 있다.
- Given 에디터에서 한 계정의 `{이메일}_Roulette_LastSpinDate`를 `abc`로 바꿔 넣었다, When 그 계정으로 로그인해 룰렛 창을 연다, Then Console에 예외가 없고 「남은 횟수: 3/3」이다. 한 번 돌리면 정상 값으로 다시 저장된다.

## 완료 조건 대조

| 이슈의 자동 테스트 완료 조건 | 덮는 시나리오 | 상태 |
| --- | --- | --- |
| 하루 횟수 3에 `SpinCount` -1 또는 4 → 0회, 날짜 없음 | 예외 1줄 | 새 동작 |
| 날짜 글자 `abc` 또는 `2026-13-45` → 0회, 날짜 없음 | 예외 2줄 | 새 동작 |
| 0회인데 날짜 `2026-03-05` → 0회, 날짜 없음 | 예외 3줄 | 새 동작 |
| 2회인데 날짜 비어 있음 → 0회, 날짜 없음 | 예외 4줄 | 새 동작 |
| 하루 횟수 3에 3회와 `2026-03-05` → 그대로 | 경계 1줄 | 이미 됨 |

완료 조건 밖에서 더한 것: 없음. 예외 1줄은 날짜를 정상으로 두어 「하나라도 깨지면 둘 다 처음 상태」도 함께 확인한다.

뒤 이슈 몫이라 뺀 것: 없음(마지막 이슈).
