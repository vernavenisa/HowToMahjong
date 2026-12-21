# How To Mahjong

A Unity app that teaches people to play different styles of mahjong: play against AI at several difficulties, see live information during a game, and look up rules and explanations quickly.

## Rules for all work

- Unity version 6000.3.28f1 (3D, URP).
- Clean, concise code. Keep comments minimal.
- No magic numbers. Surface player-facing timing and tuning values as serialized fields.
- Model/View architecture for core systems. The Model is plain C# with no Unity references; the View handles rendering, input and animation and listens to Model events.
- Use the Input System package only. No deprecated APIs or plugins.

## Layout

```
Assets/_Project/
  Scripts/Model/   Mahjong.Model.asmdef   (noEngineReferences)
    Tiles/           tiles, tile sets, wall, seeded random
    Engine/          hand engine, phases, actions, events, seat views, match
    Rules/           rule interfaces and RuleSet
    Rules/HongKong/  Hong Kong options, claims, patterns, scoring
    Scoring/         score results shared by every style
  Scripts/AI/      Mahjong.AI.asmdef      (noEngineReferences, references Model)
    HongKong/        hand analysis, plans and strategy for Hong Kong
  Scripts/View/    Mahjong.View.asmdef    (references Model, AI, Unity.InputSystem)
    Table/           layout, tiles, camera, TableState (rebuilt from the player's own events)
    Play/            match flow, human player, choices, wording, pacing
    UI/              panels and buttons
    Editor/          Mahjong.View.Editor.asmdef, the Mahjong > Set Up Table menu
  Tests/EditMode/  Mahjong.Model.Tests.asmdef
  Tests/ViewEditMode/  Mahjong.View.Tests.asmdef
```

## Rule sets

- A mahjong style is a `RuleSet` built from rule modules. Keep style names and values out of `Engine/` and shared `Rules/`.
- `ProbeRuleSet` in the tests is a made-up style that fails if Hong Kong assumptions leak into the engine. Fix the engine, not the probe.
- AI, hints and UI read a `SeatView` and choose from `HandEngine.LegalActions`. They never see the full state.
- AI difficulty comes from `AiProfile` values. After changing AI weights, run the `AiStrengthTests`, which are `[Explicit]`.
- Designs and plans live in `docs/superpowers/`.

## Git

- Work on feature branches; keep `main` playable.
- Large binary assets (images, audio, models, fonts) go through Git LFS via `.gitattributes`.
- Do not commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.csproj` or `.sln` files.
- Unity cannot be run in the Claude session, so compile errors and test results come from the user.
