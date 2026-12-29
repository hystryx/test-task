# Treasure Hunt: application design

The approved design that the implementation tickets are cut from. Terms are in [GLOSSARY.md](../../GLOSSARY.md).

## 1. Round in short

1. The player taps a closed chest. Its opening animation plays for T seconds.
2. A tap on another chest cancels the opening: the first chest closes, no attempt is spent.
3. When the animation ends, the chest counts as open and the state changes.
4. Only the winning chest holds a reward: the pile in it, and on the win popup, shows the rewarded currency, and the reward flies to the counters. An empty chest lets out spiders or a puff of dust.
5. The round ends as won on the winning chest, or as lost when the attempts run out.

## 2. Modules

```mermaid
flowchart TD
  App["App (no asmdef): bootstrap, app flow, connector"] --> Level
  App --> Meta
  App --> Feedback
  Feedback["Feedback: sound, music, haptics"] --> Level
  Feedback --> Common
  Feedback --> Services
  App --> Common
  App --> Services
  Level["Level: state, controllers, view"] --> Common
  Meta["Meta: Home"] --> Common
  Common["Common: currencies, counters, settings"] --> Services
  Level --> Services
  Meta --> Services
  Services["Services: ResourceLoading, Config, Wallet"]
```

`Level` and `Meta` never reference each other. Nothing but `App` references `Feedback`. `Services` do not see the game.

Each module in `Assets/_Project` has `Scripts` (the asmdef and all code) and `Content` (scenes, prefabs, sprites, animations, configs, fonts, audio). `Assets/Services` holds only code.

## 3. Application flow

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
  BootstrapController --> FeedbackController : runs beside the flow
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

| Result | Next |
| --- | --- |
| `Won`, the level is below `HomeFromLevel` | next level |
| `Won`, the level is `HomeFromLevel` or above | Home |
| `Lost`, then Retry | the same level |
| `Left` | Home, the level does not advance |

After the last level Home shows a non-clickable Coming soon instead of the start button.

**Scopes.** Registrations are VContainer `IInstaller` classes in the module that owns the part. `InstallerSets` holds them in order. The parent controller builds the scope of its child, and runs the child with the factory of that scope.

| Scope | Built by | Holds |
| --- | --- | --- |
| global | `RootController` | resources, configs, audio and haptics outputs |
| app | `BootstrapController` | MessagePipe, wallet, settings, level progress, level source and database, loaded configs |
| meta, level | `AppFlowController` through `ModuleScope` | the scene root; in a round also the logic and the visuals |

The scene and the scope of a module are released before the next module starts, also on failure and cancellation. `AppSetupController` prepares the data parts (the wallet, the level database) before the flow starts.

**Messages.** `RegisterMessagePipe()` is called once, in the app scope. Brokers are open generics, so `IPublisher<T>` and `ISubscriber<T>` are injected without registration. A message is a struct with public fields, has the suffix `Message` and lies in the `Messages` folder of its module.

The level index is saved through `ILevelProgressStorage` on every change.

`AppFlowController` picks a new seed for every round, Retry included, and logs it with the level number.

## 4. Gameplay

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

### Opening a chest

```mermaid
sequenceDiagram
  actor Player
  participant Input as LevelInputController
  participant Opening as ChestOpeningController
  participant Wallet as IWallet
  participant Model as RoundModel
  participant Playback as VisualPlaybackController
  participant Sound as SoundController
  Player->>Input: taps chest 1
  Input->>Opening: run for chest 1, wait
  Player->>Input: taps chest 2
  Input-xOpening: cancel, chest 1 closes
  Input--)Sound: ChestOpeningCancelledMessage
  Input->>Opening: run for chest 2, wait
  Opening-->>Input: the animation has finished
  opt chest 2 is the winning one
    Input->>Wallet: Add(reward)
  end
  Input->>Model: Apply(commands)
  Model-->>Input: CommandChain
  Input->>Playback: CommandChain, through the channel of RoundScreen
```

- `OpenChestAsync` cancels, waits, then builds the commands and applies them. `ChestOpeningController` only animates.
- The opening is not in `RoundState`. A cancelled opening leaves nothing to undo.
- A cancelled opening publishes `ChestOpeningCancelledMessage`; leaving the round does not.
- A tap on the chest that is already opening, on an open chest or after the round has ended does nothing.
- The next chest can start opening while the visuals of the previous one are still playing.
- `OpeningSeconds` of 0 or less opens the chest at once.
- `LevelSceneController` makes one `Random` from the seed, creates the initial `RoundState` and puts both into `RoundModel`. The `Random` picks the winning chest and rolls the reward, so the same level, seed and order of chests give the same round.

### Chains

| Outcome | Commands |
| --- | --- |
| Miss | `OpenChest`, `SpendAttempt` |
| Miss on the last attempt | the same, then `FinishRound(Lost)` |
| Win | `OpenChest` (with the reward), `SpendAttempt`, `GrantReward`, `FinishRound(Won)` |
| The tap does not fit the state | none |

