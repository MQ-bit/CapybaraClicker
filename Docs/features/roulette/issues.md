# 룰렛 이슈 분해

`prd.md`를 수직 슬라이스로 나눈 이슈 목록이다. 정의서(`spec-fixed.md`)와 다르면 `prd.md`를 따른다. 범위 밖 항목은 `prd.md` 4장을 따른다.

## 원칙

- 이슈마다 하나의 동작을 정하고, 그 동작에 필요한 계층(Domain, Repository, Manager, UseCase, UI)을 모두 지나간다. 계층 하나만 만드는 이슈는 없다.
- 이슈마다 "이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작"이 있어야 한다. 아래 표의 셋째 열이 그것이다.
- 앞 이슈의 결과를 쓰는 순서로 놓았다. 뒤 이슈는 앞 이슈의 코드와 화면 위에 동작을 더한다.
- 완료 조건은 Given-When-Then으로 적고 두 묶음으로 나눈다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor/Roulette/`의 테스트로 확인한다.
  - **Play로 확인**: EditMode로 확인할 수 없는 것이다. Play에서 직접 확인한다. 날짜가 걸린 확인은 기기 날짜를 바꿔서 한다(날짜를 옮기는 도구는 넣지 않는다).

## 모든 이슈의 공통 완료 조건

- Console에 컴파일 오류가 없다.
- `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 통과한다.
- `4.Domain`이나 테스트를 고친 이슈는 EditMode 테스트가 모두 통과한다. 테스트가 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 화면을 건드린 이슈는 세로 화면(1080×2400)에서 배치를 확인한다.
- 코드 규칙(한국어 주석, 이름, `SingletonBehaviour<T>`의 `OnAwake`)은 `CLAUDE.md`와 `.claude/rules/outgame.md`를 따른다.

## 순서 한눈에 보기

| # | 제목 | 이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작 | 쓰는 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 룰렛 창을 열고 여섯 칸 보상과 남은 횟수 보기 | 룰렛 버튼으로 창을 열면 여섯 칸에 보상 표의 수량과 「남은 횟수: 3/3」, 「룰렛을 돌려 보세요!」가 보인다 | 없음 |
| 2 | 룰렛을 돌려 젬 받기 | 돌리기를 누르면 판이 돌다 멈추고 그 칸의 젬을 받는다. 하루 3번까지 돌리고, 재시작해도 유지되며, 계정마다 따로고, 날짜가 바뀌면 다시 3번이다 | 1 |
| 3 | HUD `RedDot`과 앱 복귀 갱신 | 돌릴 수 있을 때만 `RedDot`이 켜지고, 날짜가 바뀐 뒤 앱으로 돌아오면 `RedDot`과 열린 창이 다시 찬 횟수로 바뀐다 | 2 |
| 4 | 깨진 저장값을 처음 상태로 복원 | 저장값이 깨진 계정도 오류 없이 「남은 횟수: 3/3」인 창이 열린다 | 2 |

## 점검에서 고친 것

- 보상 표 검증(가중치 포함)은 따로 이슈로 두면 화면에서 보여 줄 것이 Console 오류뿐이라 표를 만드는 이슈 1에 합쳤다. 가중치는 이슈 2에서 쓰지만 검증은 표와 함께 한다.
- 돌리는 연출만 따로 두면 UI 계층 하나만 만드는 이슈가 되어 돌리기(이슈 2)에 합쳤다.
- 「날짜가 바뀌면 다시 3번」은 이슈 1의 읽기 규칙(마지막으로 돌린 날짜가 오늘이 아니면 0회)과 이슈 2의 돌리기 규칙으로 이미 동작한다. 따로 이슈로 두지 않고 이슈 2의 확인에 넣었다.
- 계정별 저장 분리는 저장 키를 만드는 이슈 2의 동작이라 이슈 2에 두었다. 이슈 4는 깨짐 복원만 맡는다. 이슈 1의 불러오기는 값이 없을 때만 다루고, 깨진 값은 이슈 4라고 이슈 1 설명에 밝혔다.
- 도는 중에 앱 복귀 이벤트가 오는 경우(ADR-8)는 앱 복귀 이벤트를 만드는 이슈 3에 두었다. 다 쓰면 `RedDot`이 꺼지는 것도 `RedDot`을 만드는 이슈 3에 두었다.
- 이슈 1의 계층 목록이 계층별 작업표처럼 보이지 않게 "이 동작이 지나가는 계층"으로 적었다.

