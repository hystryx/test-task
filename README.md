# Treasure Hunt Mini-Game

A mobile mini-game on Unity: open the chests and find the winning one before the attempts run out.

<p>
  <img src="docs/images/round.png" width="240" alt="A round with twelve chests">
  <img src="docs/images/win.png" width="240" alt="The win popup with the reward">
</p>

- [Build and run](#build-and-run)
- [Architecture overview](#architecture-overview)
- [Key design decisions](#key-design-decisions)
- [Extension points and moving to a server](#extension-points-and-moving-to-a-server)
- [Trade-offs](#trade-offs)
- [Diagrams](#diagrams)
- [Stack](#stack)
- [Future work](#future-work)
- [AI usage](#ai-usage)

## Build and run

A ready APK for Android is in the [releases](https://github.com/hystryx/test-task/releases). To build the project yourself, follow the steps below.

You need Unity `6000.3.24f1` and Git in `PATH`, because some packages are installed from git URLs. An APK also needs the Android Build Support module with SDK, NDK and OpenJDK.

**In the editor**

1. Clone the repository and open the folder in Unity. The first import downloads the packages.
2. Open the scene `Assets/_Project/App/Content/Bootstrap.unity`.
3. Pick a portrait resolution, for example 1080×1920, and press Play. The game always starts from this scene.

**Player build**

Use the menu `Treasure Hunt > Build Android APK` or `Treasure Hunt > Build Windows Player`. It builds the Addressables content first, then the player. The result is `Builds/Android/TreasureHunt.apk` or `Builds/Windows/TreasureHunt.exe`.

From the command line:

```
Unity -batchmode -quit -projectPath . -executeMethod TreasureHunt.Build.PlayerBuild.Android
```

**Tests**

`Window > General > Test Runner`, the EditMode and PlayMode tabs.

**What can be configured**

| What | Where |
| --- | --- |
| Chests and attempts of each level | `Assets/_Project/Level/Content/levels.json` |
| Chest opening time | `Assets/_Project/Level/Content/Configs/ChestOpening.asset` |
| The level after which a win leads to Home | `Assets/_Project/Level/Content/Configs/LevelOrder.asset` |
| Rewards for a win | `Assets/_Project/Level/Content/Configs/LevelReward.asset` |

## Architecture overview

The application is HMVC on Playtika's Controllers Tree: the whole flow is a tree of controllers, each with an explicit lifetime and cancellation. One of the controllers manages the state of the application.

The start goes through a chain:

1. `RootController` is what we launch. It builds the global container: resources and configs.
2. `BootstrapController` loads the configs and builds the app container. On this layer the configs are already in the context, so `AppSetupController` can set up the player's data: the wallet takes its default values from a config.
3. `AppFlowController` runs the modules in a loop. A module closes with a result, and the data for the next module is made from that result.
4. `MetaSceneController` (Home) and `LevelSceneController` (a round) are the root controllers of their scenes.

Modules:

- `Level` and `Meta` are separate asmdefs and know nothing about each other. `App`, which lies outside the asmdefs, connects them.
- `Common` holds what both need: currency counters, settings.
- `Services` are closed asmdefs: resource loading, configs, wallet. They know nothing about the game; the part that gets extended is in the project.

A scene is just a set of roots, everything else is loaded as prefabs. Scenes, prefabs and configs go through one `IResourceService` with Addressables inside. A loaded resource comes back as a disposable and is attached to the controller that loaded it.

## Key design decisions

### Level

This is the main part of the project. It is a kind of MVC where the logic and the visuals are separated:

- **Only commands change the state.** `RoundState` is immutable. A command is synchronous and atomic: it takes one state and returns the next. One action of the player is a chain of commands, such as `OpenChest`, `SpendAttempt`, `GrantReward`, `FinishRound`. The state and the commands do not depend on `UnityEngine`.
- **Multiple taps on chests are handled at the input level.** While the opening animation plays, the player can freely change their choice: `LevelInputController` cancels the current opening and starts a new one. Only when the animation has finished does it run the actual request that changes the state and gives the reward.
- **Cancelling rolls nothing back.** The state does not change until the animation ends, so no attempt is spent.
- **The visuals have their own chain.** `VisualPlaybackController` takes the chain of logic commands and runs the visual commands one by one. A visual command is a controller with access to DI.
- **A visual controller decides itself whether it has to run.** When it starts, it checks whether its state is still actual, and closes at once if there is nothing left to show. For this it sees four states: the initial one before the whole chain, before its own logic command, after it, and the current one.
- **The logic does not wait for the visuals.** The next chest can be opened while the previous one is still playing. The reward goes to the wallet at once, before the flight animation.
- **Views are just objects with serialized references.** They have no logic, all of it is in the controllers.
- **A round can be repeated.** Its random is made from a seed, and the seed is logged. The same level, seed and order of chests give the same round.

### The rest

- **DI on VContainer.** In my view DI is the most convenient way to manage dependencies, and VContainer is fast enough.
- **Every scene has its own container.** It is built with the scene and released with it.
- **A currency is an id**, so more currencies can be added.
- **MessagePipe for global events**: a changed balance, a changed setting, the start and the end of a visual command.

## Extension points and moving to a server

The requirements have no server, so there is no server implementation either, but the extension points for it are in place. The data sources are behind interfaces and the implementation comes through DI: you write a new class and change its registration in the installer. Levels are in essence configs too, so they are replaced the same way.

| What | Interface | Now | With a server |
| --- | --- | --- | --- |
| Configs | `IConfigProvider` | ScriptableObjects through Addressables | Remote config |
| Levels | `ILevelSource` | `levels.json` in the build | The same JSON from the server |
| Wallet save | `IWalletStorage` | `PlayerPrefs` | The balance on the server |
| Progress and settings save | `ILevelProgressStorage`, `ISettingsStorage` | `PlayerPrefs` | The player's profile on the server |
| Assets | `IResourceService` | Addressables in the build | A remote Addressables catalog or a loading system of your own |

Now `IResourceService` loads what is in the build. All the code takes assets only through it, so another implementation that loads them from a server can be plugged in at any moment.

### Configs from a remote config

Another provider is plugged in through DI, for example a `RemoteConfigProvider` that implements `IConfigProvider`:

1. At the start `BootstrapController` calls `PreloadAsync`. The provider gets the JSON of all configs from the server in one request.
2. For each type it takes the local ScriptableObject as the default values, makes a copy of it and puts the values from the server on top with `JsonUtility.FromJsonOverwrite`.
3. If there is no network or the server does not have the config, the local one stays. This gives a hybrid: some configs from the server, some from the build.

For example, the chest opening time comes like this:

```json
{ "ChestOpeningConfig": { "_openingSeconds": 1.5 } }
```

The rest of the code stays the same: it gets the same `ChestOpeningConfig` and does not know where it came from. The configs are loaded before the game starts, so a round never waits for the network.

### A round on the server

Now the client calculates the round. This is how I would move it to a server.

In a game like this the player should not notice the server. If every chest sends a request and waits for the answer, the game feels bad on a poor connection. So the client and the server calculate the round in parallel and compare the results:

1. The server gives the seed of the round. The winning chest and the reward come from it, so the decision is made by the server. Now `AppFlowController` creates the seed.
2. The player opens a chest, and the client applies the commands and shows the result at once, without waiting.
3. The number of the chest goes to the server in the background. The server applies the same commands to its own state and grants the reward on its side.
4. The states are compared. If they differ, the server is right and the client takes its state.

The price is that the client knows the seed in advance, and so the winning chest too. In a game with valuable rewards the result would have to be hidden, and the client would have to wait for the server.

The base for this is already here: only commands change the state, the commands do not depend on `UnityEngine`, and the same seed and order of chests give the same round.

## Trade-offs

- **Rounds are not endless.** The assignment asks for unlimited rounds. Here a round is a level, there are ten of them, and after the last one Home shows Coming soon. A lost level can be retried any number of times, and new levels are added in `levels.json` without changes in the code.
- **Saves are minimal.** I made simple models: the wallet, the progress and the settings each have a storage behind an interface, with `PlayerPrefs` inside. A proper solution is a separate save system that sets what is saved, when and where. An unfinished round is not saved now, and there are no save versions, protection or cloud.
- **The state is not a separate module.** It already does not depend on Unity and is covered by EditMode tests. The next step is to move it to a separate CLI module: the commands and how they work together could be tested without Unity, and a server could use the same code. Here I left it as a folder inside `Level`, so that the project is easier to read, to review and to understand.
- **The round is calculated on the client.** The architecture here is not client-server, so the client decides both the winning chest and the result of a move. How to move this to a server is described [above](#a-round-on-the-server).
- **Global messages.** They are convenient but need care: the code does not show at once who listens to a message, and with frequent use the connections are easy to lose. I chose them because in this architecture they read better than global models or events passed through several layers. In return they need a careful review and a common understanding in the team of when to use them. That is why there are only four, they only tell what has already happened, and the logic of the round does not depend on them.
- **The focus was on the code.** The time was limited, and I spent it on showing how I design code. So graphics and sounds are drafts, the asset setup is basic, and the build settings are standard and checked only on Android. I took the Unity that was already installed with the Built-in Render Pipeline, and I did not cover the store requirements.
- **There are no fallbacks for assets that fail to load.** I did not plan for loading assets from a server: everything ships with the client, so there is no retry and no error screen. Little in the game could change much from a server, the popups are standard ones and would most likely stay on the client. The most to expect is their customization, and what to do when it fails to load is better designed for that specific request.
- **No pull requests.** Tasks were merged straight into `main`. Normally every change goes through a pull request with a review, but the project is small and the time is limited.
- **Simplified modules.** Services live in `Assets`, but they should be moved to packages. `Common` is convenient for a project of this size; in a large one I would make separate modules for large features.
- **Sample content.** The levels are AI-generated to show how the game works, and I did not tune the balance. All rewards have equal chances; weights can be added to `LevelRewardConfig`.
- **The animation decides when a chest is open.** What the player sees and what the game counts never differ. In return, the round depends on the view finishing the animation.

## Diagrams

The class diagrams of the round, the visual commands, the view, the settings and the configs, and the screen mockups, are in [docs/design/design.md](docs/design/design.md).

### Modules

`Level` and `Meta` never reference each other, `Services` do not see the game.

```mermaid
flowchart TD
  App["App (no asmdef): bootstrap, app flow, connector"] --> Level
  App --> Meta
  App --> Common
  App --> Services
  Level["Level: state, controllers, view"] --> Common
  Meta["Meta: Home"] --> Common
  Common["Common: currencies, counters, settings"] --> Services
  Level --> Services
  Meta --> Services
  Services["Services: ResourceLoading, Config, Wallet"]
```

### Application flow

From the entry point to the scene controllers.

```mermaid
classDiagram
  direction TB
  class AppFlowController {
    takes a module result, picks the next module
  }
  class LevelSceneController {
    result LevelResult
  }
  class LevelResult {
    <<enumeration>>
    Won
    Lost
    Left
  }
  class SettingsPopupController {
    args bool CanLeave
    result Closed or LeaveToHome
  }
  class LevelDatabase {
    +int Count
    +LoadAsync(CancellationToken) UniTask
    +Get(int index) LevelData
  }
  class ILevelSource {
    <<interface>>
    +LoadAsync(CancellationToken) UniTask~IReadOnlyList~LevelData~~
  }
  class LevelData {
    +int Chests
    +int Attempts
  }
  class InstallerSets {
    +Global
    +App
    +Meta
    +Level
  }
  class ModuleScope {
    +LoadAsync(scene, installers) UniTask~ModuleScope~
    +Dispose()
  }
  EntryPoint --> RootController : launches
  RootController --> InstallerSets : builds the global scope
  RootController --> BootstrapController
  BootstrapController --> InstallerSets : builds the app scope
  BootstrapController --> AppSetupController : first
  BootstrapController --> AppFlowController : then
  AppFlowController --> ModuleScope : one at a time
  AppSetupController --> LevelDatabase : fills
  AppFlowController --> LevelDatabase : takes a level
  AppFlowController --> LevelData : passes one with a seed
  LevelDatabase --> ILevelSource : loads once
  AppFlowController --> MetaSceneController
  AppFlowController --> LevelSceneController
  LevelSceneController --> LevelResult
  MetaSceneController --> SettingsPopupController
  LevelSceneController --> SettingsPopupController
  ILevelSource ..> LevelData
```

### Level: opening and cancelling a chest

A tap on a second chest while the first one is opening.

```mermaid
sequenceDiagram
  actor Player
  participant Input as LevelInputController
  participant Opening as ChestOpeningController
  participant Wallet as IWallet
  participant Model as RoundModel
  participant Playback as VisualPlaybackController
  Player->>Input: taps chest 1
  Input->>Opening: run for chest 1, wait
  Player->>Input: taps chest 2
  Input-xOpening: cancel, chest 1 closes
  Input->>Opening: run for chest 2, wait
  Opening-->>Input: the animation has finished
  opt chest 2 is the winning one
    Input->>Wallet: Add(reward)
  end
  Input->>Model: Apply(commands)
  Model-->>Input: CommandChain
  Input->>Playback: CommandChain, through the channel of RoundScreen
```

## Stack

| What | Version | Why |
| --- | --- | --- |
| Unity | 6000.3.24f1 | Engine, C# |
| [Controllers Tree](https://github.com/PlaytikaOSS/controllers-tree) (Playtika) | 1.4.0 | HMVC: application flow as a tree of controllers with explicit lifetime and cancellation |
| [VContainer](https://github.com/hadashiA/VContainer) | 1.20.0 | DI: in my view the most convenient way to manage dependencies, and VContainer is fast enough |
| [UniTask](https://github.com/Cysharp/UniTask) | 2.5.12 | Async and cancellation; required by Controllers Tree |
| Addressables | 2.9.1 | Scene and asset loading behind the resource service |
| [MessagePipe](https://github.com/Cysharp/MessagePipe) | 2.1.0 | Global messages, with VContainer integration |
| [ZLinq](https://github.com/Cysharp/ZLinq) | 1.5.6 | LINQ without enumerator allocations |

Controllers Tree has no VContainer integration, so the project uses its own `IControllerFactory` on top of `IObjectResolver`. A different factory can be passed to individual `Execute` / `ExecuteAndWaitResultAsync` calls, which is how a child scope is given to a scene.

## Future work

- **Commands that share resources.** A command may hold a resource while it runs, which blocks the other commands that need it. A command may also depend on other commands; the list of dependencies is passed with the request to run it. Today the visual commands run one by one.

## AI usage

The project is made in Claude Code. I set the architecture and the key decisions, AI wrote the code from them, and I reviewed the main modules myself.

### Why this approach

I took [Matt Pocock's skills](https://github.com/mattpocock/skills): ready instructions that lead AI through a certain kind of work. The idea is to agree on all decisions first and write them down as GitHub issues, and to write the code after that.

What matters most to me is what comes later. If a new feature is needed, all the decisions are already in the issues, the glossary and the design document, so it is much faster to fit it into the structure. It also saves a lot of tokens: the sessions are small, and a cheaper model can do the implementation, because everything has already been discussed and decided.

### How the work went

1. **A map of issues.** I described the architecture: HMVC on Playtika's controllers, VContainer, a command model for the level, services behind interfaces. Then `wayfinder` turned it into a map: one main GitHub issue and child issues with dependencies between them. I started every next issue in a new session just by its number.
2. **Grilling.** Issues that need a decision use `grilling`: AI questions me about the design, offers options and does not go on until I answer. This covered the folder layout, the application flow, scene loading, configs and the wallet, the round state and cancellation, the views, the level format and the settings. The first four ran in parallel in different sessions. `domain-modeling` worked next to it: it watches the terms and collects them in `GLOSSARY.md`.
3. **Design document.** All the answers are in `docs/design/design.md` with class diagrams and mockups. No code was written before I approved it.
4. **A foundation on mocks.** One session made the interfaces, the folders and the stubs, so that the modules did not wait for each other.
5. **Parallel implementation.** Eight issues ran in separate sessions, each in its own git worktree and with its own files: resource loading, configs and the wallet, levels, the round state, graphics, shared UI, Home and the round screen. All of them were merged into `main` in about 25 minutes.
6. **Integration and review.** A separate session joined the modules and removed the mocks. I read the code and wrote comments right in it, about 50 of them, and each one was applied to the whole project.

I almost did not use subagents, there was one to check the package versions. A separate session is more convenient: I can open it, answer a question and correct it on the way, and its result stays in the issue.

### Models and tokens

An expensive model makes the decisions, a cheap one carries out what is already decided. The design document, the issues and the coordination ran on Opus medium, the design questions on Sonnet medium and partly on Opus, and all the code, tests and review fixes on Sonnet low. As a result, three quarters of the generated tokens are from Sonnet.

By the time of writing this README, 28 sessions used 5.4M new tokens, not counting repeated reads from the cache: 4.5M of input and 0.9M generated. Of the generated ones about 0.25M are planning and issues, 0.3M the foundation and the modules, and 0.3M the integration and the review fixes.

### What could be better

- **Review apart from the integration.** The time was limited and I wanted to finish sooner, so I did the review at the same time as the integration. Because of that, one session became very long. The right way is to go through the review once, turn the comments into a list of issues and give them to short parallel sessions.
- **Examples from a finished project.** To show the process itself, I gave AI almost no code examples and only pointed to another project of mine in a couple of places. With examples it would take far fewer tokens: many things would not need a description and a review, and there would be fewer iterations.
- **Ready code rules.** Many of my review comments were about style: naming, braces, where classes live. I have ready rules for AI from other projects, but they are written for specific tasks and a heavier architecture. I did not use them here, because I wanted to keep the project simpler.

### What AI got wrong and how I fixed it

Mostly AI made things more complex: it added layers and entities that did nothing. These are the most important things I changed.

- **Opening a chest was part of the state.** AI designed separate commands to start and cancel the opening, and a separate state of the chest. I proposed a simpler way: a separate controller plays the animation, the input waits for it and only then changes the state. A tap on another chest just cancels the controller. The extra commands went away, and there was nothing left to roll back on a cancel.
- **An extra layer between the input and the state.** After that the code still had a request and its handler, although only the input called them. I removed them in the review: the input builds the commands and applies them itself.
- **Separate controllers only for the containers.** Home and the level had controllers that only built a scope. I replaced them with installers: their list is in one place, and the parent controller builds the scope.
- **Views knew too much.** They had events, and AI put a delegate into the shared object of the screen. For me this is a strict rule: a view holds only references, and a controller subscribes to them.
