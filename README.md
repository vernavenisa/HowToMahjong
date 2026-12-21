# How To Mahjong

An app for learning to play different styles of mahjong, with AI opponents at several difficulties, in-game guidance and quick rule references.

## Requirements

- Unity 6000.3.28f1
- [Git](https://git-scm.com) and [Git LFS](https://git-lfs.com)

## Getting started

```bash
git lfs install
git clone https://github.com/vernavenisa/HowToMahjong.git
```

Open the folder in Unity Hub with the version above.

## Architecture

Core systems use Model/View. `Mahjong.Model` is plain C# with no engine references and is covered by edit mode tests. `Mahjong.View` handles rendering, input (Input System package) and animation.

Each mahjong style is a rule set assembled from swappable modules, starting with `HongKongRules`.

## Tests

Window > General > Test Runner > EditMode.