---

## 이슈 1. 룰렛 창을 열고 여섯 칸 보상과 남은 횟수 보기

### 설명

HUD `TopBar`의 `UI_RouletteButton`을 누르면 `UI_RoulettePopup`이 열리고, 여섯 칸의 수량(`Amount0`~`Amount5`)과 남은 횟수, 안내 문구가 보이게 한다. 보상 값과 하루 횟수는 데이터 에셋에서 읽고, 에셋이 잘못되면 시작할 때 이유가 적힌 예외로 알린다. 돌리기는 이슈 2에서 붙인다. 구조의 뼈대(ADR-7)를 처음 세우는 이슈라 가장 크다.

이 동작이 지나가는 계층:

- `4.Domain`: `Roulette` 엔티티(`SpinCount`, `LastSpinDate`, 하루 횟수, 오늘 날짜를 인자로 받는 읽기 규칙: 오늘 돌린 횟수, 남은 횟수, 돌릴 수 있는가. ADR-4), `IReadOnlyRoulette`, `IRouletteRepository`(`Load`), `RouletteReward`, `RouletteRewardTableSO`(칸 보상, 하루 횟수, 검사 규칙 `Validate`. ADR-3)와 `Assets/07_Data/RouletteRewardTable.asset`(정의서 3장의 여섯 칸 값과 하루 횟수 3). 오늘 날짜는 출석의 `IDateProvider`·`DeviceDateProvider`를 그대로 쓴다(ADR-2).
- `5.Repository`: `PlayerPrefsRouletteRepository`의 `Load`(키 `{이메일}_Roulette_SpinCount`, `{이메일}_Roulette_LastSpinDate`). 값이 없으면 처음 상태(0회, 날짜 없음)다. 깨진 값 처리는 이슈 4다.
- `3.Manager`: `RouletteManager`. `OnAwake`에서 보상 표를 검사해 틀리면 예외를 던지고, 저장소와 `DeviceDateProvider`를 만들며, 읽기용 파생 값(`RemainingCount`, `CanSpin`, `DailySpinCount`)과 칸 보상을 내어 준다. 로그인한 계정이 없으면 경고를 남기고 `LoginScene`을 연다. `--- Manager ---` 아래에 둔다.
- `2.UseCase`: `SpinRouletteUseCase.CanExecute`(`SpinButton` 활성 여부). `Execute`는 이슈 2에서 만든다.
- `UI`: `UI_RouletteButton`(누르면 창 열기), `UI_RoulettePopup`(`Amount0`~`Amount5`, `RemainingText`, `MessageText`, `SpinButton` 활성 여부, `CloseButton`). 창이 열릴 때마다 현재 값으로 다시 맞추고, 프리팹의 임시 글자는 덮어쓴다(ADR-9). 화면은 `Update`에서 값을 읽지 않는다.

구현 때 확인할 것:

- 하루 횟수를 엔티티(와 이슈 4의 저장소)에 넘기는 모양. 시그니처는 test-scenarios에서 정한다(ADR-7).
- 수량 글자는 `ToFormattedString()`으로 적는다.
- `UI_RoulettePopup` 루트의 `Canvas`와 뒷배경 `Image`: 창이 HUD 위에 그려지는지, 창을 눌러도 카피바라가 맞지 않는지.
- 두 프리팹에는 스크립트가 없고 버튼의 `onClick`도 비어 있다. 스크립트는 Editor에서 붙여 연결하고 프리팹 파일은 손으로 고치지 않는다.
- 테스트에서 보상 표를 채우는 방법(`AttendanceRewardTableTests`의 방식 참고).