- `RoundState` is immutable. A command takes one state and returns the next, so every snapshot stays valid.
- `GrantRewardCommand` does not change the state. The input controller rolls the reward when the winning chest opens, adds it to the wallet and puts it into `OpenChest` and `GrantReward`, so the visuals know what the chest holds.
- The wallet gets the reward before the animation. Closing the app during the flight does not lose it.

## 5. Visual commands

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
    #NotifyStarted()
    #OnFlowAsync(CancellationToken) UniTask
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

| State | Meaning |
| --- | --- |
| `Initial` | before the whole chain was applied |
| `Before` | when its own logic command was applied |
| `After` | right after its own logic command |
| `Current` | now, read from `RoundModel` on every access |

Each visual command checks the state itself when it starts, not when it is queued, and completes as `Skipped` if there is nothing left to show:

| Controller | Logic command | Plays when |
| --- | --- | --- |
| `OpenChestVisualController` | `OpenChest` | the chest is the same in `Current` and `After` |
| `SpendAttemptVisualController` | `SpendAttempt` | `Current.AttemptsLeft` equals `After.AttemptsLeft`, otherwise a newer command shows it |
| `GrantRewardVisualController` | `GrantReward` | always, the reward is already in the wallet |
| `FinishRoundVisualController` | `FinishRound` | `Current.Phase` equals `After.Phase` |

Each controller has the name of its command. When the end of the round has been shown, `LevelSceneController` runs `RoundResultPopupController` and completes with its result.

- The engine is in `Level/Scripts/Visuals`, the controllers of the single commands in `Level/Scripts/Controllers`.
- `LevelInputController` writes each applied chain to the channel of the round screen. `VisualPlaybackController` reads it, runs the visual controllers and publishes the messages. The commands know nothing about MessagePipe.
- A skipped command publishes only `VisualCommandFinishedMessage`.
- Gameplay does not depend on the messages. Sound and haptics subscribe to them, see section 9.
- The counters in the round change when the reward reaches them, on Home at once with `BalanceChangedMessage`.

## 6. View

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

Views hold serialized references and nothing else: no logic, no events, no delegates. They expose `Button` and `Toggle`; a controller calls `Subscribe` and hands the subscription to `AddDisposables`. A chest is a world object with a `Button` too.

A particle effect is played by `EffectService`. Its handle goes to the controller disposables; disposing does not cut the effect and does not wait: a looping one stops emitting, and the object is released when its last particle dies.

**Technology**
- UI is uGUI with TextMeshPro. Chests are `SpriteRenderer` objects in the world.
- Chests take taps through `Collider2D` and `Physics2DRaycaster` on the camera, in the same `EventSystem` as the UI. A popup has a full-screen raycast target, so taps do not pass through it.
- Draw order: background, chests, effects, top bar, flying rewards, popups. The canvases use Screen Space - Camera, so particles can be sorted between them.

**Chest prefab**
- Layers: shadow, body, inside, lid, lock, glow.
- One `Animator` with the states `Closed`, `Opening`, `Closing`, `Opened`, `Winning`.
- `Opening`: the chest shakes, the lid lifts, light comes out. The playback speed is clip length divided by `OpeningSeconds`.
- `Closing` always takes 0.15 s. A tap during it starts the opening from the beginning.
- Effects are Particle System prefabs in pink, green and blue.

![Chest states](mockups/chest-states.svg)

## 7. Screens

| Home | Round | Reward |
| --- | --- | --- |
| ![Home](mockups/home.svg) | ![Round](mockups/round.svg) | ![Reward](mockups/reward.svg) |

| Win | Loss | Settings |
| --- | --- | --- |
| ![Win](mockups/win.svg) | ![Loss](mockups/loss.svg) | ![Settings](mockups/settings.svg) |

- **Home**: counters, settings, the current level, Start game.
- **Round**: counters, settings, the level number, remaining attempts, chests.
- **Win**: what the winning chest held, drawn in the chest art, then Continue or Home, depending on the level.
- **Loss**: Retry.
- **Settings**: three toggles and Leave to Home. On Home the leave button is hidden.

### Style

![Palette](mockups/palette.svg)

- Milky white background, white rounded panels with a soft lower edge, large rounded buttons.
- Brown and gold belong to the chests and coins, so they stand out on the light UI.
- Pink, green and blue are for effects and buttons.
- Font: Nunito ExtraBold (SIL Open Font License).

### Screen sizes

- iOS and Android, portrait only.
- `CanvasScaler`: Scale With Screen Size, reference 1080×1920. It matches width on screens narrower than 9:16 and height on wider ones, such as tablets.
- Background and dimming fill the whole screen. Everything else sits inside `Screen.safeArea`. `SafeAreaRoot` (package `com.superb.safearea`, on the `SafeArea` object of every screen and popup) keeps it so every frame. Outside iOS it leaves at least 34 dp at the top and bottom.
- `ChestArea` is the free space between the top panel and the bottom edge of the safe area. The chest grid is fitted into it once, when the round starts: of all column counts the one with the largest chests wins, and chest size has an upper limit so that tablets do not get giant chests.
- Buttons are at least 48 dp (Android) or 44 pt (iOS).
- Check on: 9:16, 9:19.5 with a notch, 9:21, 3:4 tablet; with 3 and with 12 chests.

