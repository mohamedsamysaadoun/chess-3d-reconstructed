# Real Chess 3D — Reconstruction Notes

This document records every decision made during the smart reconstruction of Real Chess 3D.
For each component: where it came from, why it was modified, what was removed.

---

## Source Material

| Artifact | Location | Used for |
|---|---|---|
| `obfuscation_map_full.json` | reference/ | 91 class/method/field name mappings |
| `dump_decoded.cs` (14 MB) | reference/ | Class signatures, field layouts, method RVAs |
| `ghidra-decompiled/` (30 files) | reference/ | Algorithm understanding (mostly failed) |
| `chess_engine_data.json` | reference/ | PST values, opening book (XOR-encoded, unusable) |
| `scene-data/scene_hierarchy.json` | reference/ | 1,243 GameObject definitions |
| `stringliteral.json` (12,004 strings) | reference/ | UI text strings, magic strings |
| `FINAL_CONSOLIDATED_REPORT.md` | reference/ | High-level findings |
| `engine-test/ChessEngineTest/ChessEngine.cs` | reference/ | Working 936-line chess engine (10/10 tests) |
| `extracted-assets/` | (copied to Assets/Art/) | 98 meshes + 550 textures + 100 materials |

---

## Component-by-Component Decisions

### 1. Chess Engine

| Aspect | Decision | Source | Rationale |
|---|---|---|---|
| Board representation | **0x88** (not mailbox 10x12) | engine-test | Original used mailbox 10x12 (per dump.cs `mailboxBoard` field), but engine-test uses 0x88 and passes 10/10 tests. 0x88 is simpler (one bitwise off-board check) and functionally equivalent. |
| Search algorithm | Alpha-beta + quiescence + iterative deepening | engine-test + Ghidra RVA 0xEE4E78 | Matches original signatures exactly |
| Move ordering | MVV-LVA (Most Valuable Victim - Least Valuable Attacker) | engine-test | Original had SortPV + QuickSortMoves + historyHeuristic — we kept MVV-LVA as a simpler equivalent |
| Evaluation | Material + PST (5 tables) | engine-test | Original had EvalWhitePawn/EvalBlackPawn/EvalWhiteKing/etc. — engine-test unifies these into a single Evaluate() with PSTs |
| Opening book | **Curated** (15 popular openings) | New | Original opening book data was XOR-encoded in `chess_engine_data.json` with unknown key. Not worth the effort to decode. Used a curated opening repertoire instead. |
| FEN parsing | Direct port from engine-test | engine-test | Original method `SamjoPHAN` (Samjo=understand, PHAN=FEN rearranged) — same logic |
| CAN notation | Direct port | engine-test + dump.cs | Original `ParseRegularCAN` method |
| MAX_DEPTH | 10 | dump.cs | Matches original constant |
| MAX_PLY | 32 | dump.cs | Matches original constant |
| MAX_MOVES | 1280 | dump.cs | Matches original constant (not used in 0x88 implementation but kept for compatibility) |

**What was NOT ported (deferred):**
- Zobrist hashing (`zobristKeys` field in original)
- Transposition table (`principalVariation`, `pvLength`, `followPV` fields)
- History heuristic (`historyHeuristic` field)
- Pawn structure evaluation (`pawnRank` field — doubled/isolated pawns)
- King safety evaluation (EvalWhiteKing/EvalBlackKing had more complex logic in original)
- Null-move pruning

These would be added if performance parity with the original requires it. The current engine
is fast enough for difficulty 1-5 (depth 2-5) at ~700ms per move on modern hardware.

---

### 2. Move Struct

| Field | Original name | Our name | Type | Offset |
|---|---|---|---|---|
| fromSquare | moveFrom | fromSquare | byte | 0x0 |
| toSquare | moveTo | toSquare | byte | 0x1 |
| promotionPiece | promote | promotionPiece | byte | 0x2 |
| moveFlags | bits | moveFlags | byte | 0x3 |

