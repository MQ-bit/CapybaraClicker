# 출석체크 PRD (뼈대)

정의서(`spec-fixed.md`)와 다르면 이 문서를 따른다.

정의서와 다른 곳 (정의서는 고치지 않았다):

- 날짜 구현 위치: 정의서 7장은 `DeviceDateProvider`를 `5.Repository`에 둔다. 이 문서는 `IDateProvider` 옆 `4.Domain`에 두고 Manager가 `Awake`에서 만든다(ADR-1).
- 구조와 TODO: 정의서 7장의 구조는 초안이고 12장은 TODO다. 이 문서의 ADR-1~8이 이를 대신한다. 테스트 폴더는 기존 테스트처럼 도메인별인 `Tests/Editor/Attendance/`다(ADR-6).
- 테스트의 날짜: 정의서 9장의 「가짜 `IDateProvider`」는 「날짜 값을 직접 넘김」이다(ADR-4).
- 앱 복귀 이벤트: 정의서 9장의 마지막 테스트 항목(날짜가 바뀌면 변경 이벤트가 한 번 난다)은 EditMode 테스트가 아니라 Play 확인이다. 이 문서 1장 성공 기준(정의서 10장에 해당)에 이 Play 확인을 적었다. 확인 도구는 넣지 않고 기기 날짜를 바꿔 확인한다(ADR-5, ADR-6).
- 수령 순서 확인: 정의서 9장은 「수령할 때 지급되는 보상은 수령 전 오늘 받을 칸의 보상이다」(3일차 젬 5 다음에 4일차 골드 100이 지급되지 않는다)를 EditMode 테스트로 적었다. 이 순서는 `ClaimAttendanceUseCase`가 싱글톤 Manager를 직접 부르는 구조(ADR-6)에 있어서 EditMode로 확인할 수 없다. EditMode는 칸의 보상을 읽는 규칙만 확인하고, 수령 순서는 Play로 확인한다(`issues.md` 이슈 3).
- 서버 전환: 정의서 4장의 「저장소 구현만 바꾼다」와 2장의 「나중에 서버가 날짜를 판정하도록 바꾼다」는 부족하다. 서버가 판정하면 수령 유스케이스가 서버 응답을 기다리도록 바뀐다(ADR-8).
- 수령 연출: 정의서 5장은 「켜져 있다면 코드가 끈다」였다. 프리팹을 확인하니 4종이 모두 켜져 있고 정의서에 없는 `FxSparkle`도 있다. 끄는 곳은 `UI_AttendancePopup`이다(ADR-7).
- 깨진 저장값: 정의서 4장은 예외 없이 기본값으로 돌린다고만 했다. 기본값으로 돌린 곳에서 경고 로그 한 줄을 남긴다. 안내 화면은 넣지 않는다(4장 Out of Scope).

규칙과 화면의 근거는 `spec-fixed.md`(확정 정의서)다. 이 문서는 뼈대이며, 3장 기술 결정(ADR) 8개는 모두 정했다.

## 1. 개요

- 목적: 하루에 한 번 출석하면 보상(골드·젬)을 받는 7칸 출석체크를 넣는다. 7칸이 한 바퀴이고 바퀴는 반복된다.
- 진입: HUD의 출석 버튼(`AttendanceButton`)을 누르면 출석 창(`UI_AttendancePopup`)이 열린다. 로그인 직후 자동으로 열지 않는다.
- 핵심 규칙 (자세한 내용은 `spec-fixed.md` 2~6장):
  - 하루의 기준은 기기 시계의 날짜이고 자정에 바뀐다.
  - 빠진 날이 있어도 진행은 유지된다(1일차로 돌아가지 않는다).
  - 같은 날 두 번째 수령은 막는다.
  - 저장하는 상태는 `ClaimedCount`, `LastClaimDate` 두 값뿐이다. 나머지는 여기서 계산한다.
  - 보상은 `AttendanceRewardTable.asset`(ScriptableObject)에서 읽고 `CurrencyManager.Add`로 지급한다.
  - 계정(이메일)마다 `PlayerPrefs`에 저장한다.
