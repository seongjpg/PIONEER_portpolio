<div align="center">

# Pioneer

<p>오브젝트를 배치해 목표를 획득하는 3D 퍼즐 게임</p>

<p>
  <img src="https://img.shields.io/badge/Unity-6.3_LTS-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6.3 LTS">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge" alt="C#">
  <img src="https://img.shields.io/badge/Windows-0078D6?style=for-the-badge" alt="Windows">
  <img src="https://img.shields.io/badge/Android-3DDC84?style=for-the-badge&logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/AI-Claude-D97757?style=for-the-badge&logo=claude&logoColor=white" alt="Claude">
</p>

<p><a href="README.md">한국어</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a></p>

<p><b>▶ 시연 영상</b> (그림을 누르면 YouTube로 이동합니다)</p>

<a href="https://youtu.be/SmlBAjFNPds"><img src="https://img.youtube.com/vi/SmlBAjFNPds/maxresdefault.jpg" width="480"></a>

</div>

---

5인 팀의 팀장으로서 게임의 핵심 규칙을 기획하고, 공 이동·오브젝트·맵 로드, UI의 구조 및 흐름을 설계했습니다. 

팀원들은 제가 직접 설계한 구조를 기반으로 오브젝트와 컨텐츠를 추가했습니다.

| 항목 | 내용 |
|---|---|
| 장르 | 3D 퍼즐 |
| 기간 | 2026.10 ~ (개발 중) |
| 팀 | 5명, 팀장 |
| 환경 | Unity (2022.3 LTS → 6.3 LTS), C#, Windows, Android |

**Preview Code:** ['GridObject'](src/Objects/GridObject.cs) 오브젝트의 공통 기반 · ['BallController'](src/Ball/BallController.cs) 공 이동 로직 · ['MapLoader'](src/InGame/MapLoader.cs) 맵 교체 로직

> 해당 레포지토리는 실제 레포지토리에서 일부 코드만을 담은 레포지토리입니다.
>
> 실제 저장소는 출시를 위해 사용하고 있으므로, 이 저장소만으로는 빌드되지 않습니다.

## 목차

