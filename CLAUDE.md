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
  Scripts/View/    Mahjong.View.asmdef    (references Model, Unity.InputSystem)
  Tests/EditMode/  Mahjong.Model.Tests.asmdef
```

## Git

- Work on feature branches; keep `main` playable.
- Large binary assets (images, audio, models, fonts) go through Git LFS via `.gitattributes`.
- Do not commit `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `.csproj` or `.sln` files.
- Unity cannot be run in the Claude session, so compile errors and test results come from the user.