- 성공 기준 (`spec-fixed.md` 10장):
  - 컴파일 오류가 없다.
  - `dotnet format` 검사를 통과한다.
  - EditMode 테스트가 모두 통과한다.
  - 세로 화면(1080×2400)에서 칸 3상태, 버튼, 메시지, `RedDot`이 맞게 보인다.
  - 앱 복귀 이벤트(ADR-5)는 Play에서 기기 날짜를 바꿔 확인한다. 날짜를 옮기는 도구는 넣지 않는다. 확인할 것은 세 가지다.
    - 날짜가 바뀐 채 돌아오면 `RedDot`과 열린 창이 한 번 갱신된다.
    - 같은 날 돌아오면 이벤트가 나지 않는다.
    - 시작할 때나 에디터 포커스 변화로 불필요한 이벤트가 나지 않는다.

## 2. 사용자 스토리

- 플레이어로서, 출석 버튼을 눌러 오늘 받을 보상과 지금까지의 진행을 한눈에 보고 싶다.
- 플레이어로서, 오늘 아직 안 받았다면 버튼 하나로 보상을 받고 싶다. 받으면 재화가 바로 늘어나길 원한다.
- 플레이어로서, 오늘 이미 받았다면 수령 버튼이 비활성이고 「오늘 보상을 받았어요. 내일 또 오세요!」를 보고 싶다.
- 플레이어로서, 하루를 거르더라도 진행이 유지되어 그다음 칸을 받고 싶다.
- 플레이어로서, 7일차를 받은 다음 날부터 1일차의 새 바퀴가 시작되길 원한다.
- 플레이어로서, 오늘 받을 수 있을 때 HUD 버튼의 `RedDot`으로 알고 싶다. 앱을 켜 둔 채 자정을 넘기거나 백그라운드에서 돌아왔을 때도 맞길 원한다.
- 플레이어로서, 앱을 껐다 켜거나 다른 계정으로 바꿔도 계정별 출석 기록이 유지되길 원한다.
- 기획자로서, 7일치 보상을 코드 수정 없이 데이터 에셋에서 바꾸고 싶다. 잘못된 값이면 시작할 때 알려 주길 원한다.
- 개발자로서, 날짜 판정을 한 곳에 모아 두어 나중에 서버 판정으로 바꿀 때 고칠 곳을 줄이고 싶다. 서버가 판정하면 수령 유스케이스가 서버 응답을 기다리도록 바뀌므로 구현 교체만으로는 끝나지 않는다(ADR-8).

## 3. 기술 결정 (ADR)

`spec-fixed.md` 12장 「기술 결정 TODO」의 T1~T8을 ADR로 옮긴 것이다. 각 ADR의 상태는 **확정**, **일부 확정**, **TODO** 셋 중 하나다.

- 전체 구조는 ADR-6에서 「업그레이드와 같은 모양」(엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스)으로 골랐다. 이 선택으로 ADR-3과 ADR-4가 정해졌다.
- ADR-1, ADR-2, ADR-5, ADR-7은 그다음에 하나씩 정했다. ADR-7은 프리팹을 읽어 보고 정했다.
- ADR-8은 정의서에서 이미 확정한 결정을 옮긴 것이다.

### ADR-1 (T1): 날짜 공급 구현(`DeviceDateProvider`)의 계층과 생성 주체

상태: 확정

- Context:
  - 날짜 판정은 `IDateProvider` 한 곳으로 모은다(정의서 7장). 구현 `DeviceDateProvider`는 기기 시계(`DateTime.Today`)를 읽는 짧은 코드다.
  - Manager가 `IDateProvider`를 들고 오늘 날짜를 물어 규칙 메서드에 넘기기로 했다(ADR-6, ADR-4). 그러므로 이 구현을 어느 계층에 두고 누가 만드는지가 남았다.
  - `outgame.md`의 예외 조항은 Manager가 `Awake`에서 자기 도메인의 Repository 구현을 만들 수 있다는 것이다. 정의서 7장 초안은 `DeviceDateProvider`를 `5.Repository`에 두었는데, 저장소 구현이 아니라서 이 조항에 맞지 않는다.