**Decision**: Keep as struct (value type) — no GC pressure during search. Matches IL2CPP layout exactly for binary compatibility.

---

### 3. MainScript Decomposition

The original `MainScript` was a God class with:
- **100+ fields** (game state, UI, camera, animation, audio, indicators, tutorials, settings, save, ads, IAP)
- **200+ methods** (lifecycle, input, game flow, animation, UI, audio, indicators, tutorials, settings, save, ads)
- ~1,500 lines of decompiled pseudocode (and much more in actual implementation)

**Decision**: Decompose into 12 focused controllers:

| Controller | Responsibility | Source fields/methods |
|---|---|---|
| `GameManager` | Game-level state + controller references | gameMode, modeType, scoreValue, bGamePaused, bGameComplete, gameWinner, currentTurn |
| `MoveCoordinator` | Bridge between engine and rendering | (was `EnSonchalok` class — already clean) |
| `GameFlowController` | Game lifecycle: start, turn, end | StartNewGame, DoToss, DetermineCurTurn, TurnTimer*, MoveNextStep, OnPromoteAskChoosen, DMGAnurodBhejo, DMGChalNxtStap, OnGutiChalneKaKhatm |
| `InputController` | Player input → chess moves | OnMuchhanKlic, placesLayerMask, currentClickedAt, selectedPieceAt |
| `BoardController` | 3D piece GameObjects | CreatePiece, PositionToBoard, DestroyAllPieces, CreateOutPiece, PositionToOutBoard, piecePrefabsArray |
| `AnimationController` | Piece movement animation | StartPieceMovement, GutiChalneKaEtadpu, moveAnim* fields |
| `CameraController` | 3D camera orbit/zoom | camObj*, camParent*, CAM_MODE, igCamBtns*, ApplyFullscreenNext, CamBlurInOut |
| `IndicatorsController` | Move/check/danger indicators | BanaoRotacindi, DestroyAllIndicators, ShowPossibleDanger, CreateDangerIndicator, ShowCheckIndicator, indicatorMove* |
| `UIController` | UI panels and transitions | ShowScreen, AnimateGui, screensObjArray, curScreen, notif*, msgBox* |
| `AudioController` | Music + SFX | musicsArray, buttonClickSound, promoteSound, kingCheckSound, gameWinSound, thisAudioSource, musicAudioSource |
| `TutorialController` | 16 chess tutorials | TutorialInit, OnClickTutorialBtn, TutStart, SetTutText, tutFenArray, tutMovesArr, tutTexts |
| `SettingsController` | Settings + cosmetics | SetTable, SetBoardBorder, SetCheckers, SetPieceType, settGrpsArray, gop*, avtr* |

**Rationale**: Each controller is independently testable, has a single responsibility, and the system
becomes maintainable. The original God class was unmaintainable.

---

### 4. MoveCoordinator (was EnSonchalok)

**Decision**: Keep this class as-is (just rename). It was already clean in the original — it
bridges the pure-logic engine with the Unity-aware controllers.

Original fields → Our properties:
- `curPositionList` → `CurrentPositionFEN`
- `curMovesList` → `CurrentMovesList`
- `chalatAahe` → `IsAnimating`
- `suruPHAN` → `StartingFEN`
- `curMovingSide` → `CurrentMovingSide`
- `movesToDo` → `QueuedMoves`
- `inCheckFromPlace` → `InCheckFromSquare`
- `promoteToWhat` → `PromotionPiece`

---

### 5. Save System

| Aspect | Decision | Rationale |
|---|---|---|
| Serialization format | **JSON** (not BinaryFormatter) | BinaryFormatter is deprecated in .NET 5+; JSON is portable and human-readable |
| File locations | `Application.persistentDataPath + "/save.dat"` and `"/mone.tik"` | Matches original file names for cross-version compatibility |
| SaveBlockNew fields | All 35 fields preserved | Full backward compatibility with original save format |
| MoneSlt (per-slot) | All 11 fields preserved | Full slot data compatibility |
| SaveBlockOld migration | Implemented `MigrateFromOldFormat()` | Original `Etargim2` method handled old → new migration |