### 완료 조건 (EditMode 테스트)

- Given 하루 횟수 3과 처음 상태(0회, 날짜 없음), When 오늘 날짜로 묻는다, Then 오늘 돌린 횟수는 0, 남은 횟수는 3이고 돌릴 수 있다.
- Given 하루 횟수 3, 2회이고 마지막으로 돌린 날짜가 오늘, When 오늘 날짜로 묻는다, Then 오늘 돌린 횟수는 2, 남은 횟수는 1이고 돌릴 수 있다.
- Given 하루 횟수 3, 3회이고 마지막으로 돌린 날짜가 오늘, When 오늘 날짜로 묻는다, Then 남은 횟수는 0이고 돌릴 수 없다.
- Given 하루 횟수 3, 3회이고 마지막으로 돌린 날짜가 오늘이 아닌 날짜(어제와 내일 모두), When 오늘 날짜로 묻는다, Then 오늘 돌린 횟수는 0, 남은 횟수는 3이고 돌릴 수 있다(시계 조작 방어는 넣지 않는다).
- Given 마지막으로 돌린 날짜가 오늘 0시, When 오늘 23시 59분 59초로 묻는다, Then 같은 날로 본다.
- Given 하루 횟수 3, When 오늘 돌린 횟수 -1 또는 4로 룰렛 상태를 만든다, Then `ArgumentOutOfRangeException`이다.
- Given 보상 표 에셋, When 칸 0, 3, 5의 보상과 하루 횟수를 읽는다, Then 각각 젬 1, 젬 5, 젬 30이고 하루 횟수는 3이다.
- Given 보상 표, When 칸 -1 또는 6의 보상을 읽는다, Then `ArgumentOutOfRangeException`이다.
- Given 줄이 6개이고 수량이 모두 0보다 크며 가중치가 모두 1 이상이고 종류가 Gold 또는 Gem이며 하루 횟수가 1 이상인 보상 표(가중치 합이 100이 아니어도), When 검사한다, Then 통과한다.
- Given 줄이 5개 또는 7개인 보상 표, When 검사한다, Then 줄 수가 6이 아니라는 이유로 실패한다.
- Given 수량이 0 또는 음수인 줄이 있는 보상 표, When 검사한다, Then 실패한다.
- Given 가중치가 0인 줄이 있는 보상 표, When 검사한다, Then 실패한다.
- Given 종류가 Gold·Gem이 아닌 줄이 있는 보상 표, When 검사한다, Then 실패한다.
- Given 하루 횟수가 0인 보상 표, When 검사한다, Then 실패한다.
- Given 보상 표가 연결되지 않았다, When 검사한다, Then 실패한다.
- Given 저장값이 없는 이메일, When 불러온다, Then 0회, 날짜 없음이다.

### 완료 조건 (Play로 확인)

- Given 로그인한 새 계정, When `GameScene`에서 `UI_RouletteButton`을 누른다, Then `UI_RoulettePopup`이 열리고 `Amount0`~`Amount5`에 보상 표의 수량(1, 2, 3, 5, 10, 30)이 보인다. 에셋에서 칸 5의 수량을 50으로 바꿔 Play하면 `Amount5`가 50이다(프리팹에 박힌 임시 글자가 아니다). 확인 뒤 30으로 되돌린다.
- Given 룰렛 창이 열린 새 계정, When 글자와 버튼을 본다, Then `RemainingText`는 「남은 횟수: 3/3」, `MessageText`는 「룰렛을 돌려 보세요!」이고 `SpinButton`은 누를 수 있다. (돌리기는 이슈 2에서 연결하므로 이 이슈에서는 누르면 아무 일도 없다.)
- Given 룰렛 창이 열렸다, When `CloseButton`을 누른다, Then 창이 닫힌다. 닫은 뒤 `UI_RouletteButton`을 다시 누르면 다시 열린다.
- Given 룰렛 창이 열렸다, When 창 위를 누른다, Then 카피바라가 맞지 않는다.
- Given 로그인 없이 `GameScene`을 바로 Play한다, When 시작한다, Then 경고 로그가 남고 `LoginScene`이 열린다.
- Given 로그인 후 `GameScene`이 시작된다, When 그냥 둔다, Then 룰렛 창은 자동으로 열리지 않는다.
- Given 보상 표 에셋의 줄을 5개로 줄였다, When `GameScene`을 Play한다, Then 시작할 때 Console에 어떤 규칙을 어겼는지 적힌 예외가 난다. 에셋을 되돌리면 예외 없이 창이 정상으로 열린다.

