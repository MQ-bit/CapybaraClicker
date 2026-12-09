# roulette PRD

정의서(`spec-fixed.md`)와 다르면 이 문서를 따른다.

정의서와 다른 곳 (정의서는 고치지 않았다):
- 앱 복귀 때 이벤트를 내는 기준: 정의서 6장은 「돌릴 수 있는 상태가 달라졌으면」, 이 문서는 「남은 횟수가 달라졌으면」(ADR-6).

규칙과 화면의 근거는 `spec-fixed.md`다. 이 문서는 개요, 사용자 스토리, 기술 결정(ADR), Out of Scope, 용어를 모은다. ADR은 사용자가 구조 안 A와 남은 기술 결정을 고른 뒤 채웠다.

## 1. 개요

- **목적**: 하루에 세 번 룰렛을 돌려 젬을 받게 해 매일 들어올 이유를 하나 더 만든다.
- **진입**: HUD `TopBar`의 `UI_RouletteButton`을 누르면 `UI_RoulettePopup`이 열리고, `CloseButton`으로 닫는다.
- **핵심 규칙**(자세한 것은 `spec-fixed.md` 2~6장):
  - 하루 3번, 기기 시계의 날짜가 바뀌면 다시 3번이다.
  - 여섯 칸(젬 1, 2, 3, 5, 10, 30)을 가중치(35/25/20/12/6/2)에 비례한 확률로 고른다.
  - `SpinButton`을 누르는 순간 결과, 횟수 저장, 보상 지급을 끝내고, 판은 3초 동안 5바퀴를 더 돌아 결과 칸에서 멈추는 연출만 한다.
  - 계정별 `PlayerPrefs`에 오늘 돌린 횟수와 마지막으로 돌린 날짜를 저장한다.
- **성공 기준**: `spec-fixed.md` 10장(완료 기준). Console 컴파일 오류 없음, 린트 통과, EditMode 테스트 모두 통과, 세로 화면(1080×2400)에서 창과 버튼 확인.
  - 돌리는 연출(감속 회전, 결과 칸이 `Pin` 아래에 멈춤, 도는 동안 버튼 꺼짐)과 실제 난수 호출(`UnityEngine.Random`)은 EditMode로 확인하지 않고 Play로 확인한다(ADR-1, ADR-8).

## 2. 사용자 스토리

- 플레이어로서, HUD의 룰렛 버튼에 빨간 점이 보이면 오늘 돌릴 수 있다는 것을 알고 싶다.
- 플레이어로서, 룰렛 창에서 여섯 칸의 보상과 남은 횟수를 보고 싶다.
- 플레이어로서, 돌리기를 누르면 판이 돌다가 멈춘 칸의 젬을 받고, 무엇을 받았는지 문구로 보고 싶다.
- 플레이어로서, 다 돌린 날에는 내일 다시 오라는 안내를 보고 싶다.
- 기획자로서, 칸마다 보상과 가중치, 하루 횟수를 `07_Data`의 에셋에서 바꾸고 싶다. 잘못 넣으면 시작할 때 바로 알고 싶다.
- 개발자로서, 무작위 결과와 날짜를 테스트에서 고정해 규칙을 EditMode로 확인하고 싶다.

## 3. 기술 결정 (ADR)

### ADR-1. 무작위 출처와 테스트에서 고정하는 방법 (T1)

상태: 확정

- **Context**: 결과 칸은 가중치에 비례한 무작위로 고른다(`spec-fixed.md` 2장). EditMode 테스트가 결과를 고정할 수 있어야 한다. 출석은 오늘 날짜를 엔티티 메서드의 인자로 받아 테스트에서 고정한다.
- **Decision**: 사용자가 ①을 골랐다. `RouletteRewardTableSO`가 굴린 값(0 이상 가중치 합 미만의 정수)을 받아 누적 가중치로 칸 번호(0~5)를 돌려준다. 가중치 합도 표가 내어 준다. `RouletteManager`가 `UnityEngine.Random.Range(0, 가중치 합)`으로 굴린 값을 뽑아 넘긴다. 굴린 값이 범위 밖이면 표가 `ArgumentOutOfRangeException`을 던진다.
- **Alternatives**: ② Domain의 `IRandomProvider` 약속은 바꿔 끼우기 좋지만 파일 둘(약속과 구현)이 더 생기고 쓰는 곳이 한 곳이라 고르지 않았다. ③ `System.Random` 시드 주입은 어떤 시드가 어떤 칸이 되는지 테스트에서 읽기 어려워 고르지 않았다.
- **Consequences**: 좋은 점: 테스트가 누적 가중치의 양 끝(예: 0, 34, 35, 99)을 직접 넣어 경계를 확인한다. 단점: 실제로 `UnityEngine.Random`을 부르는 한 줄(Manager)은 EditMode로 확인하지 않고 Play로 본다.

