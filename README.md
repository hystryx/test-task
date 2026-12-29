# Treasure Hunt Mini-Game

A mobile mini-game on Unity: open the chests and find the winning one before the attempts run out.

- [Build and run](#build-and-run)
- [Architecture overview](#architecture-overview)
- [Key design decisions](#key-design-decisions)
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
- **The config source is behind an interface.** Configs are ScriptableObjects now. To load them from a server, another implementation of `IConfigProvider` is registered and the rest of the code stays the same.
- **Levels are in essence configs too.** Now they are in JSON and are read through `ILevelSource`. Another level source can easily be plugged in to load them, for example, from a remote server, and the rest of the code stays the same.
- **A currency is an id**, so more currencies can be added. The wallet storage is behind an interface and asynchronous, with a server in mind.
- **MessagePipe for global events**: a changed balance, a changed setting, the start and the end of a visual command.

## Trade-offs

- **No real save system.** The balances, the level number and the settings simply lie in `PlayerPrefs` behind interfaces. An unfinished round is not saved, and there are no save versions, protection or cloud.
- **Store limitations are not covered.** I did not work through the standard App Store and Google Play requirements for applications.
- **Graphics and sounds are drafts.** I did not spend much effort on them. The sounds are in the project but do not play yet: the sound, music and haptics toggles only save their value.
- **There are no fallbacks for assets that fail to load.** I did not plan for loading assets from a server: everything ships with the client, so there is no retry and no error screen. Little in the game could change much from a server, the popups are standard ones and would most likely stay on the client. The most to expect is their customization, and what to do when it fails to load is better designed for that specific request.
- **Asset setup got little attention.** I did not work through the structure of the assets, their settings and how the references are wired. My focus was mainly on the code and its architecture.
- **The Unity version and the render pipeline were not specially chosen.** I took the Unity that was already installed and kept the Built-in Render Pipeline without comparing it with URP. The time was limited, and I spent it on the main part: showing how I design code.
- **The build is checked only on Android.** I did not make any specific build settings and worked mainly on the application itself.
- **Only the main modules were reviewed.** I did not have time to review every algorithm separately.
- **No pull requests.** Tasks were merged straight into `main`. Normally every change goes through a pull request with a review, but the project is small and the time is limited.
- **Services live in `Assets`.** It is simpler, but they should be moved to packages.
- **There is a `Common` module.** Separate modules for large features are better, and then no shared module is needed.
- **All rewards have equal chances.** Weights can be added to `LevelRewardConfig`.
- **The levels are AI-generated.** I did not take part in making them, they are there just to show how it will look. There are ten, and after the last one Home shows Coming soon instead of endless rounds.
- **The animation decides when a chest is open.** What the player sees and what the game counts never differ. In return, the round depends on the view finishing the animation.

## Diagrams

The same diagrams with more details and the screen mockups are in [docs/design/design.md](docs/design/design.md).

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

### Level: state and commands

The input controller waits for the opening, applies the commands and passes the chain to the visuals.

```mermaid
classDiagram
  direction TB
  class LevelInputController {
    ~OpenChestAsync(int chest) UniTask
  }
  class ChestOpeningController {
    args int ChestIndex
    #OnFlowAsync(CancellationToken) UniTask
  }
  class ChestOpeningConfig {
    +float OpeningSeconds
  }
  class LevelRewardConfig {
    +IReadOnlyList~RewardDefinition~ Rewards
  }
  class IWallet {
    <<interface>>
    +Add(Currency, long amount)
  }
  class Currency {
    <<struct>>
    +string Id
    +string NameKey
    +string Name
  }
  class RoundModel {
    +RoundState Current
    +Random Random
    ~Start(RoundState, Random)
    +Apply(commands) CommandChain
  }
  class RoundState {
    +IReadOnlyList~ChestState~ Chests
    +int AttemptsLeft
    +int WinningChest
    +RoundPhase Phase
  }
  class ChestState {
    <<enumeration>>
    Closed
    Opened
    Winning
  }
  class RoundPhase {
    <<enumeration>>
    Playing
    Won
    Lost
  }
  class CommandChain {
    +RoundState Initial
    +IReadOnlyList~AppliedCommand~ Commands
  }
  class AppliedCommand {
    +ICommand Command
    +RoundState Before
    +RoundState After
  }
  class ICommand {
    <<interface>>
    +Apply(RoundState) RoundState
  }
  class OpenChestCommand {
    +int ChestIndex
    +Reward? Content
  }
  class GrantRewardCommand {
    +Reward Reward
  }
  class RoundScreen {
    +Channel~CommandChain~ Chains
  }
  LevelSceneController --> RoundModel : creates the state from LevelData and the seed, starts it
  LevelInputController --> ChestOpeningController : 1 awaits
  LevelInputController --> RoundModel : 2 applies the commands
  LevelInputController --> IWallet : adds the rewards
  IWallet ..> Currency
  LevelInputController --> LevelRewardConfig
  LevelInputController --> RoundScreen : 3 writes the chain
  VisualPlaybackController --> RoundScreen : reads the chains
  ChestOpeningController --> ChestOpeningConfig
  RoundModel --> RoundState
  RoundState --> ChestState
  RoundState --> RoundPhase
  RoundModel ..> CommandChain
  CommandChain --> AppliedCommand
  AppliedCommand --> ICommand
  ICommand <|.. OpenChestCommand
  ICommand <|.. SpendAttemptCommand
  ICommand <|.. GrantRewardCommand
  ICommand <|.. FinishRoundCommand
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

### Level: visual commands

Every logic command has its own visual controller.

```mermaid
classDiagram
  direction TB
  class VisualCommandMap {
    +Bind~TCommand, TController~()
  }
  class VisualPlaybackController {
    plays the chains one by one
  }
  class RoundScreen {
    +Channel~CommandChain~ Chains
  }
  class VisualCommandStartedMessage {
    <<message>>
    +ICommand Command
    +VisualStates States
  }
  class VisualCommandFinishedMessage {
    <<message>>
    +ICommand Command
    +VisualStates States
    +VisualOutcome Outcome
  }
  class VisualOutcome {
    <<enumeration>>
    Completed
    Skipped
    Cancelled
  }
  class VisualCommandController~TCommand~ {
    <<abstract>>
    #TCommand Command
    #VisualStates States
    #IsActual() bool
    #PlayAsync(CancellationToken) UniTask
  }
  class VisualStates {
    +RoundState Initial
    +RoundState Before
    +RoundState After
    +RoundState Current
  }
  LevelSceneController --> VisualPlaybackController : runs
  VisualPlaybackController --> RoundScreen : reads the chains
  VisualPlaybackController --> VisualCommandMap : how to launch a command
  VisualCommandMap ..> VisualPlaybackController : launches through
  VisualPlaybackController --> VisualCommandController : runs one by one
  VisualPlaybackController ..> VisualCommandStartedMessage : publishes
  VisualPlaybackController ..> VisualCommandFinishedMessage : publishes
  VisualCommandFinishedMessage --> VisualOutcome
  VisualCommandController --> VisualStates
  VisualCommandController <|-- OpenChestVisualController
  VisualCommandController <|-- SpendAttemptVisualController
  VisualCommandController <|-- GrantRewardVisualController
  VisualCommandController <|-- FinishRoundVisualController
```

### Level: view

Which controller works with which view.

```mermaid
classDiagram
  direction TB
  class LevelView {
    +IReadOnlyList~ChestView~ Chests
    +LevelHudView Hud
    +RectTransform ChestArea
  }
  class ChestView {
    +Button Button
    +Animator Animator
    +Transform RewardOrigin
    +SpriteRenderer[] Contents
  }
  class SafeAreaRoot {
    keeps its rect inside Screen.safeArea
  }
  class ChestLayoutController {
    fits the chest grid into ChestArea once
  }
  class FlyingRewardView {
    +Image Icon
    +RectTransform Root
  }
  LevelSceneController --> LevelInputController
  LevelSceneController --> VisualPlaybackController
  LevelSceneController --> ChestLayoutController
  LevelInputController --> LevelView
  ChestLayoutController --> LevelView
  LevelView --> SafeAreaRoot : on its SafeArea object
  LevelView --> ChestView
  LevelSceneController --> RoundResultPopupController : when the round is over
  class EffectService {
    +PlayAsync(key, parent, target) Effect
  }
  ChestOpeningController --> EffectService
  OpenChestVisualController --> EffectService
  GrantRewardVisualController --> EffectService
  GrantRewardVisualController --> FlyingRewardView : one per flight
```

### Settings

```mermaid
classDiagram
  direction TB
  class SettingsPopupController {
    args bool CanLeave
    result Closed or LeaveToHome
  }
  class SettingsPopupView {
    +Button CloseButton
    +Button HomeButton
    +ToggleOf(SettingId) Toggle
  }
  class ISettings {
    <<interface>>
    +IsEnabled(SettingId) bool
    +SetEnabled(SettingId, bool)
  }
  class ISettingsStorage {
    <<interface>>
    +Load() IReadOnlyDictionary~SettingId, bool~
    +Save(IReadOnlyDictionary~SettingId, bool~)
  }
  class SettingId {
    <<enumeration>>
    Sound
    Music
    Haptics
  }
  class SettingChangedMessage {
    <<message>>
    +SettingId Id
    +bool Enabled
  }
  SettingsPopupController --> SettingsPopupView
  SettingsPopupController --> ISettings
  ISettings ..> SettingId
  ISettings <|.. Settings
  Settings --> ISettingsStorage
  Settings ..> SettingChangedMessage : publishes
  Settings --> DefaultSettingsConfig
  ISettingsStorage <|.. PlayerPrefsSettingsStorage
```

### Configs

```mermaid
classDiagram
  direction TB
  class IConfigService {
    <<interface>>
    +LoadAsync~TConfig~(CancellationToken) UniTask~TConfig~
    +PreloadAsync(CancellationToken) UniTask
  }
  class IConfigProvider {
    <<interface>>
    +LoadAsync~TConfig~(CancellationToken) UniTask~TConfig~
    +PreloadAsync(CancellationToken) UniTask
  }
  class ConfigPaths {
    +Bind(type, path)
  }
  IConfigService <|.. ConfigService
  ConfigService --> IConfigProvider
  IConfigProvider <|.. ScriptableConfigProvider
  ScriptableConfigProvider --> ConfigPaths
  ScriptableConfigProvider --> IResourceService
```

## Stack

| What | Version | Why |
| --- | --- | --- |
| Unity | 6000.3.24f1 | Engine, C# |
| [Controllers Tree](https://github.com/PlaytikaOSS/controllers-tree) (Playtika) | 1.4.0 | HMVC: application flow as a tree of controllers with explicit lifetime and cancellation |
| [VContainer](https://github.com/hadashiA/VContainer) | 1.20.0 | DI: in my view the most convenient way to manage dependencies, and VContainer is fast enough |
| [UniTask](https://github.com/Cysharp/UniTask) | 2.5.12 | Async and cancellation; required by Controllers Tree |
| Addressables | 2.9.1 | Scene and asset loading behind the resource service |
| [ZLinq](https://github.com/Cysharp/ZLinq) | 1.5.6 | LINQ without enumerator allocations |

Controllers Tree has no VContainer integration, so the project uses its own `IControllerFactory` on top of `IObjectResolver`. A different factory can be passed to individual `Execute` / `ExecuteAndWaitResultAsync` calls, which is how a child scope is given to a scene.

## Future work

- **Commands that share resources.** A command may hold a resource while it runs, which blocks the other commands that need it. A command may also depend on other commands; the list of dependencies is passed with the request to run it. Today the visual commands run one by one.

## AI usage

### What AI got wrong

- **A layer that had nothing to do.** The AI design put a request message and a handler between the input and the round state. Once the opening became a controller awaited by the input, the request had one sender and one receiver in the same place. The dev found it in the review and had the layer removed.