---

## 이슈 2. 룰렛을 돌려 젬 받기

### 설명

`SpinButton`을 누르면 가중치에 비례해 결과 칸이 정해지고, 오늘 돌린 횟수가 저장된 뒤 그 칸의 젬이 지급된다. 판(`Wheel`)은 3초 동안 시계 방향으로 5바퀴를 더 돌아 결과 칸 가운데가 `Pin` 아래에 오게 멈추고, 멈춘 뒤 결과 문구를 보인다. 하루 3번까지 돌릴 수 있고, 기록은 계정(이메일)별 `PlayerPrefs`에 저장되어 재시작해도 유지된다. 날짜가 바뀌면 이슈 1의 읽기 규칙대로 다시 3번이 되고, 이 이슈의 돌리기 규칙이 새 날의 첫 번째를 1회로 센다.

이 동작이 지나가는 계층:

- `4.Domain`: `Roulette`의 돌리기 규칙(오늘 날짜를 받아 오늘 돌린 횟수 + 1을 `SpinCount`로, 오늘을 `LastSpinDate`로 바꾼다. 남은 횟수가 0이면 거부한다). `RouletteRewardTableSO`의 가중치 합과 칸 고르기(굴린 값 0 이상 가중치 합 미만을 받아 누적 가중치로 칸을 돌려준다. ADR-1).
- `5.Repository`: `PlayerPrefsRouletteRepository`의 `Save`(두 값을 함께 저장하고 `PlayerPrefs.Save()`로 바로 기록한다. 날짜는 `yyyy-MM-dd`, `InvariantCulture`). 키에 이메일이 들어가므로 계정마다 저장이 나뉜다.
- `3.Manager`: 돌리기 한 번에 날짜를 한 번만 읽고, `UnityEngine.Random`으로 굴린 값을 뽑아 칸을 고르고, 엔티티를 바꾸고, 저장하고, `OnRouletteChanged`와 돌린 칸을 담은 `OnSpun`을 낸다(ADR-5).
- `2.UseCase`: `SpinRouletteUseCase.Execute`. 순서는 `CanExecute` 확인 → 돌리기(칸 고르기, 횟수 기록과 저장, `RouletteManager`) → 그 칸의 보상 지급(`CurrencyManager.Add`)이다. 성공 여부만 돌려준다.
- `UI`: `SpinButton` 누름을 `Execute`로 넘기기만 한다. `UI_RoulettePopup`은 `OnSpun`을 받아 DOTween으로 판을 돌리고(ADR-8), 도는 동안 `SpinButton`·`CloseButton`을 끄고 `MessageText`를 비우며, 멈추면 「{종류} {수량}개를 받았어요!」를 보이고 버튼을 현재 값으로 다시 켠다. `OnRouletteChanged`로 `RemainingText`를 갱신한다. 창을 다시 열 때 남은 횟수가 0이면 「오늘은 다 돌렸어요. 내일 또 오세요!」를 보인다.

구현 때 확인할 것:

- 칸 k의 가운데는 위에서 반시계 방향 `30 + 60k`도다. `Pin` 아래로 보내려면 `Wheel`의 z 회전을 `-(30 + 60k)`에 5바퀴(`-1800`)를 더한 쪽으로 돌린다. `Art`가 30도 돌아가 있으니 칸 경계와 그림이 맞는지 본다.
- HUD 젬은 누르는 순간 늘어난다(정의서 2장: 결과와 지급은 누를 때 끝낸다). 판이 멈추기 전에 HUD 숫자로 결과가 먼저 보일 수 있다. Play에서 거슬리면 사람에게 알린다(지급 시점을 바꾸려면 정의서를 다시 정해야 한다).
- `OnSpun`은 보상 지급보다 먼저 나므로 문구는 이벤트를 받는 순간이 아니라 판이 멈춘 뒤 보인다(ADR-5).
- 창이 닫히거나 씬이 바뀔 때 도는 트윈이 남지 않게 정리한다.

### 완료 조건 (EditMode 테스트)

- Given 하루 횟수 3과 처음 상태, When 오늘 날짜로 돌린다, Then 성공하고 오늘 돌린 횟수는 1, 마지막으로 돌린 날짜는 오늘, 남은 횟수는 2다.
- Given 2회이고 마지막으로 돌린 날짜가 오늘, When 오늘 날짜로 돌린다, Then 성공하고 오늘 돌린 횟수는 3, 남은 횟수는 0이며 더 돌릴 수 없다.
- Given 3회이고 마지막으로 돌린 날짜가 오늘, When 오늘 날짜로 다시 돌린다, Then 거부되고 `SpinCount`와 `LastSpinDate`는 그대로다.
- Given 3회이고 마지막으로 돌린 날짜가 어제, When 오늘 날짜로 돌린다, Then 성공하고 오늘 돌린 횟수는 1, 마지막으로 돌린 날짜는 오늘이다.
- Given 가중치 35, 25, 20, 12, 6, 2인 보상 표, When 가중치 합을 읽는다, Then 100이다.
- Given 위 보상 표, When 굴린 값 0, 34, 35, 59, 60, 79, 80, 91, 92, 97, 98, 99로 칸을 고른다, Then 칸은 각각 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5다.
- Given 위 보상 표, When 굴린 값 -1 또는 100으로 칸을 고른다, Then `ArgumentOutOfRangeException`이다.
- Given 이메일 `a@test.com`, When 2회와 마지막으로 돌린 날짜 2026-03-05를 저장한다, Then `PlayerPrefs`에 `a@test.com_Roulette_SpinCount`(정수 2)와 `a@test.com_Roulette_LastSpinDate`(`2026-03-05`) 키가 생긴다.
- Given 위처럼 저장했다, When 같은 이메일로 불러온다, Then 같은 값이 돌아온다.
- Given 현재 문화권을 날짜 형식이 다른 문화권(예: `ar-SA`)으로 바꿨다, When 저장하고 불러온다, Then 날짜가 같은 `yyyy-MM-dd` 문자열로 저장되고 같은 날짜로 돌아온다.
- Given 이메일 A로 2회를 저장했다, When 이메일 B로 불러온다, Then B는 0회와 날짜 없음이다. A로 불러오면 2회다.
- (유스케이스의 순서와 `UnityEngine.Random` 호출은 싱글톤 Manager를 직접 부르므로 EditMode로 확인할 수 없고 Play로 확인한다.)

### 완료 조건 (Play로 확인)