- Decision: `DeviceDateProvider`는 `IDateProvider` 옆 `4.Domain`에 두고, `AttendanceManager`가 `Awake`에서 만든다. Manager는 만든 뒤 `IDateProvider` 타입으로만 들고 쓴다. 규칙 문서에 예외를 더하지 않는다. Manager는 원래 Domain을 참조할 수 있으므로 Domain 클래스를 만드는 일에 예외 조항이 필요 없다.
- Alternatives:
  - (a) `5.Repository`에 둔다. 고르지 않은 이유: 저장소 구현이 아니므로 "Repository는 어디에 어떻게 저장하는지만 안다"는 계층 정의와 맞지 않고, Manager가 만드는 근거도 예외 조항 밖이 된다.
  - (c) 규칙 문서에 예외를 추가한다. 고르지 않은 이유: 기기 시계를 읽는 짧은 코드 하나 때문에 규칙을 바꿀 일이 아니다. (b)로 규칙 변경 없이 해결된다.
- Consequences:
  - 좋은 점: 규칙 문서를 바꾸지 않는다. 날짜 출처를 바꾸는 자리는 `IDateProvider` 구현 한 곳이다. 엔티티는 날짜를 인자로 받으므로(ADR-4) `DeviceDateProvider` 없이 테스트한다.
  - 단점: `DateTime.Today`는 실행 때마다 값이 달라서 Domain 안에 실행 환경에 따라 결과가 바뀌는 코드가 한 줄 들어간다. Unity 화면과 저장 방식을 모른다는 Domain 조건에는 맞지만 순수 계산은 아니다.
  - 단점: 서버가 날짜를 판정하도록 바꿀 때 서버를 부르는 구현은 Domain에 둘 수 없다. 그때는 다른 계층으로 옮겨 계층을 다시 정해야 한다(ADR-8).

### ADR-2 (T2): 보상 표 검증 규칙의 위치

상태: 확정

- Context:
  - 보상 표는 항목 수가 7이고, 수량이 0 초과이며, 종류가 Gold·Gem이어야 한다. 어기면 Manager가 시작할 때 예외로 알린다(정의서 3장). 9장 테스트에도 보상 표 검증이 들어 있다.
  - `UpgradeManager`는 표 검증(`CreateUpgrades`)을 Manager 안에서 한다. Manager는 MonoBehaviour라 EditMode 테스트로 돌리기 어렵다.
- Decision: 검사 규칙(항목 수 7, 수량 0 초과, 종류 Gold·Gem)은 `AttendanceRewardTableSO`(`4.Domain`)에 두고, `AttendanceManager`가 시작할 때 불러서 틀리면 예외를 던진다. 검사 규칙을 EditMode로 테스트하기 위해서다.
- Alternatives:
  - (a) Manager가 직접 검사한다. `UpgradeManager`와 같은 모양이다. 고르지 않은 이유: 규칙이 MonoBehaviour 안에 있어 EditMode로 테스트할 수 없다.
- Consequences:
  - 좋은 점: 보상 표의 세 가지 검사 규칙을 EditMode 테스트로 확인한다(정의서 9장). Manager가 시작할 때 예외로 알린다는 규칙 문서의 방침은 그대로 지킨다.
  - 단점: 업그레이드는 표 검사가 Manager 안에 있어서 출석과 모양이 다르다. 검수할 때 두 도메인의 검사 위치가 다르다는 점을 알고 읽어야 한다.
  - 단점: 테스트에서 표를 만들려면 ScriptableObject 인스턴스를 만들어 값을 채워야 한다. 업그레이드 테스트가 `JsonUtility`로 기획 값을 채운 것처럼 필드를 채우는 방법을 구현 때 정해야 한다.
  - 구현 때 정할 것: `Validate`가 틀린 점을 돌려주고 Manager가 예외를 던지는지, `Validate`가 직접 던지는지.

### ADR-3 (T3): 파생 값(오늘 받을 칸, 체크 칸 수, 오늘 받았는가)의 계산 주체

상태: 확정 (ADR-6의 결과)

- Context:
  - 파생 값은 저장하지 않고 두 값과 오늘 날짜에서 계산한다(정의서 2장). 화면은 이 값으로 칸 3상태, 버튼, 메시지, `RedDot`을 그린다.
  - 규칙 문서는 화면이 규칙과 저장을 모른다고 정한다. 업그레이드에서는 `UpgradeManager.ClickPower`처럼 Manager가 읽을 때마다 계산해 내어 준다.
