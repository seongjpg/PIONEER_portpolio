<div align="center">

# Pioneer

<p>A 3D puzzle game about placing objects to reach the goals</p>

<p>
  <img src="https://img.shields.io/badge/Unity-6.3_LTS-000000?style=for-the-badge&logo=unity&logoColor=white" alt="Unity 6.3 LTS">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=for-the-badge" alt="C#">
  <img src="https://img.shields.io/badge/Windows-0078D6?style=for-the-badge" alt="Windows">
  <img src="https://img.shields.io/badge/Android-3DDC84?style=for-the-badge&logo=android&logoColor=white" alt="Android">
  <img src="https://img.shields.io/badge/AI-Claude-D97757?style=for-the-badge&logo=claude&logoColor=white" alt="Claude">
</p>

<p><a href="README.md">한국어</a> · <a href="README.en.md">English</a> · <a href="README.ja.md">日本語</a></p>

<p><b>▶ Demo video</b> (click the image to open YouTube)</p>

<a href="https://youtu.be/SmlBAjFNPds"><img src="https://img.youtube.com/vi/SmlBAjFNPds/maxresdefault.jpg" width="480"></a>

</div>

---

As team lead of a five-person team, I planned the core rules of the game and designed the structure and flow of ball movement, objects, map loading, and the UI.

My teammates added objects and content on top of the structure I designed myself.

| Item | Details |
|---|---|
| Genre | 3D puzzle |
| Period | Oct 2026 – present (in development) |
| Team | 5 people, team lead |
| Environment | Unity (2022.3 LTS → 6.3 LTS), C#, Windows, Android |

**Preview Code:** [`GridObject`](src/Objects/GridObject.cs) common base for objects · [`BallController`](src/Ball/BallController.cs) ball movement logic · [`MapLoader`](src/InGame/MapLoader.cs) map switching logic

> This repository contains only part of the code from the actual project repository.
>
> The actual repository is being used to prepare for release, so this one cannot be built on its own.

## Contents