### ADR-2. 오늘 날짜 출처 (T2)

상태: 확정

- **Context**: 하루의 기준은 기기 시계의 날짜다. 출석에 `IDateProvider`(약속)와 `DeviceDateProvider`(기기 시계)가 `Outgame/Attendance/4.Domain`에 있다. `AttendanceManager`는 이미 다른 도메인의 Domain 값(`Currency`)을 쓴다.
- **Decision**: 사용자가 ①을 골랐다. 출석의 `IDateProvider`와 `DeviceDateProvider`를 옮기지 않고 그대로 쓴다. `RouletteManager.OnAwake`가 `new DeviceDateProvider()`를 만든다.
- **Alternatives**: ② `Core`로 옮기는 안은 의존이 깔끔하지만 출석 파일 둘(`.meta` 포함)을 옮겨 룰렛 변경에 출석 변경이 섞이므로 고르지 않았다(`spec-fixed.md` 12장 T2의 추천이었으나 범위 때문에 바꿨다). ③ 룰렛에 따로 만드는 안은 같은 코드가 두 벌이 되어 고르지 않았다.
- **Consequences**: 좋은 점: 출석 코드를 건드리지 않는다. 단점: 룰렛이 출석 폴더의 타입에 기댄다. 출석을 지우거나 옮기면 룰렛도 고쳐야 한다. 날짜 출처를 함께 쓰는 기능이 더 생기면 그때 `Core`로 옮긴다.

### ADR-3. 기획 값 에셋의 모양과 검증 자리 (T3)

상태: 확정 (ADR-7의 결과)

- **Context**: 지침은 숫자를 `07_Data`의 ScriptableObject에서 읽고, 빠졌거나 잘못된 값은 Manager가 시작할 때 예외로 알리라고 한다. 출석은 `AttendanceRewardTableSO`의 정적 `Validate`가 틀린 점 목록을 돌려주고 `AttendanceManager.OnAwake`가 예외를 던진다. 칸 수 6은 프리팹(`GemIcon0`~`GemIcon5`)이 정한다.
- **Decision**: 에셋 하나 `Assets/07_Data/RouletteRewardTable.asset`(`RouletteRewardTableSO`)에 여섯 줄(`RouletteReward`: 종류, 수량, 가중치)과 하루 횟수를 둔다. 칸 수 6은 코드 상수(`SliceCount`)로 둔다(출석의 `DayCount`와 같다). 칸의 보상 읽기, 가중치로 칸 고르기, 정적 `Validate`를 이 표가 맡는다. `RouletteManager.OnAwake`가 `Validate`의 결과가 있으면 모두 적어 `InvalidOperationException`을 던진다. 칸 고르기의 입력 모양은 ADR-1이 정한다.
- **Alternatives**: 하루 횟수를 코드 상수로 두는 안은 지침(숫자는 `07_Data`)과 맞지 않아 고르지 않았다. 대신 상수면 엔티티와 저장소가 하루 횟수를 넘겨받지 않아도 되는 단순함은 포기했다.
- **Consequences**: 좋은 점: 기획자가 에셋만 바꾸고, 검증 모양이 출석과 같다. 단점: 하루 횟수가 에셋에 있으므로 엔티티와 저장소(깨짐 판단)가 하루 횟수를 넘겨받아야 한다. 하루 횟수를 줄이면 이미 저장된 오늘 횟수가 범위를 넘어 깨진 값(처음 상태)으로 읽힐 수 있다.

### ADR-4. 화면에 주는 계산 값을 누가 계산하나 (T4)

상태: 확정 (ADR-7의 결과)

- **Context**: 화면은 남은 횟수와 돌릴 수 있는가를 그린다. 출석은 엔티티가 오늘 날짜를 인자로 받아 계산하고, `AttendanceManager`가 날짜를 한 번 읽어 프로퍼티로 내어 준다.
- **Decision**: `Roulette` 엔티티가 오늘 날짜를 받아 오늘 돌린 횟수, 남은 횟수, 돌릴 수 있는가를 계산한다. `RouletteManager`가 오늘 날짜를 넣어 `RemainingCount`, `CanSpin`, `DailySpinCount`로 내어 준다.
- **Alternatives**: Manager가 직접 계산하는 안은 MonoBehaviour라 EditMode로 확인하기 어려워 고르지 않았다.
- **Consequences**: 좋은 점: 규칙을 EditMode로 모두 확인하고 출석과 읽는 법이 같다. 단점: 엔티티 메서드마다 날짜 인자가 붙는다.