- Decision: `AttendanceManager`가 자기 `IDateProvider`에서 오늘 날짜를 받아 엔티티의 규칙 메서드로 파생 값을 계산하고 읽기 전용으로 내어 준다. 화면과 UseCase는 날짜를 직접 묻지 않는다.
- Alternatives:
  - (a) 화면이 `IDateProvider`를 직접 부른다. 고르지 않은 이유: 화면이 날짜 출처를 알게 되고 날짜를 읽는 곳이 여러 군데로 늘어 "날짜 판정은 한 곳"이라는 원칙이 깨진다.
- Consequences:
  - 좋은 점: 날짜를 읽는 곳이 Manager 한 곳이라 화면은 날짜를 모른다. `UpgradeManager.ClickPower`와 같은 읽기 방식이라 검수하기 쉽다.
  - 단점: Manager가 읽을 때마다 날짜를 다시 읽으므로 자정에 걸리면 같은 화면 안에서 두 값이 어긋날 수 있다. 화면이 값을 따로따로 읽지 않고 한 번 그릴 때 한꺼번에 읽도록 구현에서 신경 써야 한다.
  - 단점: Manager의 읽기 인터페이스가 파생 값만큼 늘어난다.

### ADR-4 (T4): 엔티티(`Attendance`)가 오늘 날짜를 받는 방식

상태: 확정 (ADR-6의 결과)

- Context:
  - 엔티티는 받은 칸 수와 마지막 수령 날짜를 들고, 받을 수 있는지와 수령 같은 규칙을 가진다. `Upgrade` 엔티티는 시계나 저장소 같은 바깥 의존이 없다.
  - 날짜를 어떻게 받는가에 따라 엔티티가 시계에 묶일지, 테스트가 어떤 모양이 될지가 정해진다.
- Decision: 엔티티의 규칙 메서드는 오늘 날짜를 인자로 받는다. 엔티티는 `IDateProvider`를 들지 않는다. 날짜는 Manager가 `IDateProvider`에서 한 번 읽어 넘긴다.
- Alternatives:
  - (a) 엔티티가 `IDateProvider`를 들고 있다. 고르지 않은 이유: 엔티티가 시계에 묶여 `Upgrade`와 모양이 달라지고, 테스트마다 가짜 `IDateProvider`를 만들어야 한다.
- Consequences:
  - 좋은 점: 엔티티는 순수하게 남고, 테스트는 날짜 값만 넘기면 된다. 자정 경계 테스트가 쉽다.
  - 단점: 호출하는 쪽이 매번 날짜를 넘겨야 하고, 잘못된 날짜를 넘길 수 있다. Manager가 한 동작 안에서 날짜를 한 번만 읽어 `CanExecute`와 수령에 같은 값을 넘기도록 해야 한다.
  - 후속 수정: 정의서 9장의 「가짜 `IDateProvider`」는 「날짜 값을 직접 넘김」으로 바뀐다. 이 PRD 작업에서는 정의서를 고치지 않았다.

### ADR-5 (T5): 앱 복귀(포그라운드) 감지와 변경 이벤트 발행 주체

상태: 확정

- Context:
  - 앱이 다시 앞으로 돌아올 때 날짜를 다시 판정하고, 받을 수 있는 상태가 달라졌으면 변경 이벤트를 한 번 내야 한다(정의서 5장, 6장). 이 이벤트로 `RedDot`과 열린 창이 함께 갱신된다.
  - 규칙 문서에서 Manager는 상태의 유일한 입구이고 변경 이벤트를 한 번 내는 곳이다. 화면은 그 이벤트를 구독해 다시 그린다.
  - 이 동작은 EditMode 테스트가 아니라 Play로 확인한다(ADR-6).
- Decision: `AttendanceManager`가 `OnApplicationFocus`로 앱 복귀를 감지한다. 돌아오면 `IDateProvider`로 오늘 날짜를 다시 판정하고, 받을 수 있는 상태가 이전과 달라졌을 때만 변경 이벤트를 한 번 낸다.
- Alternatives:
  - (b) 화면(HUD 버튼, 팝업)이 각자 감지한다. 고르지 않은 이유: 화면마다 따로 감지하면 `RedDot`과 출석 창이 서로 다른 때에 바뀐다. 감지 코드도 화면 두 곳에 중복되고, 규칙 문서의 "화면은 이벤트가 올 때만 다시 그린다"와 맞지 않는다.