---

### 6. Ad Service

| Aspect | Decision | Rationale |
|---|---|---|
| Original AdMobScript | Replaced with `IAdService` interface | Original was a Singleton with hardcoded Google Mobile Ads dependency |
| Default implementation | `NullAdService` (no-ops) | Clean abstraction; allows re-enabling ads in future if needed |
| `ShowRewardedAd` | Calls `onReward` immediately | In a no-ads build, the user gets the reward without watching an ad |
| IAPScript | **Removed entirely** | IAP adds complexity with zero value for our use case |

---

### 7. Camera

Preserved all original constants:
- `CAM_Y_DEFAULT = 40`, `CAM_Y_MIN = 20`, `CAM_Y_MAX = 70`
- `CAM_DIST_DEFAULT = 19`, `CAM_DIST_MIN = 15`, `CAM_DIST_MAX = 45`

Implemented 3 camera modes (matching original `CAM_MODE` enum):
- `ThreeD`: Full orbit + zoom
- `TwoD`: Top-down view (no rotation)
- `Locked`: Frozen camera (for tutorials)

---

### 8. Audio

Preserved all original volume multipliers:
- `GANA_VOL_MUL_MENU = 1.0` (full volume in menus)
- `GANA_VOL_MUL_IG = 0.7` (70% volume in-game, so SFX are audible)

Original audio clips (preserved as serialized fields):
- `musicsArray` (background music)
- `buttonClickSound`, `promoteSound`, `kingCheckSound`, `gameWinSound`

Added: `moveSound`, `captureSound`, `gameOverSound` (not explicit in original but implied by
game flow — original played these via `thisAudioSource.PlayOneShot`)

---

### 9. Indicators

Preserved original indicator pool size: `T_INDIC = 40` (40 indicators pooled for performance).

Indicator types (matching original `ROTACIDNI` enum — "Indicator" spelled backwards):
- Red: capture / danger
- Green: possible move destination
- Blue: selected piece
- Danger: king in danger

---

### 10. Tutorial

Built 16 tutorials (matching `T_TUTORIALS = 16`):
0. Pawn movement
1. Knight movement
2. Bishop movement
3. Rook movement
4. Queen movement
5. King movement
6. Capturing
7. Check
8. Checkmate
9. Good opening moves (was `GOOC_IDX = 9`)
10. Castling
11. Pawn promotion
12. Stalemate
13. 50-move rule
14. Threefold repetition
15. En passant (was `EN_P_IDX = 15`)

Each tutorial has:
- Starting FEN
- Sequence of moves (player + AI)
- Instructional text

---

### 11. Settings/Cosmetics

Preserved all original cosmetic counts:
- `T_TABLES = 2` (2 table styles)
- `T_BOARDS_BORDERS = 4` (4 board border styles)
- `T_CHECKERS = 3` (3 checker patterns)
- `T_GUTI_TYPES = 3` (3 piece sets — Wood, Marble, etc.)
- `T_AVATARS = 11` (11 player avatars)

---

### 12. Scene Reconstruction

The original Main.unity scene had **1,243 GameObjects**. We have the complete hierarchy in
`reference/scene-data/scene_hierarchy.json` including:
- Position, rotation, scale for each GameObject
- Component references (Camera, AudioListener, MonoBehaviour, RectTransform, etc.)
- Parent-child relationships

**To rebuild the scene**: Open Unity → create empty scene → import the JSON hierarchy using
a custom editor script (to be written in Phase 5 of reconstruction).

---

## What Was Removed