### ADR-5. 돌린 결과를 화면이 어떻게 받나 (T5)

상태: 확정

- **Context**: 화면은 결과 칸으로 판을 돌리고, 멈춘 뒤 「{종류} {수량}개를 받았어요!」를 보인다. 지침은 「누름은 `Execute`로 넘기기만 하고, 결과는 직접 그리지 않고 변경 이벤트로 받는다」고 한다. 앱 복귀 때도 변경 이벤트가 나지만 그때는 돌린 결과가 없다.
- **Decision**: 사용자가 ②를 골랐다. `RouletteManager`가 돌릴 때 상태 변경 이벤트(`OnRouletteChanged`)와 따로, 돌린 칸 번호를 담은 이벤트(`OnSpun`)를 낸다. `UI_RoulettePopup`은 `OnSpun`을 받아 그 칸으로 판을 돌리고, 멈춘 뒤 `RouletteManager`에서 그 칸의 보상을 읽어 문구를 보인다. `SpinRouletteUseCase.Execute`는 성공 여부(`bool`)만 돌려준다.
- **Alternatives**: ① `Execute`가 칸을 돌려주는 안은 가장 단순하지만 지침과 어긋나 고르지 않았다. ③ Manager가 마지막 결과를 들고 있는 안은 앱 복귀 이벤트에서 연출을 다시 돌리지 않게 구별해야 해 고르지 않았다.
- **Consequences**: 좋은 점: 지침에 맞고 앱 복귀 이벤트와 섞이지 않는다. 단점: Manager의 이벤트가 둘이 되어 화면이 둘을 구독하고 해제해야 한다. `OnSpun`은 보상 지급(UseCase의 마지막 단계)보다 먼저 나므로, 화면은 이벤트를 받는 순간이 아니라 판이 멈춘 뒤에 문구를 보인다.

### ADR-6. 앱 복귀 감지와 변경 이벤트 (T6)

상태: 확정 (자리는 ADR-7의 결과, 비교 기준은 사용자가 정함)

- **Context**: 앱을 켜 둔 채 날짜가 바뀌면 남은 횟수가 다시 찬다. 출석은 `AttendanceManager.OnApplicationFocus`가 「받을 수 있는가」가 달라졌을 때만 `OnAttendanceChanged`를 낸다. 룰렛은 상태가 둘(된다/안 된다)이 아니라 남은 횟수(0~3)라서, 「돌릴 수 있는가」만 비교하면 1/3에서 3/3으로 다시 찬 것을 놓친다.
- **Decision**: `RouletteManager.OnApplicationFocus`가 앞으로 돌아올 때 오늘 날짜로 남은 횟수를 다시 계산하고, 마지막으로 알린 남은 횟수와 다를 때만 `OnRouletteChanged`를 한 번 낸다. 돌린 뒤에는 그때의 남은 횟수를 기억해 같은 날 앱 복귀 때 다시 알리지 않는다.
- **Alternatives**: 출석처럼 「돌릴 수 있는가」만 비교하는 안은 다시 찬 횟수를 놓쳐 고르지 않았다. 화면이 각자 감지하는 안은 같은 판정이 두 곳에 생겨 고르지 않았다.
- **Consequences**: 좋은 점: 열린 창의 `RemainingText`와 `RedDot`이 앱 복귀 때 맞는다. 단점: 창을 연 채 앱이 계속 앞에 있으면 자정을 넘겨도 갱신되지 않는다(`spec-fixed.md` 6장). 후속 수정: 정의서 6장의 「돌릴 수 있는 상태가 달라졌으면」은 이 ADR을 따른다(맨 위 「정의서와 다른 곳」).

### ADR-7. 전체 구조, 파일, 이름, 씬 배치 (T7)

상태: 확정 (사용자가 안 A를 골랐다)