- Consequences:
  - 좋은 점: 감지와 이벤트가 한 곳이라 `RedDot`과 열린 창이 같은 시점에 갱신된다. 화면은 새 코드 없이 기존 변경 이벤트 구독으로 따라온다.
  - 단점: Manager가 이전의 "받을 수 있는가" 상태를 기억하고 비교해야 한다. 상태 하나를 더 들고 있게 된다.
  - 단점: MonoBehaviour 안의 동작이라 EditMode 테스트로 확인할 수 없다. Play에서 기기 날짜를 바꿔 가며 직접 확인해야 한다. 확인 도구는 넣지 않고, 이 확인은 1장 성공 기준에 적었다.
  - 단점: `OnApplicationFocus`는 플랫폼에 따라 시작할 때도 불릴 수 있고 에디터에서는 Game 뷰의 포커스에도 반응한다. 이전 상태와 같으면 이벤트를 내지 않는 비교가 필요하고, Play 확인 때 이 경우를 포함해야 한다.
  - 한계: 앱이 계속 앞에 있는 채로 자정을 넘기는 경우는 이 감지로 잡히지 않는다(정의서 6장에서 이미 허용했다).

### ADR-6 (T6): 전체 구조와 파일, 폴더, 이름 구성

상태: 확정 (구조 선택). 일부 이름은 구현 때 확정한다.

- Context:
  - 출석은 상태(받은 칸 수, 마지막 수령 날짜)와 규칙(받을 수 있는가, 수령, 체크 칸 수)이 있고 보상 수령이 `CurrencyManager`와 이어진다. `outgame.md`의 5계층을 따라야 한다.
  - 우리는 업그레이드를 엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스로 만들어 봤다. 받은 코드를 읽고 검수할 수 있어야 하므로 같은 모양이 필요하다.
  - 구조 후보는 세 가지였다: 엔티티형(업그레이드 패턴 복제), 값 객체와 화면 스냅샷형, 서비스 통합형.
- Decision: 엔티티형을 쓴다(업그레이드와 같은 모양).
  - `Attendance` 엔티티가 `ClaimedCount`와 `LastClaimDate`를 `private set`으로 들고, 규칙 메서드는 오늘 날짜를 인자로 받는다(ADR-4). 바깥에는 `IReadOnlyAttendance`로 읽기만 내어 준다.
  - `AttendanceManager`(`SingletonBehaviour<T>`)가 엔티티 하나, `IAttendanceRepository`, `IDateProvider`를 들고 파생 값을 내어 주며(ADR-3), 수령 뒤 저장하고 변경 이벤트를 한 번 낸다.
  - `ClaimAttendanceUseCase`가 `CanExecute`/`Execute`로 `AttendanceManager`와 `CurrencyManager`를 이어 준다. 순서는 `CanExecute` 확인 → 오늘 칸의 보상을 먼저 읽어 둠 → 출석 기록 → 읽어 둔 보상 지급이다.
  - 저장소: `IAttendanceRepository`(Domain)와 `PlayerPrefsAttendanceRepository`(Repository). 두 값을 함께 검사해야 하므로 `Load`는 업그레이드처럼 항목별로 나뉘지 않고 한 번에 상태를 돌려준다.
  - 구성:

    ```
    Assets/01_Script/Outgame/Attendance/
      2.UseCase/    ClaimAttendanceUseCase
      3.Manager/    AttendanceManager
      4.Domain/     Attendance, IReadOnlyAttendance, IAttendanceRepository,
                    IDateProvider, DeviceDateProvider, AttendanceRewardTableSO
      5.Repository/ PlayerPrefsAttendanceRepository
    Assets/01_Script/UI/Attendance/
                    UI_AttendancePopup
                    HUD 버튼 스크립트 (이름은 구현 때 확정)
    Assets/07_Data/AttendanceRewardTable.asset
    Assets/01_Script/Tests/Editor/Attendance/   Domain 테스트
    ```

  - `DeviceDateProvider`는 `4.Domain`에 두고 Manager가 `Awake`에서 만든다(ADR-1). 보상 표 검증은 `AttendanceRewardTableSO`에 두고 Manager가 시작할 때 부른다(ADR-2). 앱 복귀는 Manager가 `OnApplicationFocus`로 감지한다(ADR-5). 연출은 `UI_AttendancePopup`이 끈다(ADR-7).
  - Hierarchy: `AttendanceManager`는 `--- Manager ---` 아래에 두고 `DontDestroyOnLoad`는 쓰지 않는다. 팝업은 `--- UI ---` 아래의 기존 배치를 쓴다.