- [About the Game](#about-the-game)
- [Responsibilities](#responsibilities)
- [Decisions](#decisions)
- [Working with AI](#working-with-ai)
- [Core Structure](#core-structure)
- [Problem Solving](#problem-solving)
  - [1. Managing maps and UI after the asset change](#1-managing-maps-and-ui-after-the-asset-change)
  - [2. Finding unintended solutions](#2-finding-unintended-solutions)
  - [3. Maps not returning to their initial state after stopping](#3-maps-not-returning-to-their-initial-state-after-stopping)
- [Retrospective and Next Steps](#retrospective-and-next-steps)

## About the Game

A puzzle game where you place the given objects on empty cells, choose a starting direction, and run the ball to reach the goals.

<p><img src="docs/images/play.gif" width="720"></p>

```mermaid
flowchart LR
  A["Place"] --> B["Run"] --> C["Check result"]
  C -->|All stars collected| D["Clear"]
  C -->|Failed| A
```

### 1. Place

Place objects from the drawer on empty cells and choose the starting direction.

<img src="docs/images/edit.png" width="720">

### 2. Run

The ball moves in the direction chosen by the player and interacts with the objects.

In the example image, the ball has picked up an anvil and gained the iron ball property.

<img src="docs/images/run.png" width="720">

### 3. Clear

Collect every star to clear the map. If you fail, you can change the placement and try again.

<img src="docs/images/clear.png" width="720" alt="The Clear window shown after collecting every star">

### Design Rules

These are the rules I planned and the reasons behind them. Removing the star order rule was decided through a team meeting.

| Design rule | Reason |
|---|---|
| The same placement always gives the same result | Consistent behavior is the core of the game |
| Return straight to editing with no failure window | Minimizes the time needed to revise a placement |
| Stars can be collected in any order | Makes route planning flexible and keeps the order from acting as a hint |

## Responsibilities

| Area | Me | AI | Teammates |
|---|---|---|---|
| Team operation | Team lead: role assignment, running meetings, merging PRs | Drafted documents | Developed their assigned features |
| Rules and structure | Planning, design, decisions | Questions, review | Discussed together in meetings |
| Ball, map loading, game flow | Proposed the structure, reviewed and applied the code | Wrote the initial code | Added features |
| Objects | Proposed the base structure | Built the base classes and prototypes | Added 14 object types |
| UI | Decided the screen flow, applied the code | Wrote the initial code | Design, refined the placement UI |
| Maps | Map-making method, made the 15 maps of World 5 | – | Made the other worlds |
| Map validator | Decided the pass criteria and precision, applied the code | Implementation, search improvements | Revised some rules |
| Art | – | Draft sprites for the 3D models | Production |

- I proposed the structure of the 10 published code files, and Claude wrote the code.
- The AI column refers to Claude, which I used for my own work. The exception is art, where a teammate used GPT.
- The sound uses open-source audio.

## Decisions

These are decisions where I changed an AI draft or suggestion instead of using it as it was.

| Draft | Final | Reason |
|---|---|---|
| A separate UI controller for each UI element | One UI controller per scene | To keep responsibility for screen changes in one place |
| Only some objects implement the movement interface | Every object implements the movement and state interfaces | So the ball can treat every object the same way |
| The map loader also holds the map list | The list is separated into `MapContainer` | To spread out the loader's responsibilities |
| The validator calculates in fast, cell-sized steps | It calculates in `FixedUpdate` steps | Projectile timing also has to match consistently |

## Working with AI

I set the structure and had AI write the draft.

I reviewed the AI's output before moving on to the next step.

```mermaid
flowchart LR
  A["Write requirements<br/>(Me)"] --> B["Ask about unclear points<br/>(AI)"]
  B --> C["Decide structure and scope<br/>(Me)"]
  C --> D["Write skeleton without bodies<br/>(AI)"]
  D --> E["Review and request changes<br/>(Me)"]
  E --> F["Implement and test<br/>(AI + Me)"]
  F --> G["Merge and share with team<br/>(Me)"]
```

## Core Structure

### Overall Structure

```mermaid
flowchart TB
  subgraph Editor["Editor-only tools (not in the build)"]
    direction LR
    Validator["<b>Map validator</b><br/>Solution search<br/>Physics recheck"]
    ArtTool["<b>Art tools</b><br/>Floor baking<br/>Preview"]
  end
  subgraph Game["Pioneer C# scripts"]
    subgraph UI["UI"]
      direction LR
      Title["<b>Title</b><br/>World and map select<br/>Settings"]
      Shared["<b>Shared</b><br/>Entry point, scene change<br/>Map list, audio"]
      InGame["<b>InGame</b><br/>Edit, Run, Clear states<br/>Placement commands, input<br/>MapLoader"]
    end
    Art["<b>Art</b><br/>Map themes<br/>3D visuals"]
    Object["<b>Object</b><br/>Map grid, placement list<br/>ObjectTile, PlaceableTile<br/>GridObject, derived objects"]
    Ball["<b>Ball</b><br/>BallController<br/>BallMovement<br/>State, display"]
    Data["<b>Data</b><br/>ISaveRepository<br/>Progress, settings"]
    Sound["<b>Sound</b><br/>Object sound effects"]
  end
  Unity["<b>Unity Engine</b><br/>Tilemap · Physics 2D<br/>ScriptableObject · uGUI<br/>Input Manager<br/>Audio Mixer<br/>SceneManager"]
  Shared -->|"Save · Load"| Data
  Validator -.->|"Auto control · Validate"| InGame
  ArtTool -.->|"Bake · Preview"| Art
  InGame -->|"Place · Run control"| Object
  InGame -->|"Launch · Stop"| Ball
  Art -->|"Attach visuals"| Object
  Object <-->|"Change movement · state"| Ball
  Object --> Sound
  Game --- Unity
```

Code that is not published is shown by its role instead of its class name.

### How the Ball and Objects Connect

```mermaid
flowchart LR
  Tile["ObjectTile / PlaceableTile"] -->|Creates at runtime| Obj["GridObject"]
  Obj --> New["14 object types<br/>added by teammates"]
  Ball["BallController"] -->|"Movement change · State change"| Obj
  Loader["MapLoader"] -->|"Loads map scene additively"| Map["MapRoot"]
  Obj -->|Registers| Map
```

- **The ball follows rules shared by all objects.** [`IBallMovementChanger`](src/Ball/IBallMovementChanger.cs) changes movement, and [`IBallStateChanger`](src/Ball/IBallStateChanger.cs) changes states such as collecting a star or dying. The movement direction is passed in [`BallMovement`](src/Ball/BallMovement.cs). This is the structure at the time of the published code, and the exceptions are described in "Retrospective and Next Steps".

- **Override only the minimum.** [`GridObject`](src/Objects/GridObject.cs) provides the default behavior. [`WallObject`](src/Objects/WallObject.cs), which I gave teammates as an example, overrides only two members.

- **Consistent movement.** [`BallController`](src/Ball/BallController.cs) uses `FixedUpdate` to decide when to align, and centers the ball in the cell each time it touches an object. To back this up, the [map validator](#2-finding-unintended-solutions) ran the same placement 10 times on an actual game map, and every result matched.

- **Tile-based prefabs.** [`ObjectTile`](src/Objects/ObjectTile.cs) creates the working prefab at runtime, and [`PlaceableTile`](src/Objects/PlaceableTile.cs) can be used in its place as is. For 3D visuals, the game reads each tile and loads the matching asset at that position.

| Tiles painted in the editor | The same map at runtime |
|:---:|:---:|
| <img src="docs/images/tilemap.png" width="400" alt="A map made in the Unity editor by painting path, star, and anvil tiles. Cells where objects cannot be placed are marked with a red X"> | <img src="docs/images/run.png" width="400" alt="The same map at runtime, with the 3D path, stars, and anvil created"> |

Tile images are visible only while making a map. At runtime, the prefabs created from the tiles are shown instead. In the current game, `ObjectTile` shows its image only during editing, and `MapRoot` turns off tilemap rendering at runtime.

A red X marks a cell where objects cannot be placed.

```
src/
├─ Ball/      Ball movement, interfaces between the ball and objects
├─ Objects/   Object base class, tiles, example
├─ InGame/    Map loading
└─ Data/      Save interface
```

## Problem Solving

### 1. Managing maps and UI after the asset change

- **Problem:** When the team decided in a meeting to move to 3D, each map came to have its own background and models. We had to change the old approach, which handled every map prefab in a single scene.

- **Comparison:** If each map scene also contains the UI, every map scene has to be edited whenever the UI changes. If only the map is loaded separately, the UI and the ball can be managed in one place.

- **Solution:** I decided to split the maps into separate scenes, and chose the additive loading suggested by AI after comparing it with other approaches. Claude wrote [`MapLoader`](src/InGame/MapLoader.cs), which loads and unloads only the map scenes.

- **Result:** The game logic stayed in 2D, so we kept using the existing object scripts. As of December 21, 2026, this structure manages 75 map scenes across 5 worlds.

### 2. Finding unintended solutions

- **Problem:** As objects and maps increased, it became impossible to check every possible placement by hand.

- **Pass criteria:** I decided that a map fails if it has no solution or has two or more, and planned an editor tool that checks every placement.

- **Recheck:** Solutions found by the simulator are run again with Unity physics, and if even one differs, the result is "undetermined". Using `FixedUpdate` as the calculation step, so that projectile timing also matches, was my decision too.

- **Implementation:** AI implemented the simulator, which is separate from Unity, and the search algorithm.

- **Result:** After AI improved the search, the number of runs for the same test map fell from 516,532 to 38,272. (November 2026, in a test environment outside Unity)

<img src="docs/images/validator.png" width="720" alt="Map validator result window showing a pass: 1 solution, all 4 physics rechecks matched, and 10 runs of the same placement matched">

This is the validation result for an actual game map. It passed because it has one solution, and both the 4 cases rerun with Unity physics and the 10 runs of the same placement all matched.

### 3. Maps not returning to their initial state after stopping

- **Problem:** After a run was stopped, switches stayed on and blocks stayed where they had been moved. Even with the same placement, the next run could give a different result.

- **Cause:** The base class `GridObject` had methods to save and restore the state from before a run, but four object types (switch, toggle block, shift block, laser) did not override them.

- **Solution:** Claude wrote the code that lets these four types save and restore their own state, and I applied it.

- **Lesson:** The missing implementation caused no error, so it took time to find and fix it afterward. Even when an implementation looks complete, careful verification is needed to find unexpected bugs.

## Retrospective and Next Steps

- **The ball directly checks the type of some objects.** This came about as the number of objects and the development period grew. It is a code smell that departs from the original structure built on a single interface. In the current game, `BallController` has code that identifies reflectors, breakable walls, and portals and pipes without going through the interface. The next step is to refactor it back to the common interface.

- **The validator made by AI has to be updated separately.** It has fallen out of step with the game after a rule change. I plan to move to a structure where the rules are shared from one place.

---

Code comments are in Korean, and the version of each file is listed in [`SOURCES.md`](SOURCES.md). The code is for viewing only and may not be copied, modified, or distributed without permission. Rights to the team project belong to each contributor.