- Given 젬 0인 로그인한 새 계정과 열린 룰렛 창, When `SpinButton`을 누른다, Then 판(`Wheel`)이 시계 방향으로 돌다가 감속해 약 3초 뒤 멈추고, `Ring`, `Pin`, `Hub`는 돌지 않는다.
- Given 위 돌리기, When 판이 멈춘다, Then `Pin` 아래 칸의 가운데에 멈추고, HUD 젬이 그 칸의 `Amount` 수만큼 늘어 있으며, `MessageText`는 「젬 {그 수}개를 받았어요!」다.
- Given 위 돌리기, When 판이 도는 동안 본다, Then `SpinButton`과 `CloseButton`을 누를 수 없고 `MessageText`는 비어 있다. 멈춘 뒤 두 버튼을 다시 누를 수 있다.
- Given 위 돌리기, When `RemainingText`를 본다, Then 「남은 횟수: 2/3」이다.
- Given 같은 계정, When 두 번 더 돌린다, Then `RemainingText`는 「남은 횟수: 0/3」, `SpinButton`은 누를 수 없고, `MessageText`는 마지막 결과 문구 그대로다. 창을 닫았다 다시 열면 `MessageText`는 「오늘은 다 돌렸어요. 내일 또 오세요!」다.
- Given 오늘 3번을 다 돌렸다, When Play를 멈췄다가 같은 계정으로 다시 시작해 창을 연다, Then 「남은 횟수: 0/3」과 누를 수 없는 `SpinButton`이 유지되고 젬도 그대로다.
- Given 계정 A로 3번을 다 돌렸다, When Play를 다시 시작해 계정 B로 로그인해 창을 연다, Then B는 「남은 횟수: 3/3」이다. 다시 A로 로그인하면 「남은 횟수: 0/3」이다.
- Given 3번을 다 돌린 계정, When Play를 멈추고 기기 날짜를 다음 날로 바꾼 뒤 다시 시작해 창을 연다, Then 「남은 횟수: 3/3」, 「룰렛을 돌려 보세요!」이고 다시 돌릴 수 있다. 확인 뒤 기기 날짜를 되돌린다.
- Given 여러 계정이나 여러 날에 걸쳐 열 번 넘게 돌렸다, When 멈춘 칸을 본다, Then 매번 같은 칸이 아니다(실제 난수 호출).

---

## 이슈 3. HUD `RedDot`과 앱 복귀 갱신

### 설명

`UI_RouletteButton`의 `RedDot`을 남은 횟수가 1 이상일 때만 켜고, 앱이 앞으로 돌아올 때 날짜가 바뀌어 남은 횟수가 달라졌으면 변경 이벤트를 한 번 내 `RedDot`과 열린 창을 갱신한다(ADR-6). 판이 도는 중에 그 이벤트가 오면 버튼을 켜지 않고 멈춘 뒤 다시 그린다(ADR-8).

이 동작이 지나가는 계층:

- `3.Manager`: `RouletteManager.OnApplicationFocus`. 앞으로 돌아올 때 오늘 날짜로 남은 횟수를 다시 계산해, 마지막으로 알린 남은 횟수와 다를 때만 `OnRouletteChanged`를 낸다. 돌린 뒤에는 그때의 남은 횟수를 기억해 같은 날 복귀 때 다시 알리지 않는다.
- `4.Domain`: 새 규칙은 없다. 이슈 1의 남은 횟수와 돌릴 수 있는가를 쓴다.
- `UI`: `UI_RouletteButton`이 `Start`에서 `OnRouletteChanged`를 구독해 `RedDot`을 맞추고 `OnDestroy`에서 해제한다(해제 전에 `null` 확인). `UI_RoulettePopup`은 도는 중에 온 변경 이벤트를 멈춘 뒤로 미룬다.

### 완료 조건 (EditMode 테스트)

새로 확인할 규칙이 없다. `RedDot` 조건은 이슈 1의 「돌릴 수 있는가」(남은 횟수 ≥ 1)를 그대로 쓰고, 앱 복귀 비교는 `MonoBehaviour` 콜백이라 Play로 확인한다.

### 완료 조건 (Play로 확인)