- Alternatives:
  - 안 B (값 객체와 화면 스냅샷형): `AttendanceState` 불변 값 객체, 순수 규칙 함수, 화면용 `AttendanceView`를 쓰는 안이다. 고르지 않은 이유: 엔티티 없이 상태를 통째로 교체하고 `AttendanceView`가 이벤트 인자가 되어 `Upgrade`/`IReadOnlyUpgrade`와 읽는 모양이 달라진다. 이 안의 장점인 깨짐 검사 일원화와 앱 복귀 이벤트의 값 비교 테스트는 포기한다.
  - 안 C (서비스 통합형): `IAttendanceService`가 불러오기, 날짜 판정, 수령, 저장을 맡는 안이다(`IAuthService` 선례). 고르지 않은 이유: 규칙이 `5.Repository`에 들어가 "Repository는 규칙을 갖지 않는다"와 어긋나므로 규칙 문서에 예외가 필요하고, 규칙 테스트도 가장 번거롭다. 서버 전환이 쉽다는 장점은 이번 선택의 기준이 아니다(서버 판정으로 바꾸면 어느 안이든 수령 유스케이스가 서버 응답을 기다리게 바뀐다. ADR-8 참고).
- Consequences:
  - 좋은 점: 업그레이드와 모양이 같아 받은 코드를 읽고 검수하기 쉽다. 엔티티는 날짜 값만 넘겨 EditMode로 테스트할 수 있다. 계층 규칙(`outgame.md`)에 예외를 더하지 않아도 된다.
  - 단점: `Attendance` 엔티티의 규칙은 테스트하기 쉽지만, 앱 복귀 때 이벤트가 한 번 나는지는 MonoBehaviour인 Manager 안에 있어 EditMode로 확인하기 어렵다. Play로 확인한다. 정의서 9장의 마지막 테스트 항목은 1장 성공 기준의 Play 확인으로 옮겼다.
  - 단점: 깨진 저장값의 검사가 저장소(두 값을 함께 읽는 자리)와 엔티티 생성 검사 두 곳에 걸칠 수 있다. 구현할 때 검사 규칙이 한 곳에서 정해지도록 맞춰야 한다.
  - 단점: 파생 값 계산이 Manager의 읽기 인터페이스로 늘어난다(ADR-3).
  - 단점: `Load`가 두 값을 함께 돌려줘야 해서 `IUpgradeRepository`의 항목별 `LoadLevel`/`SaveLevel`과 모양이 조금 다르다. "저장은 바뀐 항목만"은 두 값이 항상 함께 바뀌므로 한 번에 저장하는 것으로 해석한다.
  - 후속 수정: 정의서 7장, 9장, 12장은 이 결정에 맞게 고쳐야 한다. 이 PRD 작업에서는 고치지 않았다.

### ADR-7 (T7): 수령 연출 4종(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`)을 끄는 주체

상태: 확정

- Context:
  - 수령 연출은 이번에 넣지 않는다. 프리팹이 연출을 켠 채로 있다면 누군가 꺼야 하고, 프리팹은 받은 그대로 두는 원칙이 있다.
  - `UI_AttendancePopup.prefab`을 읽어 확인한 결과(`m_IsActive`):
    - `Confetti` 1개(팝업 루트 바로 아래, 화면 전체 크기), `FxGlow` 1개, `FxRays` 1개, `Sparkle` 8개가 모두 기본으로 켜져 있다.
    - 컴포넌트는 `Image`, `TextMeshProUGUI`, `Button`, `GraphicRaycaster`뿐이다. `Animator`, `ParticleSystem`, 직접 만든 스크립트가 없어 움직이지 않는 그림이지만, 켜 둔 채로 두면 창이 열릴 때 항상 보인다.
    - 칸의 `Highlight`(기본 꺼짐) 아래에 `Sparkle`이 있다. 오늘 받을 칸이 `Highlight`를 켤 때 `Sparkle`이 함께 나타난다. 확인한 칸 기준이고 칸마다 구조가 같은지는 확인하지 못했다.
    - 정의서의 4종 목록에 없는 `FxSparkle` 1개도 켜져 있다(`Window` 아래 한 오브젝트의 자식).
    - 칸의 `ReadyBg`는 기본으로 켜져 있고 `Check`와 `Highlight`는 꺼져 있다(확인한 범위). 칸 3상태를 그릴 때 코드가 켜짐과 꺼짐을 모두 명시해 줘야 한다.
