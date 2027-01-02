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

## Phase 2 wording, approved 2027-01-02

As each group is found, its tiles slide together on the table and get a label. Kongs are left out.

**The goal**

1. You're trying to collect 14 tiles that fit together: four sets and a pair.
2. Here's a finished hand. Let's find its parts.
3. A set is three tiles that belong together. Some sets are three of the same tile. *Tap the three matching bamboo tiles.*
4. Other sets are three numbers in a row. *Tap the 1, 2 and 3 of characters.*
5. The pair is two of the same tile. *Tap the pair.*
6. The six tiles left make two more sets, both in a row. *Tap the 2, 3 and 4 of dots.*
7. And there's the last one: 6, 7 and 8. Four sets and a pair, so this hand is finished.
8. You hold 13 tiles while you play. The 14th is the one that completes your hand.
9. You'll get that 14th tile by drawing it yourself, or by taking one another player discards. We'll practise both in Part 3. First, let's look more closely at building sets.

**Building sets**

1. Three of the same tile is called a pung. *Tap three tiles that make a pung.*
2. Three numbers in a row is called a chow. They must all be from the same suit. *Tap three tiles that make a chow.*
3. Winds and dragons have no numbers, so they can't make a chow. They can make a pung, though. *Tap the dragon pung.*
4. Numbers don't wrap around, so 8, 9, 1 isn't a chow. *Tap the tile that finishes this chow: 7, 8 and…*
5. Sometimes two different tiles would work. With a 4 and a 5, a 3 or a 6 makes a chow. *Tap both.*
6. A pair is just two of the same tile. You only need one in your hand.
7. Now finish a hand. It's one tile short. *Tap the tile it needs.*
