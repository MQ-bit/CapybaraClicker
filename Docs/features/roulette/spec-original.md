# 룰렛 기능 정의서

## 기능 개요
HUD의 룰렛 버튼으로 룰렛 창을 열고, 판을 돌려 멈춘 칸의 보상을 받는다. 하루에 돌릴 수 있는 횟수가 정해져 있다.

## 기능 요구사항
- HUD `TopBar` 아래의 `UI_RouletteButton`을 누르면 `UI_RoulettePopup`이 열리고, `CloseButton`을 누르면 닫힌다.
- 판(`Wheel`)은 여섯 칸이고, 칸마다 보상 아이콘(`GemIcon0`~`GemIcon5`)과 보상 수(`Amount0`~`Amount5`)를 보여 준다.
- `SpinButton`을 누르면 판이 돌다가 한 칸에 멈추고, 그 칸의 보상을 받는다. 테두리(`Ring`), 바늘(`Pin`), 가운데 단추(`Hub`)는 돌지 않는다.
- 받은 결과는 `MessageText`에 알린다.
- 남은 횟수를 `RemainingText`에 보여 주고, 다 쓰면 `SpinButton`을 누를 수 없다.
- 돌릴 수 있을 때 `UI_RouletteButton`의 `RedDot`을 켠다.
- 창과 버튼은 HUD 아래에 놓은 `UI_RoulettePopup`, `UI_RouletteButton` 프리팹을 쓴다.

## 비고
- 여섯 칸의 보상과 확률, 하루에 몇 번 돌리는지는 아직 정하지 않았다.
- 결과가 무작위라 테스트에서 결과를 고정할 방법도 정해야 한다.