- Decision: 연출 오브젝트는 출석 화면 코드(`UI_AttendancePopup`)가 시작할 때 끈다. `Confetti`, `Sparkle`, `FxGlow`, `FxRays`가 대상이다. 프리팹 파일을 손으로 고치지 않는다. 다만 Editor에서 `UI_AttendancePopup` 스크립트를 붙이고 연출 오브젝트를 연결하는 일은 한다.
- Alternatives:
  - (b) 프리팹 쪽에서 처리한다(프리팹에서 연출 오브젝트의 켜짐 상태를 바꿔 둔다). 고르지 않은 이유: 받은 프리팹의 내용을 바꾸지 않는 원칙(`CLAUDE.md`)과 충돌하고 이번 요청의 범위 밖이다.
- Consequences:
  - 좋은 점: 프리팹의 그림과 배치는 받은 그대로 두고 스크립트 연결만 더한다. 나중에 연출을 넣을 때 이 끄는 코드를 지우거나 켜는 코드로 바꾸면 되어 영향이 작다.
  - 좋은 점: 연출을 시작할 때 한 번 끄면 이후 `Highlight`를 켜도 `Sparkle`은 다시 나타나지 않는다(자식의 켜짐 상태는 따로이기 때문).
  - 단점: 코드가 연출 오브젝트의 이름과 자리를 알게 된다. 특히 `Sparkle`은 8개이고 이름이 겹쳐 이름만으로 하나를 찾을 수 없으므로, `[SerializeField]`로 연결하려면 Editor에서 프리팹의 연결을 한 번 해 줘야 한다. 대상이 많아 연결이 늘어난다.
  - 단점: 프리팹이 바뀌어 연출 오브젝트가 늘어나면 코드가 모르는 연출이 켜진 채 남을 수 있다.
  - 구현 때 정할 것: `FxSparkle`을 연출로 보고 같이 끌지. 칸마다 `Sparkle`의 위치가 같은지와 연결 방법(직접 연결 또는 이름 탐색)을 Editor에서 확인한다.

### ADR-8 (T8): 저장 범위 (로컬 `PlayerPrefs` vs 서버 저장)

상태: 확정 (정의서에서 이미 확정한 결정)

- Context:
  - `CLAUDE.md`의 범위에는 「게임 서버 저장」이 있지만, 이번 출석은 계정별 로컬 `PlayerPrefs`에 저장하기로 정의서 4장에서 확정했다. 기기 시계 날짜 판정과 시계 조작 허용도 2장에서 확정했다.
  - 서버 전환은 나중 일이다.
- Decision: 이번 출석은 로컬 `PlayerPrefs` 저장과 기기 날짜 판정으로 만든다. 서버 저장과 서버 날짜 판정은 별도 작업이다.
- Alternatives:
  - (b) 이번에 서버 저장을 포함한다. 고르지 않은 이유: 정의서에서 서버 판정과 서버 저장을 이번 범위 밖으로 이미 확정했다.
- Consequences:
  - 좋은 점: 범위가 작고, 저장소 교체 지점이 `IAttendanceRepository` 한 곳이다.
  - 단점: 기기 시계와 `PlayerPrefs`를 조작하면 출석을 반복해서 받을 수 있다(시계 조작은 이번에 막지 않기로 했다).
  - 단점: 서버 전환은 저장소 구현이나 `IDateProvider` 구현만 바꿔서 끝나지 않는다. 서버가 날짜를 판정하면 수령 유스케이스가 서버 응답을 기다리도록 바뀌고, `Manager`와 화면의 버튼 처리도 영향을 받는다. 동기 `IDateProvider.Today`의 교체만으로 가능한 것은 서버가 오늘 날짜를 알려 주는 데까지다. 이는 구조 안(ADR-6의 A, B, C)과 무관하게 같다.
  - 후속 수정: 정의서 4장의 「서버 저장으로 옮길 때는 저장소 구현만 바꾼다」와 2장의 「나중에 서버가 날짜를 판정하도록 바꾼다」는 이 단점을 반영해 다듬어야 한다. 이 PRD 작업에서는 정의서를 고치지 않았다.

