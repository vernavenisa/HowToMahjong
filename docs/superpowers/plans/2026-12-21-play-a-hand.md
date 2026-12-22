# Play a Hand Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Play full hands against three AI opponents by tapping tiles and buttons.

**Architecture:** `TableState` rebuilds the table from the player's own events, one at a time, so each step can be animated. `MatchController` alternates between playing events and asking for decisions.

**Tech Stack:** Unity 6000.3.28f1, URP 17.3, uGUI 2.0 with TextMeshPro, Input System 1.20, C# 9.

**Spec:** `docs/superpowers/specs/2026-12-21-playable-table-design.md`, check-in 2. The scoring breakdown, start screen and settings come at check-ins 3 and 4; this one ends a hand with a short summary.

## Global Constraints

- The view changes only from events delivered to the player's seat.
- No decision is requested until earlier events have been shown.
- The interface never reveals that an opponent could claim a tile.
- Tapping goes through the EventSystem and the Input System's UI module.
- Timing lives in `PacingSettings`; difficulty lives in `AiProfileAsset`.

## Review Focus

1. A bonus tile replaced before play: no tile is left standing apart as if just drawn.
2. Tapping quickly or on a tile that cannot be discarded: nothing illegal is sent.
3. Leaving Play mode in the middle of a decision: no errors and nothing left running.
4. Several chows on one discard: each can be told apart.
5. The player's claim loses to a higher one: they are told why.

### Task 1: Follow the game by events
- [ ] `TableState.Apply(GameEvent)`; tests that it matches the engine's `SeatView` throughout 100 hands from every seat
- [ ] `TableArrangement.For(TableState)`; every placed tile has a stable key and an owner

### Task 2: Choices and words
- [ ] `ActionChoices.For(legalActions, offered)`: win, kong, pung, chow, pass, in that order, with chows named by their tiles
- [ ] `GameText`: tile names, calls, winds, prompts; tested for every tile

### Task 3: Moving and tapping tiles
- [ ] `TableView.Show(state, seconds)` moves tiles from where they were
- [ ] First tap lifts, second tap discards; the latest discard is highlighted

### Task 4: Interface and match flow
- [ ] Player panels, center panel, action bar, prompt, hand summary
- [ ] `MatchController`, with AI decisions off the main thread

### Task 5: Setup
- [ ] Setup tool adds text resources, interface, profiles and pacing; softer tile shine
- [ ] Compile, commit, user check-in 2