- **Context**: `.claude/rules/outgame.md`는 다섯 계층과 폴더를 정한다. 가장 비슷한 기능은 출석(엔티티, 읽기 전용 약속, 상태를 가진 매니저, 유스케이스, ScriptableObject 표, PlayerPrefs 저장소)이다. 서비스 약속과 구현을 나눈 선례는 `IAuthService`·`LocalAuthService`다.
- **Decision**: 안 A(엔티티형)로 한다.

  ```
  Assets/01_Script/Outgame/Roulette/
    2.UseCase/SpinRouletteUseCase.cs         CanExecute / Execute (칸 고르기 → 횟수 기록과 저장 → 보상 지급)
    3.Manager/RouletteManager.cs             싱글톤. 엔티티, 보상 표, 변경 이벤트, 앱 복귀
    4.Domain/Roulette.cs                     엔티티. SpinCount, LastSpinDate (private set), 오늘 날짜를 받는 규칙
    4.Domain/IReadOnlyRoulette.cs
    4.Domain/RouletteReward.cs               [Serializable] 종류, 수량, 가중치
    4.Domain/RouletteRewardTableSO.cs        여섯 줄 + 하루 횟수, 칸 보상, 칸 고르기, 정적 Validate
    4.Domain/IRouletteRepository.cs          Load / Save
    5.Repository/PlayerPrefsRouletteRepository.cs
  Assets/01_Script/UI/Roulette/
    UI_RouletteButton.cs                     창 열기, RedDot
    UI_RoulettePopup.cs                      칸 그리기, 남은 횟수, 메시지, 버튼 활성
  Assets/07_Data/RouletteRewardTable.asset
  Assets/01_Script/Tests/Editor/Roulette/    RouletteTests, RouletteRewardTableTests, PlayerPrefsRouletteRepositoryTests
  GameScene: --- Manager --- 아래 RouletteManager (보상 표 연결)
  ```

  출석과 다른 곳: 하루 횟수가 에셋에 있으므로(ADR-3) Manager가 표에서 읽어 엔티티와 저장소에 넘긴다. 정확한 시그니처는 이슈마다 test-scenarios에서 정한다.
- **Alternatives**: 안 B(불변 `RouletteState`와 순수 함수 `RouletteRules`, 화면용 `RouletteView`)는 테스트가 가장 쉽지만 프로젝트에 선례가 없는 새 모양이라 고르지 않았다. 안 C(`IRouletteService`와 `LocalRouletteService`가 판정, 무작위, 저장을 맡음)는 나중에 서버가 판정할 때 구현만 바꾸면 되는 장점이 있지만, 셋이 한 클래스에 묶여 EditMode로 확인하기 어렵고 아웃게임 상태 기능의 모양과 달라 고르지 않았다.
- **Consequences**: 좋은 점: 출석과 같은 모양이라 규칙 문서, 테스트, 화면 코드를 같은 방식으로 읽고 쓴다. 단점: 서버가 판정하게 바꾸려면 저장소만이 아니라 Manager와 UseCase의 흐름도 고쳐야 한다(이번 범위의 「게임 서버 저장」은 저장소 교체로 충분하다). 출석과 비슷한 코드가 한 벌 더 생긴다.

### ADR-8. 돌리는 연출을 어디에 두나 (T8)

상태: 확정

- **Context**: 판은 3초 동안 시계 방향으로 5바퀴를 더 돌아 결과 칸 가운데가 `Pin` 아래에 오게 멈춘다. 칸 k의 가운데는 위에서 반시계 방향 `30 + 60k`도다(`spec-fixed.md` 11장). 프로젝트에 DOTween이 있다. 지침은 재사용하지 않는 코드를 과하게 나누지 않게 한다.
- **Decision**: 사용자가 추천대로 맡겼다. `UI_RoulettePopup` 안에서 DOTween으로 `Wheel`을 돌린다. 도는 동안 `SpinButton`과 `CloseButton`을 끄고 `MessageText`를 비우며, 멈추면 다시 켜고 결과 문구를 보인다. 도는 중에 변경 이벤트(`OnRouletteChanged`, 예: 자정 직전에 돌리고 자정 넘어 앱 복귀)가 오면 버튼을 켜지 않고, 멈춘 뒤 현재 값으로 다시 그린다(사용자가 Out of Scope 확인에서 범위 안으로 정했다).
- **Alternatives**: 연출 컴포넌트를 따로 두는 안은 쓰는 곳이 한 곳이라 고르지 않았다.
- **Consequences**: 좋은 점: 파일이 늘지 않는다. 단점: `UI_RoulettePopup`이 그리기와 연출을 함께 맡아 길어진다. 연출은 EditMode로 확인하지 않고 Play로 본다.

### ADR-9. 프리팹의 임시 글자와 기본 상태 정리 (T9)

상태: 확정

