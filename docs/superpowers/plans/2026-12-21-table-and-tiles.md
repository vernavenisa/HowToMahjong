# Table and Tiles Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** A 3D table with every tile in its place, seen through the fixed camera, showing a real hand in progress.

**Architecture:** Plain layout code decides where each tile belongs. `TableView` moves tile objects there from a `SeatView`. An Editor tool creates the meshes, materials, prefab and scene once, and leaves later changes alone.

**Tech Stack:** Unity 6000.3.28f1, URP 17.3, C# 9, NUnit.

**Spec:** `docs/superpowers/specs/2026-12-21-playable-table-design.md`, check-in 1. The later check-ins get their own plans, shaped by what the first one shows.

## Global Constraints

- `Mahjong.View` uses only a `SeatView`, so hidden tiles cannot be shown.
- Measurements, camera and colors are serialized. No magic numbers.
- Landscape phones first. Both landscape directions, no portrait.
- The setup tool creates what is missing and never overwrites existing assets unless the user chooses Rebuild.
- Tile faces are original images, 42 faces in one sheet, with a second labelled sheet.
- Only managed Unity types in layout code, so its tests run in the harness.

## Review Focus

1. More discards than usual (24 for one player): no tile lands on another.
2. A player with four kongs: hand and sets still fit on screen.
3. Narrow and wide phones (4:3 to 21:9): the whole table and hand stay in view.
4. Running the setup tool twice: nothing is duplicated or reset.
5. An opponent's concealed kong: shown face down, with no face loaded.

## Running tests

The harness also compiles `Mahjong.View` and the Editor code against Unity's own libraries. Unity runs the tests and shows the result at check-in 1.

### Task 1: Tile faces

- [ ] Draw `Assets/_Project/Art/Tiles/TileFaces.png` and `TileFacesLabelled.png`: 2048 by 2048, 8 columns of 256 by 340 cells, in the order dots, bamboo, characters, winds, dragons, flowers, seasons
- [ ] Look at both sheets at full size and at phone size

### Task 2: Where tiles go

**Files:** `Table/TableMeasurements.cs`, `Table/TilePose.cs`, `Table/TileSlot.cs`, `Table/TableLayout.cs`, `Tests/ViewEditMode/TableLayoutTests.cs` and its assembly

**Produces:** `TableLayout(TableMeasurements)`, with places numbered from the viewer: 0 self, 1 right, 2 far, 3 left
- `Hand(int place, int tiles, bool hasDrawn, IReadOnlyList<int> meldSizes)`
- `Meld(int place, IReadOnlyList<int> meldSizes, int meld)`, `Discards(int place, int count)`, `Bonus(int place, int count)`

- [ ] Failing tests: no two tiles overlap with full hands, 24 discards, 8 flowers and every mix of up to four kongs; own drawn tile is set apart; the first discard row is nearest the center; each player's tiles face that player
- [ ] Implement; preview the camera with a software drawing of the layout at 4:3, 16:9, 19.5:9 and 21:9

### Task 3: Tiles, table and camera in Unity

**Files:** `Table/TileTheme.cs`, `Table/TileFaces.cs`, `Table/TileView.cs`, `Table/TableSettings.cs`, `Table/TableView.cs`, `Table/TableCamera.cs`, `Table/TablePreview.cs`, `Editor/TableSetup.cs`, `Editor/TileMeshBuilder.cs`, `Editor/Mahjong.View.Editor.asmdef`

- [ ] `TileFaces.IndexOf(TileKind)` maps every kind to its cell (tested)
- [ ] `TableView.Show(SeatView view)` places every visible tile and reuses tile objects
- [ ] `TableCamera` widens its view on narrow screens
- [ ] `TablePreview` plays part of a seeded hand with AI players and shows it
- [ ] Menu **Mahjong > Set Up Table** and **Mahjong > Rebuild Table**; also sets landscape
- [ ] Compile everything; commit; user check-in