- Given 로그인한 새 계정, When `GameScene`이 시작된다, Then `UI_RouletteButton`의 `RedDot`이 켜져 있다.
- Given 2번 돌린 계정, When `RedDot`을 본다, Then 켜져 있다. When 세 번째를 돌린다, Then `RedDot`이 꺼진다.
- Given 1번 돌린 계정(「남은 횟수: 2/3」)과 열린 룰렛 창, When 앱을 백그라운드로 보냈다가 기기 날짜를 다음 날로 바꾸고 돌아온다, Then 창을 닫지 않아도 `RemainingText`가 「남은 횟수: 3/3」, `MessageText`가 「룰렛을 돌려 보세요!」로 바뀐다.
- Given 3번을 다 돌려 `RedDot`이 꺼진 계정, When 앱을 백그라운드로 보냈다가 기기 날짜를 다음 날로 바꾸고 돌아온다, Then `RedDot`이 켜진다.
- Given 돌린 직후 결과 문구가 보이는 창, When 같은 날 앱을 백그라운드로 보냈다가 돌아온다, Then 결과 문구와 `RemainingText`가 그대로다(다시 그리지 않는다).
- Given 기기 시각을 자정 몇 초 전으로 맞춘 계정, When `SpinButton`을 누르고 판이 도는 동안 앱을 백그라운드로 보냈다가 자정이 지난 뒤 돌아온다, Then 판이 도는 동안 `SpinButton`과 `CloseButton`은 켜지지 않고, 멈춘 뒤 새 날의 남은 횟수로 다시 그려진다. 확인 뒤 기기 시각을 되돌린다.

---

## 이슈 4. 깨진 저장값을 처음 상태로 복원

### 설명

`PlayerPrefs`의 룰렛 값이 깨졌으면 예외 없이 처음 상태(0회, 날짜 없음)로 불러온다. 두 값 중 하나라도 깨졌으면 둘 다 처음 상태로 돌린다. 깨짐의 기준은 정의서 4장이다: `SpinCount`가 0~하루 횟수 밖, 날짜를 읽지 못함, 0회인데 날짜가 있음, 1회 이상인데 날짜가 없음.

이 동작이 지나가는 계층:

- `5.Repository`: `PlayerPrefsRouletteRepository.Load`의 깨짐 판단. 하루 횟수를 알아야 범위를 판단하므로 Manager가 표의 하루 횟수를 넘긴다(ADR-3).
- `3.Manager`: 저장소를 만들 때 하루 횟수를 넘긴다.
- `4.Domain`: 새 규칙은 없다.
- `UI`: 바뀌지 않는다. 처음 상태가 이슈 1의 화면으로 보인다.

### 완료 조건 (EditMode 테스트)

- Given 하루 횟수 3이고 저장된 `SpinCount`가 -1 또는 4, When 불러온다, Then 0회, 날짜 없음이다.
- Given 저장된 날짜 글자가 `abc` 또는 `2026-13-45`, When 불러온다, Then 0회, 날짜 없음이다.
- Given 0회인데 날짜 `2026-03-05`가 저장돼 있다, When 불러온다, Then 0회, 날짜 없음이다.
- Given 2회인데 날짜가 비어 있다, When 불러온다, Then 0회, 날짜 없음이다.
- Given 하루 횟수 3이고 3회와 날짜 `2026-03-05`가 저장돼 있다, When 불러온다, Then 그대로 3회와 2026-03-05다(경계값은 깨진 값이 아니다).

### 완료 조건 (Play로 확인)

- Given 에디터에서 한 계정의 `{이메일}_Roulette_SpinCount`를 7로 바꿔 넣었다, When 그 계정으로 로그인해 룰렛 창을 연다, Then Console에 예외가 없고 「남은 횟수: 3/3」이며 돌릴 수 있다.
- Given 에디터에서 한 계정의 `{이메일}_Roulette_LastSpinDate`를 `abc`로 바꿔 넣었다, When 그 계정으로 로그인해 룰렛 창을 연다, Then Console에 예외가 없고 「남은 횟수: 3/3」이다. 한 번 돌리면 정상 값으로 다시 저장된다.