- [게임 소개](#게임-소개)
- [담당 범위](#담당-범위)
- [결정사항](#결정사항)
- [AI 협업](#ai-협업)
- [핵심 구조](#핵심-구조)
- [문제 해결](#문제-해결)
  - [1. 에셋 교체로 인해 발생한 맵과 UI의 관리의 어려움](#1-에셋-교체로-인해-발생한-맵과-ui의-관리의-어려움)
  - [2. 의도하지 않은 풀이의 탐색 난항](#2-의도하지-않은-풀이의-탐색-난항)
  - [3. 정지해도 맵이 처음 상태로 돌아가지 않음](#3-정지해도-맵이-처음-상태로-돌아가지-않음)
- [회고와 다음 과제](#회고와-다음-과제)

## 게임 소개

주어진 오브젝트를 빈 칸에 놓고 출발 방향을 정한 뒤 실행하여 목표를 획득하는 퍼즐 게임입니다.

<p><img src="docs/images/play.gif" width="720"></p>

```mermaid
flowchart LR
  A["배치"] --> B["실행"] --> C["결과 확인"]
  C -->|별을 모두 획득| D["클리어"]
  C -->|실패| A
```

### 1. 배치

서랍의 오브젝트를 빈 칸에 놓고 출발 방향을 정합니다.

<img src="docs/images/edit.png" width="720">

### 2. 실행

공이 플레이어가 정한 방향으로 움직이며 오브젝트와 상호작용합니다.

예시 이미지에서는 모루를 획득하여 쇠 공 속성을 획득하였습니다.

<img src="docs/images/run.png" width="720">

### 3. 클리어

별을 모두 모으면 클리어입니다. 실패하면 다시 배치를 할 수 있습니다.

<img src="docs/images/clear.png" width="720" alt="별을 모두 모아 Clear 창이 나타난 화면">

### 기획 기준

기획한 규칙과 그 이유입니다. 이 중 별의 순서 규칙을 없앤 것은 팀 회의를 거쳐 정했습니다.

| 기획 기준 | 이유 |
|---|---|
| 같은 배치는 항상 같은 결과 | 일관적으로 동작하는것이 게임의 핵심 |
| 실패 창 없이 바로 편집으로 복귀 | 배치를 수정하기까지 소요되는 시간 최소화 |
| 별은 순서와 상관없이 획득 | 경로 설계를 유연하게 할 수 있으며, 힌트로 작용할 여지를 줄였음 |

## 담당 범위

| 영역 | 나 | AI | 팀원 |
|---|---|---|---|
| 팀 운영 | 팀장. 역할 분담, 회의 진행, PR 병합 | 문서 초안 작성 | 담당 기능 개발 |
| 규칙과 구조 | 기획, 설계, 결정 | 질문, 검토 | 회의에서 함께 논의 |
| 공, 맵 로드, 게임 흐름 | 구조 제시, 검수, 적용 | 초기 코드 작성 | 기능 추가 |
| 오브젝트 | 기반 구조 제시 | 기반 클래스 및 프로토타입 제작 | 14종 추가 |
| UI | 화면 흐름 결정, 적용 | 초기 코드 작성 | 디자인, 배치 UI 고도화 |
| 맵 | 제작 방식, 월드 5의 15개 제작 | – | 나머지 월드 제작 |
| 맵 검증기 | 통과 기준과 정밀도 결정, 적용 | 구현, 탐색 개선 | 일부 규칙 수정 |
| 아트 | – | 3D 모델의 초안 스프라이트 | 제작 |

- 공개한 코드 10개는 제가 구조를 제시하고 Claude가 작성했습니다.
- AI 열은 제 작업에 사용한 Claude를 기준으로 적었습니다. 아트만 팀원이 GPT를 활용했습니다.
- 사운드는 오픈 소스 음원을 사용합니다.

## 결정사항

AI가 만든 초안이나 제안을 그대로 쓰지 않고 바꾼 결정입니다.

| 초안 | 확정 | 이유 |
|---|---|---|
| 각 UI 요소별 개별 UI 컨트롤러 사용 | 씬마다 UI 컨트롤러 1개 | 화면 전환의 책임을 한곳에 모으기 위해 |
| 일부 오브젝트만 이동 인터페이스 구현 | 모든 오브젝트가 이동·상태 인터페이스를 구현 | 공이 오브젝트를 같은 방식으로 다루도록 |
| 맵 로더가 맵 목록도 보유 | 목록을 'MapContainer'로 분리 | 로더의 책임 분산 |
| 검증기를 빠른 칸 단위로 계산 | 'FixedUpdate' 단위로 계산 | 발사체의 타이밍까지 일관적으로 맞추어야 함 |

## AI 협업

구조를 정하고 AI에게 초안 작성을 지시하였습니다.

AI의 결과를 검수한 뒤 다음 단계로 넘어갔습니다.

```mermaid
flowchart LR
  A["요구사항 작성<br/>(나)"] --> B["모호한 점 질문<br/>(AI)"]
  B --> C["구조와 범위 결정<br/>(나)"]
  C --> D["본문 없는 골격 작성<br/>(AI)"]
  D --> E["검수와 수정 지시<br/>(나)"]
  E --> F["구현과 시험<br/>(AI + 나)"]
  F --> G["병합과 팀 공유<br/>(나)"]
```

## 핵심 구조

### 전체 구조

```mermaid
flowchart TB
  subgraph Editor["에디터 전용 도구 (빌드 미포함)"]
    direction LR
    Validator["<b>맵 검증기</b><br/>정답 탐색<br/>물리 재검증"]
    ArtTool["<b>아트 도구</b><br/>바닥 베이크<br/>미리보기"]
  end
  subgraph Game["Pioneer C# 스크립트"]
    subgraph UI["UI"]
      direction LR
      Title["<b>Title</b><br/>월드·맵 선택<br/>설정"]
      Shared["<b>Shared</b><br/>진입점, 씬 전환<br/>맵 목록, 오디오"]
      InGame["<b>InGame</b><br/>편집·실행·클리어 상태<br/>배치 명령, 입력<br/>MapLoader"]
    end
    Art["<b>Art</b><br/>맵 테마<br/>3D 외형"]
    Object["<b>Object</b><br/>맵 격자, 배치 목록<br/>ObjectTile, PlaceableTile<br/>GridObject, 파생 오브젝트"]
    Ball["<b>Ball</b><br/>BallController<br/>BallMovement<br/>상태, 화면 표시"]
    Data["<b>Data</b><br/>ISaveRepository<br/>진행도, 설정"]
    Sound["<b>Sound</b><br/>오브젝트 효과음"]
  end
  Unity["<b>Unity Engine</b><br/>Tilemap · Physics 2D<br/>ScriptableObject · uGUI<br/>Input Manager<br/>Audio Mixer<br/>SceneManager"]
  Shared -->|"저장 · 불러오기"| Data
  Validator -.->|"자동 조작 · 검증"| InGame
  ArtTool -.->|"베이크 · 미리보기"| Art
  InGame -->|"배치 · 실행 제어"| Object
  InGame -->|"발사 · 정지"| Ball
  Art -->|"외형 연결"| Object
  Object <-->|"이동 · 상태 변경"| Ball
  Object --> Sound
  Game --- Unity
```

공개하지 않은 코드는 클래스 이름 대신 역할로 표시했습니다.

### 공과 오브젝트의 연결

```mermaid
flowchart LR
  Tile["ObjectTile / PlaceableTile"] -->|실행 시 생성| Obj["GridObject"]
  Obj --> New["팀원이 추가한<br/>오브젝트 14종"]
  Ball["BallController"] -->|"이동 변경 · 상태 변경"| Obj
  Loader["MapLoader"] -->|"맵 씬 Additive 로드"| Map["MapRoot"]
  Obj -->|등록| Map
```
- **공은 오브젝트 공통 규칙을 따름.** ['IBallMovementChanger'](src/Ball/IBallMovementChanger.cs)는 이동을, ['IBallStateChanger'](src/Ball/IBallStateChanger.cs)는 별 획득이나 사망 같은 상태를 바꿉니다. 이동 방향은 ['BallMovement'](src/Ball/BallMovement.cs)에 담아 주고받습니다. 공개한 코드 시점의 구조이며, 예외는 "회고와 다음 과제"에 적었습니다.
  
- **최소한을 재정의.** ['GridObject'](src/Objects/GridObject.cs)가 기본 동작을 제공합니다. 팀원에게 예제로 제공한 ['WallObject'](src/Objects/WallObject.cs)는 멤버 2개만 재정의합니다.
  
- **일관된 이동 판정** ['BallController'](src/Ball/BallController.cs)는 'FixedUpdate' 기준으로 정렬할 시점을 정하고, 오브젝트에 닿을 때마다 공을 칸 중앙에 맞춥니다. [맵 검증기](#2-의도하지-않은-풀이의-탐색-난항)로 실제 게임 맵에서 같은 배치를 10번 실행했을 때 결과가 모두 일치하는 것을 확인했습니다.
  
- **타일 기반 프리펩 적용** ['ObjectTile'](src/Objects/ObjectTile.cs)이 실행할 때 동작 프리팹을 만들고, ['PlaceableTile'](src/Objects/PlaceableTile.cs)은 그 자리에 그대로 쓸 수 있습니다. 3D 에셋은 타일을 읽어 그에 맞는 타일 에셋을 해당 위치로 불러옵니다.
  
| 에디터에서 칠한 타일 | 같은 맵을 실행한 화면 |
|:---:|:---:|
| <img src="docs/images/tilemap.png" width="400" alt="Unity 에디터에서 길, 별, 모루 타일을 칠해 만든 맵. 놓을 수 없는 칸은 빨간 X로 표시됨"> | <img src="docs/images/run.png" width="400" alt="같은 맵을 실행해 3D 길과 별, 모루가 생성된 화면"> |

타일 그림은 맵을 제작할 때만 보이고, 실행하면 타일에서 생성된 프리팹이 대신 표시됩니다. 현재 게임에서는 'ObjectTile'이 제작 중에만 그림을 표시하고, 실행하면 'MapRoot'가 타일맵 표시를 끕니다. 

빨간 X는 오브젝트를 놓을 수 없는 칸입니다.

```
src/
├─ Ball/      공의 이동, 공과 오브젝트를 잇는 인터페이스
├─ Objects/   오브젝트 기반 클래스, 타일, 예제
├─ InGame/    맵 로드
└─ Data/      저장 인터페이스
```

## 문제 해결

### 1. 에셋 교체로 인해 발생한 맵과 UI의 관리의 어려움

- **문제:** 팀 회의에서 3D 전환을 정하면서 맵마다 배경과 모델이 달라졌습니다. 씬 하나에서 모든 맵 프리팹을 다루던 방식을 바꿔야 했습니다.
  
- **비교:** UI까지 모두 담은 맵 씬은 UI를 고칠 때마다 모든 맵 씬을 수정해야 합니다. 반면 맵만 따로 불러오면 UI와 공은 한 곳에서 관리할 수 있습니다.
  
- **해결:** 저는 맵마다 씬을 나누기로 정했고, AI가 제안한 Additive 로드를 다른 방식과 비교해 채택했습니다. 맵 씬만 불러오고 내리는 ['MapLoader'](src/InGame/MapLoader.cs)는 Claude가 작성했습니다.
  
- **결과:** 게임 로직은 2D로 유지해 기존 오브젝트 스크립트를 계속 썼습니다. 2026년 12월 21일 기준 월드 5개의 맵 씬 75개를 이 구조로 관리합니다.

### 2. 의도하지 않은 풀이의 탐색 난항

- **문제:** 오브젝트와 맵이 늘면서 가능한 배치를 손으로 모두 확인할 수 없게 됐습니다.
  
- **통과 기준:** 저는 정답이 없거나 2개 이상이면 불통과로 정하고, 모든 배치를 확인하는 에디터 도구를 기획했습니다.
  
- **재검증:** 시뮬레이터가 찾은 정답은 Unity 물리로 다시 실행하고, 하나라도 다르면 "판정 불가"로 처리합니다. 발사체의 타이밍까지 맞추도록 계산 단위를 'FixedUpdate'로 정한 것도 제 결정입니다.
  
- **구현:** Unity와 분리된 시뮬레이터와 탐색 알고리즘은 AI가 구현했습니다.
  
- **결과:** AI가 탐색을 개선한 뒤 같은 시험 맵의 실행 수가 516,532회에서 38,272회로 줄었습니다. (2026년 11월, Unity 밖의 시험 환경)
  

<img src="docs/images/validator.png" width="720" alt="정답 1개, 물리 재검증 4개 모두 일치, 같은 배치 10회 실행 결과 일치로 통과한 맵 검증기 결과 창">

실제 게임 맵의 검증 결과입니다. 정답이 1개이고, Unity 물리로 다시 실행한 4개 경우와 같은 배치를 10번 실행한 결과가 모두 일치해 통과했습니다.

### 3. 정지해도 맵이 처음 상태로 돌아가지 않음

- **문제:** 실행을 멈춘 뒤에도 스위치가 켜져 있거나 블록이 옮겨진 채 남았습니다. 같은 배치라도 다음 실행의 결과가 달라질 수 있었습니다.
  
- **원인:** 기반 클래스인 'GridObject'에는 실행 전 상태를 저장하고 되돌리는 메서드가 있었지만, 오브젝트 4종(스위치, 토글 블록, 시프트 블록, 레이저)이 이를 재정의하지 않았습니다.
  
- **해결:** 4종이 자기 상태를 저장하고 복원하도록 Claude가 코드를 작성했고, 제가 적용했습니다.

  
- **배운 점:** 제가 정한 기반 구조의 기본 동작이 비어 있어, 구현을 빠뜨려도 오류가 나지 않았습니다. 편리한 기본 동작은 빠진 구현을 숨길 수 있습니다.

## 회고와 다음 과제

- **공이 일부 오브젝트의 종류를 직접 검사합니다.** 오브젝트가 늘고 작업 기간이 늘어남에 따라 발생한 문제로, 하나의 인터페이스를 사용하던 구조를 벗어난 코드 스멜입니다. 현재 게임의 'BallController'에는 인터페이스를 참조하지않고 반사판, 파괴 벽, 포탈·파이프를 구분하는 코드가 생겼습니다. 공통 인터페이스를 사용하는 구조로 리펙토링하는 것이 과제입니다.

- **AI가 만든 검증기를 별도로 업데이트해주어야 함.** 게임 규칙이 바뀐 뒤 검증기와 어긋난 적이 있습니다. 규칙을 한곳에서 공유하는 구조로 바꾸려 합니다.

---

코드 주석은 한국어이며, 파일별 시점은 ['SOURCES.md'](SOURCES.md)에 적었습니다. 열람용 코드이므로 별도 허락 없이 복제, 수정, 배포할 수 없습니다. 팀 프로젝트의 권리는 각 기여자에게 있습니다.