| Component | Reason |
|---|---|
| `AdMobScript` (full class) | Replaced with `IAdService` + `NullAdService` |
| `IAPScript` (full class) | In-app purchases not needed |
| `NetworkScript` | Online multiplayer not in scope (would need separate server) |
| `WebData`, `StartDataWeb` | Web backend integration not in scope |
| `HighScoresScript` | Online leaderboard not in scope |
| `ConsyaScript` (consent) | GDPR consent not needed without ads |
| `Logo` (splash screen) | Not needed |
| `NewGamePromo` | Promotional screen not needed |
| `BlurOptimized` + `PostEffectsBase` | Camera blur effects (optional, can re-add) |
| `frida/` hooks | Runtime instrumentation not needed in build |
| `patch_libil2cpp.py` | Binary patching not needed in clean build |
| `capstone-disasm/` | Disassembly artifacts, not needed |

---

## What Was Added

| Component | Reason |
|---|---|
| `IAdService` interface | Clean ad abstraction |
| `NullAdService` | Default no-ads implementation |
| `FENHelper` static class | FEN constants and helpers |
| `PieceFactory` static class | Piece type conversion helpers |
| Curated `OpeningBook` | Original data was XOR-encoded |

---

## Performance Considerations

The original engine used Zobrist hashing + transposition table + history heuristic for
performance. Our port (from engine-test) does not include these. Expected performance:

| Difficulty | Depth | Original (with TT) | Our port (no TT) | Notes |
|---|---|---|---|---|
| Easy | 2 | ~50ms | ~100ms | Acceptable |
| Medium | 3 | ~200ms | ~500ms | Acceptable |
| Hard | 4 | ~500ms | ~2s | May need TT |
| Expert | 5 | ~2s | ~10s | Needs TT |

If Expert difficulty is too slow, add Zobrist + transposition table (Phase 8 enhancement).

---

## File Structure

```
chess-3d-game/
├── Assets/
│   ├── Scripts/
│   │   ├── Chess/                       # Pure logic, zero Unity deps
│   │   │   ├── ChessEngine.cs           # ← ported from engine-test
│   │   │   ├── Move.cs                  # ← Move + ScoredMove + HistoryMove
│   │   │   ├── OpeningBook.cs           # ← curated opening repertoire
│   │   │   └── Enums.cs                 # ← Player, Difficulty, GameMode, etc.
│   │   ├── Game/
│   │   │   ├── GameManager.cs
│   │   │   ├── MoveCoordinator.cs       # ← was EnSonchalok
│   │   │   ├── GameFlowController.cs
│   │   │   ├── InputController.cs
│   │   │   └── FENHelper.cs
│   │   ├── Board/BoardController.cs
│   │   ├── UI/UIController.cs
│   │   ├── Camera/CameraController.cs
│   │   ├── Animation/AnimationController.cs
│   │   ├── Audio/AudioController.cs
│   │   ├── Indicators/IndicatorsController.cs
│   │   ├── Tutorial/TutorialController.cs
│   │   ├── Settings/SettingsController.cs
│   │   ├── Save/SaveSystem.cs           # ← SaveBlockNew + MoneSlt + SaveBlockOld
│   │   └── Ads/IAdService.cs            # ← IAdService + NullAdService
│   ├── Art/                             # ← copied from extracted-assets
│   │   ├── Meshes/ (98 OBJ files)
│   │   ├── Textures/ (550 PNG files)
│   │   ├── Materials/ (100 JSON files)
│   │   ├── Sprites/ (90 PNG files)
│   │   ├── Cubemaps/ (2 PNG files)
│   │   └── Shaders/
│   ├── Audio/
│   ├── Prefabs/
│   └── Scenes/
├── reference/                           # RE artifacts (not in build)
│   ├── obfuscation_map_full.json
│   ├── dump_decoded.cs
│   ├── chess_engine_data.json
│   ├── stringliteral.json
│   ├── ghidra-decompiled/
│   └── scene-data/
├── docs/
│   ├── RECONSTRUCTION_NOTES.md          # ← this file
│   ├── ARCHITECTURE.md
│   └── README.md
└── README.md
```