- **Context**: 프리팹의 `Amount0`~`Amount5`에 1~30, `RemainingText`에 「남은 횟수: 3/3」이 임시로 들어 있고, `MessageText`는 비어 있다. 지침은 제공된 프리팹을 그대로 쓰라고 한다.
- **Decision**: 사용자가 추천대로 맡겼다. 프리팹은 고치지 않고, `UI_RoulettePopup`이 창을 열 때 보상 표와 현재 상태로 모두 덮어쓴다.
- **Alternatives**: 프리팹에서 지우는 안은 제공된 프리팹을 고치게 되어 고르지 않았다.
- **Consequences**: 좋은 점: 프리팹을 건드리지 않는다. 단점: 에디터에서 프리팹만 보면 실제 값과 다른 임시 글자가 보인다.

### ADR-10. 저장 범위 (T10)

상태: 확정 (ADR-7의 결과)

- **Context**: 범위의 「만드는 것」에 게임 서버 저장이 있다. 출석과 재화는 계정별 `PlayerPrefs` 저장소를 약속 뒤에 두었다.
- **Decision**: 이번에는 `IRouletteRepository`와 `PlayerPrefsRouletteRepository`로 계정(이메일)별 `PlayerPrefs`에 저장한다. 키와 깨짐의 기준은 `spec-fixed.md` 4장이다. 서버 저장으로 옮길 때는 저장소 구현만 바꾼다.
- **Alternatives**: 처음부터 서버 저장을 붙이는 안은 서버 저장 계획이 아직 없어 고르지 않았다.
- **Consequences**: 좋은 점: 출석과 같고 서버로 옮길 자리가 분명하다. 단점: 기기 시계를 돌리면 횟수를 다시 받을 수 있다(서버 판정 때 해결).

## 4. Out of Scope

이번에 만들지 않는다. 항목마다 이유나 관련 ADR을 붙였다.

- 결과 칸 강조나 빛 연출: 연출은 판이 돌다 멈추는 것까지만 한다(ADR-8).
- 소리: 정의서 5장에서 넣지 않기로 했다.
- 돌리는 중 건너뛰기: 도는 동안 `SpinButton`과 `CloseButton`은 누를 수 없다(ADR-8).
- 골드 칸의 아이콘 그림 바꾸기: 표에 골드를 넣어도 `GemIcon`은 젬 그림 그대로 보인다. 지금 표는 모두 젬이다(정의서 3장은 골드도 허용한다).
- 뒷배경을 눌러 닫기: `CloseButton`으로만 닫는다.
- 확률 표시: 가중치는 에셋에만 있다.
- 다음 충전까지 남은 시간 표시: 매초 갱신이 필요하고 화면은 `Update`로 그리지 않는다.
- 광고를 보고 한 번 더 돌리기: 범위의 「만들지 않는 것」(광고)이다.
- 젬을 써서 추가로 돌리기: 새 규칙과 재화 소비가 생긴다.
- 최근 결과 기록 목록: 새 저장값이 필요하다.
- 로그인 직후 돌릴 수 있으면 자동으로 열기: 정의서 1장에서 버튼을 눌렀을 때만 열기로 했다.
- 돌리는 동안 `Pin` 흔들림이나 칸을 지날 때 틱: 연출은 감속 회전만 한다(ADR-8).
- 받은 젬이 HUD로 날아가는 연출: 결과는 `MessageText` 문구로만 알린다.
- 칸 안 무작위 위치에 멈추기: 결과 칸의 가운데에 멈춘다(정의서 5장).
- 가중치 합이 100이 아닐 때 경고 로그: 합은 따지지 않는다(정의서 3장).
- 하루 횟수를 줄였을 때 저장된 횟수를 잘라 맞추기: 범위를 넘은 값은 깨진 값으로 보고 처음 상태로 돌아간다(ADR-3의 단점으로 남긴다).
- 기기 시계 조작 막기: 서버 판정으로 옮길 때 해결한다(ADR-10).

## 5. 용어 정의

| 기획의 말 | 코드 이름 |
| --- | --- |
| 룰렛 | Roulette, RouletteManager |
| 룰렛 창 / 버튼 | UI_RoulettePopup / UI_RouletteButton |
| 칸 | Slice (0~5, 프리팹의 `GemIcon`·`Amount` 번호와 같다) |
| 돌리기 | Spin |
| 오늘 돌린 횟수 / 남은 횟수 | SpinCount / RemainingCount |
| 마지막으로 돌린 날짜 | LastSpinDate |
| 하루 횟수 | DailySpinCount |
| 가중치 | Weight |
| 보상 표 | RouletteRewardTable |
