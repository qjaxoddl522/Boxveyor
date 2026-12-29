# Boxveyor
컨베이어 벨트 위의 박스를 분류하는 모바일 아케이드 게임

[Google Play](https://play.google.com/store/apps/details?id=com.happyslime.Boxveyor)

## 🖥️ 프로젝트 소개
분류기를 터치해 박스를 같은 문양의 출구로 보내는 게임입니다. 세 번 잘못 분류하면 해고됩니다.

공장의 컨베이어 벨트를 볼 때마다 언젠가 이를 소재로 게임을 만들어 보고 싶었습니다. Unity로 자유롭게 게임을 만드는 과제를 계기로 개발을 시작해 Google Play에 출시했습니다.

<img src="https://play-lh.googleusercontent.com/y20C6oGwztncqrzUTtrm8o2esfqFaixz96pHdtXZILYDRn1PLqqD-pSTEH0xuOcVR-AIHwE__hBjoOVY-3rvag=w526-h296" width="23%" alt="Boxveyor 게임 화면 1"> <img src="https://play-lh.googleusercontent.com/CEK51QrXudzjMzhwW2Vy1VyZ95Ym6RH5-BYNW4bptV95_S1CcExaAa4ORs_U1qyj0fXcUC-9FxfN9YNNxCw7=w526-h296" width="23%" alt="Boxveyor 게임 화면 2"> <img src="https://play-lh.googleusercontent.com/pADxIGu_EVbu_ScUzLdbnQ4N0CGTwnpbmUQ5Rau-BhBFJFu70u-aTVDiN0CPBofEvvftTXtYEe649LzJBrkV=w526-h296" width="23%" alt="Boxveyor 게임 화면 3"> <img src="https://play-lh.googleusercontent.com/iJ8vW5fVIaloxvunquY9xM1FaQhn_ktjx7z48fDuXCuRAXzZXuom_evBHgGCUHtnH298WB8-teUzRk8x5W-Y=w526-h296" width="23%" alt="Boxveyor 게임 화면 4">

## ⏰ 개발 기간
* 2024.04 ~ 2024.06 (3개월)
* 1인 개발 (기획, 그래픽, 프로그래밍 직접 담당 / 사운드는 외부 에셋 사용)

## ⚙️ 개발 환경
* Unity 2022.3.23f1 → Unity 6000.0.58f2 (2026년 SDK 업데이트)
* C#, Android

## 🎮 게임 구성
### 스테이지 모드
처음에는 박스의 문양을 보고 빠르게 분류하는 것만으로도 재미있을 것이라 생각하였다. 하지만 몇 개의 스테이지를 만들어 직접 플레이해 보니 금세 단조롭게 느껴졌다.

총 24개 스테이지에 스캐너, 불량품, 폭탄 드론을 차례로 추가하였다. 새로운 기믹을 익힐 시간을 준 뒤 앞서 배운 규칙을 하나씩 더하였다. 9, 18스테이지는 보스전처럼 어렵게 구성하고, 그다음 스테이지에서 난이도를 다시 낮추었다.

* **9스테이지**에서는 두 줄로 들어오는 박스 40개를 분류해야 한다. 박스 사이의 간격이 좁고 벨트가 세 차례 빨라진다.
* **10스테이지**에서는 박스 20개가 한 줄로 들어온다. 벨트 속도를 일정하게 유지하여 스캐너를 지날 때 드러나는 문양을 기억하는 데 집중할 수 있도록 하였다.
* **18스테이지**에서는 한쪽 벨트의 스캐너를 확인하면서 다른 쪽 벨트에 섞여 들어오는 불량품도 걸러내야 한다.
* **19스테이지**에서는 다시 한 줄에서 두 방향으로만 박스를 분류한다. 스캐너와 불량품을 빼고, 폭탄을 떨어뜨리기 직전에 멈추는 드론을 길게 눌러 제거하는 규칙을 소개하였다.

### 엔드리스 모드
얼마나 오래 일하며 박스를 몇 개나 분류할 수 있는지 기록에 도전하는 모드이다. 다음 날이 되어도 남은 기회는 그대로 이어진다. 게임을 멈춰 놓고 박스의 경로를 미리 판단할 수 없도록 일시정지 기능을 제외하였다.

## 🦾 주요 로직 구성
### 컨베이어 벨트 경로 생성
같은 스테이지에 다시 도전할 때마다 똑같은 위치의 분류기를 조작하면 금세 익숙해져 단조로울 것이라 생각하였다. 스테이지별로 분류기의 수와 분기 방향은 정해 두고, 시작점과 분류기, 출구의 위치는 각각 지정한 범위 안에서 무작위로 정하였다.

<img src="docs/images/belt-routes.png" width="360" alt="분류기의 왼쪽, 아래쪽, 오른쪽에서 출발한 벨트가 각각 출구 0, 1, 2로 이어지는 예시">

그림에서 출구 2는 분류기의 왼쪽 아래에 있지만, 보라색 벨트는 오른쪽으로 출발해야 한다. 세 경로를 연결하려면 먼저 놓은 벨트가 다른 벨트의 길을 막지 않아야 한다. 이처럼 먼저 연결한 경로에 따라 결과가 달라져 **분류기를 배치할 수 있는 범위를 정하는 일**이 가장 어려웠다.

* 5×9 격자에 분류기를 배치할 때 각 방향으로 벨트가 나갈 첫 칸을 미리 비워 두었다.
* 분류기에서 가까운 출구부터 연결하였다. 첫 칸부터는 목적지에 가까워지는 방향을 무작위 순서로 탐색하고, 길이 막히면 이전 칸으로 돌아가는 백트래킹을 사용하였다. 끝내 출구까지 연결하지 못하면 맵을 다시 생성하였다.
* 스캐너의 위치는 완성된 경로를 따라 분류기에서 거꾸로 세어 정하였다. 10스테이지에서는 벨트가 어떻게 꺾여도 분류기 세 칸 앞에서 문양을 확인할 수 있다.

[스테이지별 배치 설정](https://github.com/qjaxoddl522/Boxveyor/blob/main/DeliveryBoxGame/Assets/Scripts/Manager/BeltMapManager.cs#L315-L395) · [경로 생성 코드](https://github.com/qjaxoddl522/Boxveyor/blob/main/DeliveryBoxGame/Assets/Scripts/Manager/BeltMapManager.cs#L1203-L1356)

### 벨트 사이의 박스 이동
<img src="docs/images/belt-transfer.png" width="160" alt="직선 구간과 모서리 구간에서 각 벨트가 박스를 넘겨주는 방향">

* 맵을 한 칸씩 조립하는 방식에 맞춰 각 벨트가 자기 칸에 있는 박스의 이동을 담당하도록 하였다.
* 각 벨트는 `Physics2D.Raycast`로 진행 방향에 있는 다음 벨트를 미리 찾는다. 다음 칸이 비어 있으면 그 자리를 먼저 확보하고, 박스가 도착하면 다음 벨트에 박스를 넘긴다. 직선과 모서리 모두 같은 방식으로 동작한다.

[박스 이동 코드](https://github.com/qjaxoddl522/Boxveyor/blob/main/DeliveryBoxGame/Assets/Scripts/Belt/Belt.cs#L32-L82)

## 💭 개발 회고
개발 초기에는 벨트 경로를 무작위로 연결하는 일이 어려워 맵을 직접 배치할까 고민하기도 하였다. 끝까지 구현해 같은 스테이지에서도 매번 다른 경로가 만들어지는 모습을 보았을 때 가장 뿌듯했다.

스테이지별 배치 범위와 박스 수, 속도 변화는 모두 `switch`문 안에 작성하였다. 다시 만든다면 자주 조정하는 값들을 데이터로 분리하고, 분류기의 배치 범위를 바꿔 가며 생성 결과를 확인할 수 있는 에디터를 만들고 싶다.

기말 과제로 제출한 게임을 Google Play에 출시하면서 다양한 화면 비율에 맞춰 UI를 배치하는 방법과 출시 절차를 익혔다. 만들고 싶은 게임을 구현하는 데에는 자신감이 생겼지만, 오히려 어떤 게임이 재미있는지에 대한 의문은 더 커졌다.

9스테이지를 겨우 통과한 플레이어에게 10스테이지의 스캐너는 반가운 변화였을까, 또 하나의 부담이었을까? 플레이어가 느끼는 재미와 레벨 디자인에 대해 더 알아보고 싶었고, 이 고민은 이후 정글에 들어간 계기 중 하나가 되었다.