## 4. Out of Scope

이번 범위에 넣지 않는다. 필요하면 별도 요청으로 더한다.

- 로그인 직후 출석 창 자동 열기
- 시계 조작 방어(서버 날짜 판정). 서버 판정으로 바꾸는 일은 `IDateProvider` 구현 교체만으로 끝나지 않는다. 수령 유스케이스가 서버 응답을 기다리도록 바뀌므로 별도 작업이다(ADR-8).
- 서버 저장. 이번에는 로컬 `PlayerPrefs`이고 서버 전환은 별도 작업이다. 저장소 교체만으로 끝나지 않는다(ADR-8).
- `PlayerPrefs` 값 조작 방어(체크섬, 암호화)
- 빠진 날 표시, 초기화 안내
- 깨진 저장값을 기본값으로 돌렸다는 안내 화면. 기본값으로 돌린 곳에서 경고 로그 한 줄만 남긴다.
- 수령 연출을 만들거나 켜는 일(`Confetti`, `Sparkle`, `FxGlow`, `FxRays`). 단 프리팹에 켜진 채로 있는 연출 오브젝트를 `UI_AttendancePopup`이 시작할 때 끄는 일은 이번 범위 안이다(ADR-7).
- 수령 후 창 자동 닫기. 창은 열어 둔 채 체크, 버튼, 메시지, `RedDot`만 갱신한다.
- 수령 결과 안내(「골드 100 획득」 같은 문구나 토스트)
- 효과음과 버튼 피드백
- 다음 출석까지 남은 시간 표시(`Update` 감시가 필요하다)
- 출석 창을 연 채 자정을 넘길 때의 실시간 갱신(`Update` 감시). 닫았다 다시 열면 맞는다(ADR-5).
- 7일차 강조(색, 크기, 문구 추가)
- 수령 도중 종료 시 미지급 보상 복구(세 번째 저장 값이 필요하다). 정의서 6장에서 보상만 잃을 수 있음을 허용했다.
- 누적·연속 출석 일수 표시(새 저장 값이 필요하다)
- 보상 표의 Inspector 검증(`OnValidate`). 검사는 시작할 때 Manager가 한다(ADR-2).
- 날짜를 옮기는 디버그 도구와 PlayMode 테스트. 앱 복귀는 Play에서 기기 날짜를 바꿔 확인한다(1장 성공 기준).
- 프리팹과 씬 파일을 손으로 고치는 일. 스크립트 붙이기와 오브젝트 연결은 Editor에서 한다(ADR-6, ADR-7).

## 5. 용어 정의

| 말 | 이름 | 설명 |
| --- | --- | --- |
| 출석 | Attendance / AttendanceManager | 하루 한 번 보상을 받는 기능과 그 Manager |
| 받은 칸 수 | ClaimedCount | 현재 바퀴에서 받은 칸 수. 0~7 |
| 마지막 수령 날짜 | LastClaimDate | 시각 없는 날짜. 없으면 한 번도 안 받은 것 |
| 출석 보상 | AttendanceRewardTableSO | 7칸 보상 기획 값(`AttendanceRewardTable.asset`) |
| 보상 수령 | Claim | 오늘 칸의 보상을 받는 동작 |
| 골드·젬 | CurrencyType.Gold·Gem | 보상 종류 |
| 재화 | Currency | 종류와 수량을 가진 값 객체 |
| 오늘 날짜 | IDateProvider.Today | 날짜 판정을 모으는 약속 |
| 오늘 받을 칸 | (파생 값) | `ClaimedCount % 7 + 1`. 오늘 받았으면 없음 |
| 체크로 보일 칸 수 | (파생 값) | 화면에 체크로 보이는 칸 수. 새 바퀴 첫 열람 때 0 |
| 변경 이벤트 | (AttendanceManager) | 수령·앱 복귀로 상태가 달라질 때 한 번 내는 알림 |