## 8. Settings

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

- While the popup is open over a round, `LevelSceneController` sets `Time.timeScale` to 0. The opening chest freezes and then continues from the same point. The popup animates on unscaled time.
- The time scale is restored when the popup closes and when the controller stops.
- Leaving completes the round with `Left`. The opening is cancelled, the attempt is not spent. A round that has ended cannot be left: the popup has no leave button.
- A change is saved at once. The save holds only what the player has changed; the rest comes from `DefaultSettingsConfig`, where all toggles are on.

## 9. Sound, music and haptics

```mermaid
classDiagram
  direction TB
  class FeedbackController {
    lives as long as the app
  }
  class FeedbackView {
    +AudioSource Music
    one AudioSource per sound
  }
  class IAudioOutput {
    <<interface>>
    +Play(AudioSource)
  }
  class IHaptics {
    <<interface>>
    +Vibrate(int milliseconds)
  }
  class FeedbackConfig {
    +float MusicVolume
    +float SoundVolume
    +int OpenMilliseconds
    +int ResultMilliseconds
  }
  FeedbackController --> FeedbackView : loads
  FeedbackController --> FeedbackConfig
  FeedbackController --> MusicController : runs
  FeedbackController --> SoundController : runs
  FeedbackController --> HapticsController : runs
  MusicController --> IAudioOutput
  SoundController --> IAudioOutput
  HapticsController --> IHaptics
  IAudioOutput <|.. AudioSourceOutput
  IHaptics <|.. DeviceHaptics
```

| Event | Message | Sound | Vibration |
| --- | --- | --- | --- |
| Button or toggle of the UI | `ButtonClickedMessage` | `ButtonClick` | |
| A chest has opened | `VisualCommandStarted(OpenChest)` | `ChestOpen` | short |
| Opening cancelled | `ChestOpeningCancelledMessage` | `ChestOpenCancel` | |
| The reward reached its counter | `VisualCommandFinished(GrantReward)`, `Completed` | `CoinReward` | |
| Round won or lost | `VisualCommandStarted(FinishRound)` | `Win` or `Loss` | long |
| The whole run | | `MusicLoop` | |

- A controller that handles a button publishes the click through `button.Subscribe(clicked, clicks)`. A tap on a chest is not a button click.
- `Sound` mutes the sources of the sounds, `Music` mutes the music source, `Haptics` stops vibration. Each acts at once through `SettingChangedMessage` and is read from `ISettings` at start.
- The clips and the prefab are loaded through `IResourceService` and released when `FeedbackController` stops.
- Android vibrates for the configured time; below API 26 and on iOS the vibration is the fixed one of `Handheld.Vibrate`. In the editor and on desktop nothing happens.

## 10. Configs

Addressable content is loaded by a resource id of the project, such as `Level/Chest`. The class that loads it declares the id; the installer of its module binds the id to the address with `builder.BindResource(id, address)`, the same way `BindConfig<TConfig>(path)` binds a config. The visual command controllers are bound to their commands in the same style, with `builder.BindVisual<TCommand, TController>()`.


| Config | Content | Source |
| --- | --- | --- |
| Levels | `LevelData`: chests, attempts | `levels.json`, read by `ILevelSource` into `LevelDatabase` |
| Chest opening | `OpeningSeconds` | ScriptableObject, `IConfigService` |
| Level order | `HomeFromLevel` | ScriptableObject, `IConfigService` |
| Level reward | list of reward definitions | ScriptableObject, `IConfigService` |
| Reward flight | duration, arc, icon size | ScriptableObject, `IConfigService` |
| Chest reveal | duration | ScriptableObject, `IConfigService` |
| Chest layout | cell size, maximum chest scale | ScriptableObject, `IConfigService` |
| Settings popup | animation duration, hidden scale | ScriptableObject, `IConfigService` |
| Default settings | toggle values | ScriptableObject, `IConfigService` |
| Default balances | balance per currency | ScriptableObject, `IConfigService` |
| Feedback | volumes, vibration times | ScriptableObject, `IConfigService` |

Bootstrap preloads all of them with `PreloadAsync`, so a round never waits for a config or a level.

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

- A config is one class: the ScriptableObject itself, `...Config`, with private serialized fields and getters.
- The installer of the module binds each type to its asset with `BindConfig<TConfig>(path)`.
- `IConfigProvider` is the source of all configs. Another registration replaces it.
- The config is the loaded asset, so the provider keeps it until its scope is disposed.

## 11. Trade-offs

- **The opening is a controller, not a state.** Cancelling needs no rollback and there are fewer commands. In return, T and cancellation cannot be tested in the pure logic module; they are tested on the controllers.
- **The animation decides when a chest is open.** What the player sees and what the game counts never differ. In return, the round depends on the view reporting the end of the animation.
- **Pause through `Time.timeScale`.** One line stops animations, particles and delays. In return, everything that must run during the pause has to use unscaled time.
