# Guided lessons design

Status: outline, phases, and the wording and screens for phase 1 approved by the user on 2027-01-01
Builds on: `2026-12-22-learning-tools-design.md`

## Intent

Someone who has never seen a mahjong tile should be able to learn enough, one idea at a time, to sit down and play with friends. Comfort comes first. Rare situations and complex faan wait.

## The app's screens

| Screen | Scene | Purpose |
|---|---|---|
| Start | `Start` | Choose Learn to play, Play a hand or Settings |
| Learn | `Learn` | Choose and take lessons, and later the guided hand |
| Game | `Game` | Play a match against three opponents |

Learning and playing are separate scenes with their own controllers. They share the table, tiles and preferences, and neither knows about the other.

## Lessons

1. **Before you play:** what mahjong is, meet the tiles, set the table, the deal
2. **Making a hand:** the goal, building sets
3. **Playing:** taking a turn, calling, winning
4. **Faan:** why a complete hand isn't always enough, then a full guided hand

Left out on purpose: kongs, flowers, seat and round winds, who pays, competing calls and rare hands. Each may get a short tip later, the first time it comes up in a normal game.

## Phases

| Phase | Work |
|---|---|
| 1 | Start screen, lesson system, lessons 1 and 2 |
| 2 | Lessons 5 and 6, with activities for grouping tiles |
| 3 | Lessons 7 to 9, with prepared hands and planned opponents |
| 4 | Lesson 10 and the guided hand |
| 5 | A wall that players build, dice and dealing, for lessons 3 and 4, the guided hand and normal games |

The user approves each phase's wording before it is built. Each phase has its own review and pull request.

## How a lesson works

- A lesson is a list of steps. A step has text, perhaps something to do, and perhaps praise.
- Activities in phase 1: read, tap the right tiles, turn a tile over, tap your hand.
- A wrong tap never fails the step. It names the tile and lets the player try again.
- Next appears once the step is done. Back is always available.
- Finished lessons are remembered on the device and can be repeated. Lessons without steps show as "Coming soon".
- Tile letters and numbers are always shown in lessons, whatever the setting.
- Lessons use the game's own 3D tiles, standing on the table. They are turned over and marked in place.
- Wording lives in `Settings/Course.asset`.

`LessonSession` is plain C# and decides what is right. The view only shows it.
