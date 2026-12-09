# 이슈 3. HUD `RedDot`과 앱 복귀 갱신 — 시그니처와 테스트 시나리오

근거: `issues.md` 이슈 3, `prd.md`. 구현 코드와 테스트 코드는 이 문서에 없다.

## 시그니처

### 새 파일

없음.

### 기존 변경

- `Assets/01_Script/Outgame/Roulette/3.Manager/RouletteManager.cs`

  ```csharp
  private int _lastRemainingCount;                 // 마지막으로 알린 남은 횟수. OnAwake 끝과 TrySpin 뒤에 지금 값을 기억한다
  private void OnApplicationFocus(bool hasFocus);  // 앞으로 올 때 오늘 날짜의 남은 횟수가 _lastRemainingCount와 다르면 기억하고 OnRouletteChanged를 한 번 낸다
  ```

- `Assets/01_Script/UI/Roulette/UI_RouletteButton.cs` — `[SerializeField] private GameObject _redDot;`(프리팹의 `RedDot`). `Start`에서 `OnRouletteChanged`를 구독해 `_redDot.SetActive(CanSpin)`, `OnDestroy`에서 null 확인 뒤 해제.
- `Assets/01_Script/UI/Roulette/UI_RoulettePopup.cs` — 판이 도는 중(`_spinTween != null`)에 온 `OnRouletteChanged`는 무시한다. 멈추면 `ShowResult`가 `Refresh`로 현재 값을 다시 그린 뒤 결과 문구를 보인다.

### 실패하는 경우

| 대상 | 조건 | 동작 |
| --- | --- | --- |
| `RouletteManager.OnApplicationFocus` | 뒤로 감(`hasFocus` false), 아직 불러오기 전 | 아무 일 없음 |
| `RouletteManager.OnApplicationFocus` | 남은 횟수가 마지막으로 알린 값과 같음(같은 날 복귀, 시작 때) | 아무 일 없음 |
| `UI_RoulettePopup` | 도는 중에 `OnRouletteChanged`가 옴 | 버튼을 켜지 않음. 멈춘 뒤 `ShowResult`가 현재 값으로 다시 그림 |

### 이슈에서 가져온 것 / 내가 정한 것

- 이슈·PRD가 정한 것: 남은 횟수로 비교(ADR-6), 도는 중 이벤트 미루기(ADR-8), `RedDot`은 남은 횟수 ≥ 1.
- 내가 추천해 정한 것(사용자 승인): 팝업에 「미룬 갱신」 표시를 두지 않고 `ShowResult`가 늘 `Refresh` 뒤 결과 문구를 쓴다. 보통 돌리기에서는 같은 값으로 다시 그릴 뿐이고, 도는 중 날짜가 바뀐 경우에도 결과 문구가 남는다.

## 테스트 시나리오

시나리오 없음: Red·Green 건너뜀

이유: 이슈가 「새로 확인할 규칙이 없다」고 정했다. `RedDot` 조건은 이슈 1의 「돌릴 수 있는가」를 그대로 쓰고, 앱 복귀 비교는 `MonoBehaviour` 콜백이라 Play로 확인한다.

## Play로 확인 (시나리오 아님)

- Given 로그인한 새 계정, When `GameScene`이 시작된다, Then `UI_RouletteButton`의 `RedDot`이 켜져 있다.
- Given 2번 돌린 계정, When `RedDot`을 본다, Then 켜져 있다. When 세 번째를 돌린다, Then `RedDot`이 꺼진다.
- Given 1번 돌린 계정(「남은 횟수: 2/3」)과 열린 룰렛 창, When 앱을 백그라운드로 보냈다가 기기 날짜를 다음 날로 바꾸고 돌아온다, Then 창을 닫지 않아도 `RemainingText`가 「남은 횟수: 3/3」, `MessageText`가 「룰렛을 돌려 보세요!」로 바뀐다.
- Given 3번을 다 돌려 `RedDot`이 꺼진 계정, When 앱을 백그라운드로 보냈다가 기기 날짜를 다음 날로 바꾸고 돌아온다, Then `RedDot`이 켜진다.
- Given 돌린 직후 결과 문구가 보이는 창, When 같은 날 앱을 백그라운드로 보냈다가 돌아온다, Then 결과 문구와 `RemainingText`가 그대로다(다시 그리지 않는다).
- Given 기기 시각을 자정 몇 초 전으로 맞춘 계정, When `SpinButton`을 누르고 판이 도는 동안 앱을 백그라운드로 보냈다가 자정이 지난 뒤 돌아온다, Then 판이 도는 동안 `SpinButton`과 `CloseButton`은 켜지지 않고, 멈춘 뒤 새 날의 남은 횟수로 다시 그려진다. 확인 뒤 기기 시각을 되돌린다.

## 완료 조건 대조

없음.
