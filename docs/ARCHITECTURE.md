# Real Chess 3D — Architectural Analysis & Reconstruction Blueprint

**Generated**: 2026-07-13
**Source**: Reverse engineering of `Real Chess 3D` v1.35 (com.eivaagames.RealChess3DFree)
**Goal**: Smart reconstruction (نسخ ذكي) — not from scratch, not blind copy

---

## Part 1: Class Dependency Graph

### Layer 1 — Pure Chess Engine (zero Unity deps)

```
                    ┌─────────────────────┐
                    │   ChessEngine       │ ← sealed, main facade
                    │   (was SechDMG)     │
                    └──────────┬──────────┘
                               │
        ┌──────────────────────┼──────────────────────┐
        │                      │                      │
        ▼                      ▼                      ▼
┌───────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Move        │    │  ScoredMove     │    │  HistoryMove    │
│  (struct)     │    │  (struct)       │    │  (struct)       │
│ from/to/prom/ │    │ Move + score    │    │ move+capture+   │
│ flags         │    │                 │    │ castle+ep+fifty │
└───────────────┘    └─────────────────┘    └─────────────────┘
        ▲
        │
┌───────┴────────┐
│  OpeningBook   │
│ (was KhaataKhol)│
│ GetOpeningMove │
└────────────────┘
```

**Key insight**: ChessEngine references `OpeningBook` as a field. The engine is `sealed` (no inheritance). All engine structs are value types (no heap alloc per move).

### Layer 2 — Move Coordinator (was EnSonchalok)

```
┌──────────────────────────────────────────────────┐
│  MoveCoordinator (was EnSonchalok)               │
│  ─────────────────────────────────────────────   │
│  • curPositionList (FEN string)                  │
│  • curMovesList (move history string)            │
│  • chalatAahe (isAnimating)                      │
│  • suruPHAN (starting FEN)                       │
│  • curMovingSide (Player enum)                   │
│  • movesToDo (queued moves string)               │
│  • inCheckFromPlace                              │
│  • promoteToWhat                                 │
│  ─────────────────────────────────────────────   │
│  Bridge between ChessEngine (logic) and          │
│  MainController (Unity rendering)                │
└──────────────────────────────────────────────────┘
```

### Layer 3 — Game Controllers (Unity-aware, decomposed from MainScript)

```
                       ┌────────────────────────┐
                       │  GameManager           │  ← root controller
                       │  (was part of MainScript)│
                       └───────────┬─────────────┘
                                   │
       ┌───────────────────────────┼───────────────────────────┐
       │                           │                           │
       ▼                           ▼                           ▼
┌─────────────┐         ┌─────────────────┐         ┌────────────────┐
│ Board       │         │  GameFlow       │         │  Input         │
│ Controller  │         │  Controller     │         │  Controller    │
│             │         │                 │         │                │
│ CreatePiece │         │ StartNewGame    │         │ OnPieceClick   │
│ PositionTo  │         │ DoToss          │         │ OnSquareClick  │
│   Board     │         │ DetermineCurTurn│         │ Raycasting     │
│ DestroyAll  │         │ TurnTimer*      │         │                │
│   Pieces    │         │ MoveNextStep    │         │                │
│             │         │ OnPromoteAsk    │         │                │
└─────────────┘         │ AauThoreBhabInv │         └────────────────┘
                        │ DMGChalNxtStap  │
                        └─────────────────┘
                                   │
       ┌───────────────────────────┼───────────────────────────┐
       │                           │                           │
       ▼                           ▼                           ▼
┌─────────────┐         ┌─────────────────┐         ┌────────────────┐
│ Animation   │         │  Camera         │         │  Indicators    │
│ Controller  │         │  Controller     │         │  Controller    │
│             │         │                 │         │                │
│ StartPiece  │         │ Orbit/zoom      │         │ ShowPossible   │
│   Movement  │         │ 2D/3D toggle    │         │   Danger       │
│ OnGutiChal  │         │ Lock            │         │ ShowCheck      │
│   naKhatm   │         │ CAM_MODE enum   │         │   Indicator    │
│             │         │                 │         │ DestroyIndic   │
└─────────────┘         └─────────────────┘         └────────────────┘
                                   │
       ┌───────────────────────────┼───────────────────────────┐
       │                           │                           │
       ▼                           ▼                           ▼
┌─────────────┐         ┌─────────────────┐         ┌────────────────┐
│ UI          │         │  Audio          │         │  Tutorial      │
│ Controller  │         │  Controller     │         │  Controller    │
│             │         │                 │         │                │
│ ShowScreen  │         │ PlayMoveSound   │         │ TutorialInit   │
│ ShowNotif   │         │ PlayCapture     │         │ OnClickTut     │
│ ShowMsgBox  │         │ PlayCheck       │         │   Btn          │
│ AnimateGui  │         │ PlayWin         │         │ TutStart       │
│             │         │ Music*          │         │ SetTutText     │
└─────────────┘         └─────────────────┘         └────────────────┘
                                   │
                                   ▼
                       ┌────────────────────────┐
                       │  Settings/Cosmetics    │
                       │  Controller            │
                       │                        │
                       │ SetTable, SetBoard,    │
                       │ SetCheckers, SetPieces │
                       │ Avatars, Difficulty    │
                       └────────────────────────┘
```

### Layer 4 — Persistence

```
┌──────────────────┐         ┌──────────────────────┐
│  SaveSystem      │ ──────► │  SaveBlockNew        │
│  Save()/Load()   │         │  (35 fields:         │
│  BinaryFormatter │         │   settings, stats,   │
│  to save.dat +   │         │   slots, achievements│
│  mone.tik        │         │   )                  │
└──────────────────┘         └──────────────────────┘
                                      │
                                      ▼
                          ┌──────────────────────┐
                          │  MoneSlt             │
                          │  (per-slot state:    │
                          │   FEN, moves, mode,  │
                          │   difficulty, etc.)  │
                          └──────────────────────┘
```

### Layer 5 — Ads / IAP (to be stubbed out)

```
┌──────────────────┐         ┌──────────────────────┐
│  AdMobScript     │ ──────► │  BannerView,         │
│  (Singleton)     │         │  InterstitialAd,     │
│  → IAdService    │         │  RewardedAd          │
│  (stub all ads)  │         │  (to be removed)     │
└──────────────────┘         └──────────────────────┘

┌──────────────────┐
│  IAPScript       │ → REMOVE entirely (we want no IAP)
└──────────────────┘
```

### enums

```
Player        { EK=0 (White), DO=1 (Black) }
Difficulty    { EK=0, DO=1, TEEN=2, CHAR=3 }  ← 4 levels
GAME_MODE     { ... }                          ← Single/Multiplayer
MODE_TYPE     { ... }                          ← Mode variation
GamePanel     { ... 12 panels (Parda enum) }  ← UI screens
CAM_MODE      { 2D, 3D, Locked }
ROTACIDNI     { Red, Green, Blue, Danger }
```

---

## Part 2: Data Flow Map

### Input → Render flow (player makes a move)

```
1. User touches screen
   │
   ▼
2. InputController.OnSquareClick(square)
   │  • Raycasts against placesLayerMask
   │  • Identifies clicked square as CAN string (e.g. "e2")
   │
   ▼
3. GameFlowController.HandlePlayerMove(fromSquare, toSquare)
   │  • Reads MoveCoordinator.suruPHAN (current FEN)
   │  • Builds move string
   │
   ▼
4. MoveCoordinator.AppendMove(moveCAN)
   │  • Updates curMovesList
   │
   ▼
5. BoardController.PositionToBoard(animate: true)
   │  • Reads new FEN from MoveCoordinator
   │  • Destroys old pieces (DestroyAllPieces)
   │  • Creates new pieces (CreatePiece for each)
   │  • Animates via AnimationController
   │
   ▼
6. AnimationController.StartPieceMovement()
   │  • Tweens piece GameObject from moveFromPos → moveToPos
   │  • Plays SFX (move/capture/check)
   │  • On complete → OnGutiChalneKaKhatm()
   │
   ▼
7. GameFlowController.OnMoveComplete()
   │  • Check for checkmate/stalemate/promotion
   │  • If promotion: show promote UI → OnPromoteAskChoosen
   │  • If checkmate: trigger gameover screen
   │  • Else: switch turn → DetermineCurTurn
   │
   ▼
8. If AI's turn: → DMGAnurodBhejo() (request AI move)
   │
   ▼
9. ChessEngine.GetBestMove(fen, lastMove, depth, exactMove)
   │  • Returns CAN string
   │  • Runs on main thread (per dump)
   │
   ▼
10. MoveCoordinator.AppendMove(aiMove)
    │
    ▼
    (loop back to step 5)
```

### AI Search internal flow

```
GetBestMove(fen, lastMove, depth, exactMove)
   │
   ▼
ParseFEN(fen)
   │
   ▼
StartSearch(depth, exactMove)
   │
   ▼
for d = 1 to depth (iterative deepening):
   │
   ▼
   AlphaBeta(alpha, beta, depth, nullMove)
      │
      ├─ if depth==0 → QuiescenceSearch(alpha, beta, eM)
      │                  │
      │                  ├─ standPat = Evaluate()
      │                  ├─ GenerateCaptures()
      │                  └─ for each capture: -Quiescence(-beta, -alpha)
      │
      ├─ GenerateMoves() → pseudo-legal moves
      ├─ SortPV() / QuickSortMoves() (move ordering)
      │
      └─ for each move:
            MakeMove(move)
            score = -AlphaBeta(-beta, -alpha, depth-1, nullMove)
            UnmakeMove()
            
            if score > bestScore:
               bestScore = score
               if ply == 0: bestMove = move
            
            if score > alpha: alpha = score
            if alpha >= beta: break  // beta cutoff
   │
   ▼
return MoveToCAN(bestMove)
```

### Save/Load flow

```
User clicks "Save" →
  SaveSystem.Save(SaveBlockNew):
    • Build SaveBlockNew from current state
      - settings (sound, music, sensitivity, etc.)
      - statistics (games played, won, draws)
      - 3 slots (MoneSlt list: FEN + moves + mode + difficulty + date)
    • BinaryFormatter.Serialize(File.Open("/save.dat"))
    • BinaryFormatter.Serialize(File.Open("/mone.tik"))  ← slot data

User clicks "Load" →
  SaveSystem.Load():
    • BinaryFormatter.Deserialize("/mone.tik") → SaveBlockNew
    • Return SaveBlockNew
    MainController.ContinueGame() reads:
      - selected slot's FEN + moves
      - calls PositionToBoard(animate: false)
```

---

## Part 3: State Machine

### Game-level state machine

```
                              ┌─────────────┐
                              │             │
                              │  BOOT       │
                              │ (loading)   │
                              │             │
                              └──────┬──────┘
                                     │
                                     ▼
                              ┌─────────────┐
                ┌─────────────│   MAIN      │
                │             │   MENU      │◀──────────┐
                │             └──────┬──────┘           │
                │                    │                  │
                │   ┌────────────────┼─────────────┐    │
                │   │                │             │    │
                │   ▼                ▼             │    │
                │ ┌──────┐    ┌────────────┐       │    │
                │ │NEW   │    │CONTINUE    │       │    │
                │ │GAME  │    │(load slot) │       │    │
                │ │SETUP │    └─────┬──────┘       │    │
                │ └──┬───┘          │              │    │
                │    │              │              │    │
                │    ▼              ▼              │    │
                │ ┌─────────────────────────┐      │    │
                │ │   TOSS                  │      │    │
                │ │   (decide who's white)  │      │    │
                │ └────────────┬────────────┘      │    │
                │              │                   │    │
                │              ▼                   │    │
                │ ┌──────────────────────────────┐ │    │
                │ │     PLAYING                  │ │    │
                │ │  ┌──────────┐  ┌──────────┐  │ │    │
                │ │  │PLAYER    │◀▶│AI        │  │ │    │
                │ │  │TURN      │  │THINKING  │  │ │    │
                │ │  │          │  │          │  │ │    │
                │ │  │(waiting  │  │(ChessEng │  │ │    │
                │ │  │for input)│  │.GetBestMv│  │ │    │
                │ │  └──────────┘  └──────────┘  │ │    │
                │ │                              │ │    │
                │ │  • Promotion prompt overlay  │ │    │
                │ │  • Check indicator overlay   │ │    │
                │ │  • Pause overlay             │ ─┼────┼─▶ PAUSE
                │ │  • Undo overlay              │ │    │   (overlay)
                │ └────────────┬─────────────────┘ │    │
                │              │                   │    │
                │              ▼                   │    │
                │ ┌──────────────────────────────┐ │    │
                │ │    GAME OVER                 │ │    │
                │ │  • Checkmate / Stalemate     │ │    │
                │ │  • Draw (50-move, 3-fold)    │ │    │
                │ │  • Resignation               │ │    │
                │ │  Buttons: Rematch / Main Menu│ │    │
                │ └────────────┬─────────────────┘ │    │
                │              │                   │    │
                │              └───────────────────┴────┘
                │                                  (back to menu)
                │
                ▼
        ┌──────────────┐
        │  TUTORIAL    │
        │  (16 lessons)│
        └──────┬───────┘
               │
               ▼
        (back to menu)
```

### Per-move sub-state machine

```
IDLE ──────player clicks piece────────▶ PIECE_SELECTED
                                            │
                              AI thinking   │
                              (during AI)   │
                                  │         │
                                  ▼         ▼
                              THINKING ◀── ANIMATING
                                  │         │
                                  │  ┌──────┘
                                  │  │
                                  ▼  ▼
                                 PROMPT_PROMOTION
                                       │
                                       ▼
                                  ANIMATING
                                       │
                                       ▼
                              CHECKING_GAME_OVER
                                  │       │
                                  ▼       ▼
                              IDLE     GAME_OVER
```

### UI panel state machine (Parda enum)

```
FIRST_LOAD ──▶ MAIN_MENU ──▶ NEW_GAME_SETUP
                    │              │
                    │              ▼
                    │         GAME_SETUP_OPTIONS
                    │         (avatars, difficulty)
                    │              │
                    │              ▼
                    │         GAME_LOBBY (online)
                    │              │
                    ▼              ▼
              CONTINUE ─────▶ IN_GAME
              _GAME             │
                                ├─▶ PAUSE_MENU
                                ├─▶ PROMOTE_PROMPT
                                ├─▶ UNDO_CONFIRM
                                ├─▶ GAME_OVER
                                ├─▶ TUTORIAL_OVERLAY
                                ├─▶ SETTINGS
                                ├─▶ CUSTOMIZE
                                │   (table, board, pieces)
                                ├─▶ STATS
                                ├─▶ HELP
                                ├─▶ RATE_US
                                └─▶ IAP (REMOVE)
```

---

## Part 4: Algorithm Inventory

| Algorithm | Source (RE) | Implementation | Complexity | Notes |
|---|---|---|---|---|
| **0x88 Board Representation** | dump.cs (mailbox 10x12 originally) | engine-test/ChessEngine.cs uses 0x88 | O(1) off-board check | Easier than mailbox, equivalent functionally |
| **Alpha-Beta Pruning** | Ghidra (RVA 0xEE4E78) | engine-test/ChessEngine.cs:752 | O(b^d) where b≈35, d≤10 | Standard alpha-beta with cutoffs |
| **Quiescence Search** | Ghidra (RVA 0xEE5290) | engine-test/ChessEngine.cs:806 | O(b^q) where q≈captures only | Stand-pat + captures only |
| **Iterative Deepening** | dump.cs (GetBestMove calls AlphaBeta in loop) | engine-test/ChessEngine.cs:183 | O(d × b^d) | Loop from depth 1 to target |
| **PST Evaluation** | Ghidra (EvalWhitePawn, etc.) | engine-test/ChessEngine.cs:693 | O(64) per eval | 5 PSTs: pawn, knight, bishop, king MG, king EG |
| **Material Counting** | Ghidra (Evaluate) | engine-test/ChessEngine.cs:693 | O(64) | pieceValues array |
| **MVV-LVA Move Ordering** | Ghidra (SortPV, QuickSortMoves) | engine-test/ChessEngine.cs:838 | O(n log n) per ply | Victim value × 10 − attacker value |
| **MakeMove / UnmakeMove** | Ghidra (RVA 0xEE6570 / 0xEE6A98) | engine-test/ChessEngine.cs:478 / 559 | O(1) each | HistoryMove stack for unmake |
| **Attack Detection** | Ghidra (IsSquareAttacked, RVA 0xEE7D28) | engine-test/ChessEngine.cs:610 | O(64) worst case | Per-direction raycast scan |
| **FEN Parsing** | Ghidra (ParseFEN, RVA 0xEE4130) | engine-test/ChessEngine.cs:207 | O(n) | Standard FEN parser |
| **CAN Notation** | dump.cs (ParseRegularCAN) | engine-test/Move.cs:27 + ChessEngine.cs:856 | O(1) | Coordinate Algebraic Notation |
| **Opening Book** | dump.cs (OpeningBook.GetOpeningMove) | engine-test/Move.cs:64 (stubbed) | O(1) lookup | Real data was XOR-encoded in chess_engine_data.json — we'll use stockfish-like openings |
| **Zobrist Hashing** | dump.cs (zobristKeys field) | NOT in engine-test | O(1) per move | TODO: add for transposition table |
| **Transposition Table** | dump.cs (PV table fields) | NOT in engine-test | O(1) lookup | TODO: add for performance |
| **History Heuristic** | dump.cs (historyHeuristic field) | NOT in engine-test | O(1) update | TODO: add for move ordering |
| **Pawn Structure Eval** | dump.cs (pawnRank field) | NOT in engine-test | O(8) per file | TODO: doubled/isolated pawns |
| **King Safety Eval** | Ghidra (EvalWhiteKing, EvalBlackKing) | NOT in engine-test | O(8) around king | TODO: shield pawns + attackers |

### What we'll port from engine-test (already working)

✅ 0x88 board, FEN parser, move generation (pawn/knight/bishop/rook/queen/king), castling, en passant, promotion, make/unmake, attack detection, evaluate (material + PST), alpha-beta, quiescence, iterative deepening, MVV-LVA, CAN notation

### What we'll ADD to match the original engine

🆕 Zobrist hashing → transposition table (3-5× speedup)
🆕 History heuristic (better move ordering → fewer nodes)
🆕 PV tracking (principal variation for move ordering)
🆕 Pawn structure eval (doubled, isolated, passed pawns)
🆕 King safety eval (shield pawns, attacker count)
🆕 Null-move pruning (2× speedup in non-endgame positions)
🆕 Late move reductions (additional speedup)

---

## Part 5: Reconstruction Blueprint (per class)

### 1. ChessEngine (sealed class)

**Responsibilities**:
- Hold board state (0x88 representation)
- Generate legal moves
- Search game tree for best move
- Evaluate positions
- Make/unmake moves with full state restoration

**Public API**:
```csharp
public sealed class ChessEngine
{
    public string GetBestMove(string fen, string lastMove, int depth, bool exactMove);
    public void ParseFEN(string fen);
    public int Evaluate();
    public bool IsInCheck(int color);
    public List<Move> GenerateLegalMoves();
    public void MakeMove(Move m);
    public void UnmakeMove();
}
```

**Invariants**:
- `side` field always reflects whose turn it is (after MakeMove, side is swapped)
- `history` stack depth == `ply` field
- `castlingRights` bits: 1=WK, 2=WQ, 4=BK, 8=BQ
- After ParseFEN, board is in valid state matching FEN

**Rationale**:
- Use 0x88 (not mailbox) because engine-test already works with 0x88 and 10/10 tests pass
- Add Zobrist + transposition table as performance layer (optional, deferred until parity is verified)

**Decomposition**: Single class (sealed) — matches original. Internal methods grouped by concern:
- Board state management
- Move generation (per piece type)
- Make/Unmake
- Attack detection
- Evaluation
- Search

---

### 2. Move (struct)

**Responsibilities**:
- Represent a single chess move compactly
- Parse/serialize CAN notation

**Layout** (4 bytes, matches IL2CPP):
```
byte fromSquare       (0x88 square)
byte toSquare         (0x88 square)
byte promotionPiece   (0=none, 2=knight, 3=bishop, 4=rook, 5=queen)
byte moveFlags        (bit 0=capture, 1=castle, 2=ep, 3=promotion, 4=double-pawn)
```

**Public API**:
```csharp
public struct Move
{
    public static Move Empty { get; }
    public static Move ParseCAN(string can);
    public override string ToString();  // → CAN string
    public static bool operator ==(Move a, Move b);
    public static bool operator !=(Move a, Move b);
}
```

**Rationale**: Keep as struct (value type) — no GC pressure during search.

---

### 3. ScoredMove, HistoryMove (structs)

**ScoredMove**: `{ Move move; int score; }` — for move sorting
**HistoryMove**: `{ Move move; int capture; int castlingRights; int ep; int fifty; }` — for unmake stack

---

### 4. OpeningBook

**Responsibilities**:
- Return opening move for given position
- Random selection among equally-good moves

**Public API**:
```csharp
public class OpeningBook
{
    public short GetOpeningMove(int moveNumber);
}
```

**Implementation strategy**:
- Hard-code a small opening repertoire (~20 popular openings, ~5 moves each)
- Look up current FEN hash in opening table
- Return random move from matching entries

**Rationale**: Original opening book data is XOR-encoded in `chess_engine_data.json` and we couldn't decode it. Use a curated opening set instead.

---

### 5. MoveCoordinator (was EnSonchalok)

**Responsibilities**:
- Bridge between ChessEngine (logic) and MainController (Unity rendering)
- Track current FEN + move list
- Manage animation state
- Track check status

**Fields (translated from EnSonchalok)**:
```csharp
public class MoveCoordinator
{
    public string CurrentPositionFEN { get; set; }  // was curPositionList
    public string CurrentMovesList { get; set; }    // was curMovesList
    public bool IsAnimating { get; set; }           // was chalatAahe
    public string StartingFEN { get; set; }         // was suruPHAN
    public Player CurrentMovingSide { get; set; }   // was curMovingSide
    public string QueuedMoves { get; set; }         // was movesToDo
    public string InCheckFromSquare { get; set; }   // was inCheckFromPlace
    public string PromotionPiece { get; set; }      // was promoteToWhat
}
```

**Rationale**: This class is the cleanest in the original — we'll keep it as-is (just rename).

---

### 6. GameManager (decomposed from MainScript)

**Responsibilities** (high-level orchestration only):
- Hold game state (mode, modeType, score, paused, complete, winner)
- Coordinate between controllers
- Lifetime: from game start to game over

**Fields** (only game-level state, NOT UI/camera/animation fields):
```csharp
public class GameManager : MonoBehaviour
{
    public GameMode GameMode { get; private set; }
    public ModeType ModeType { get; private set; }
    public int Score { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsComplete { get; private set; }
    public Player Winner { get; private set; }
    public bool WasDraw { get; private set; }
    public Player CurrentTurn { get; private set; }
    public Player HumanSide { get; private set; }
    public Difficulty AIDifficulty { get; private set; }
    
    // References to other controllers
    public ChessEngine Engine { get; private set; }
    public MoveCoordinator MoveCoord { get; private set; }
    public BoardController Board { get; private set; }
    public GameFlowController Flow { get; private set; }
    public InputController Input { get; private set; }
    public AnimationController Animation { get; private set; }
    public CameraController Camera { get; private set; }
    public UIController UI { get; private set; }
    public AudioController Audio { get; private set; }
    public IndicatorsController Indicators { get; private set; }
    public TutorialController Tutorial { get; private set; }
    public SettingsController Settings { get; private set; }
    public SaveSystem SaveSystem { get; private set; }
}
```

**Rationale**: MainScript was 100+ fields and ~200 methods. By decomposing into 10+ controllers, each becomes testable and the system becomes maintainable.

---

### 7-16. The Decomposed Controllers

| Controller | Responsibility | Source methods (from MainScript) |
|---|---|---|
| **BoardController** | Manage 3D piece GameObjects | CreatePiece, PositionToBoard, DestroyAllPieces, CreateOutPiece, PositionToOutBoard |
| **GameFlowController** | Game lifecycle: start, turn switch, end | StartNewGame, DoToss, DetermineCurTurn, GameStartAfterToss, TurnTimer*, MoveNextStep, OnPromoteAskChoosen, DMGAnurodBhejo, DMGChalNxtStap, AauThoreBhabInv, OnGutiChalneKaKhatm |
| **InputController** | Player input → chess moves | OnMuchhanKlic (was click handler), raycasting, square identification |
| **AnimationController** | Piece movement animation | StartPieceMovement, GutiChalneKaEtadpu (animate piece movement), moveAnim* fields |
| **CameraController** | 3D camera orbit/zoom | camObj*, camParent*, CAM_MODE, igCamBtns*, ApplyFullscreenNext, CamBlurInOut |
| **IndicatorsController** | Move/check/danger indicators | BanaoRotacindi, DestroyAllIndicators, ShowPossibleDanger, CreateDangerIndicator, ShowCheckIndicator, ShowCustomCheckIndic, HideCheckIndicator |
| **UIController** | UI panels and transitions | ShowScreen, ShowNotif*, ShowMsgBox, AnimateGui, btnAnim*, notif*, msgBox* |
| **AudioController** | Music + SFX | PlayMoveSound (implicit in StartPieceMovement), PlayCapture, PlayCheck, PlayWin, musicAudioSource*, thisAudioSource* |
| **TutorialController** | 16 chess tutorials | TutorialInit, OnClickTutorialBtn, OnClickTutSelBtn, TutStart, SetTutText, OnTutMoveComplete, FadTutBtnsGrpInv, OnClickTutMainMenuBtn, QuitTOMMFromTut, OnClickTutNextBtn, OnClickTutAgainBtn, OnClickTutStepsNextBtn, TutAnimCoro |
| **SettingsController** | Game settings + cosmetics | SetTable, SetBoardBorder, SetCheckers, SetPieceType, avtr*, gop*, sett*, rules* |
| **SaveSystem** | Binary save/load (already separate class) | Save(), Load(), Etargim2 (migrate old format), GPID |

---

### 17. AdMobScript → IAdService (stub)

**Strategy**: Replace with `IAdService` interface + `NullAdService` implementation:
```csharp
public interface IAdService
{
    void Init(float volume);
    void ShowBanner();
    void HideBanner();
    void ShowInterstitial();
    void ShowRewardedAd(Action onReward);
}

public class NullAdService : IAdService
{
    public void Init(float volume) { }
    public void ShowBanner() { }
    public void HideBanner() { }
    public void ShowInterstitial() { }
    public void ShowRewardedAd(Action onReward) { }
}
```

**Rationale**: All ad calls in MainScript become no-ops. IAPScript removed entirely.

---

### 18. SaveBlockNew + MoneSlt (data classes)

**Strategy**: Keep as-is, but migrate to JSON serialization (cleaner than BinaryFormatter):
- Add `[Serializable]` attributes
- Replace BinaryFormatter with `JsonUtility.ToJson/FromJson`
- File extensions stay `.dat` / `.tik` for compatibility

---

## Part 6: Reconstruction Order

| Phase | What | Time estimate |
|---|---|---|
| **P0: Setup** | Create Unity project structure, copy assets | 1 hour |
| **P1: Engine** | Port engine-test ChessEngine + Move + OpeningBook to Unity | 2 hours |
| **P2: Data** | Implement SaveBlockNew + SaveSystem + enums | 1 hour |
| **P3: Controllers** | Implement 10 decomposed controllers (skeletons first) | 4 hours |
| **P4: Scene** | Reconstruct Main.unity from scene_hierarchy.json | 3 hours |
| **P5: Wiring** | Wire controllers to scene GameObjects | 2 hours |
| **P6: Integration** | End-to-end game flow test | 2 hours |
| **P7: Visual parity** | Match original visuals (camera, lighting, materials) | 2 hours |
| **P8: Audio** | Wire SFX + music | 1 hour |
| **P9: Tutorials** | Port 16 tutorials | 2 hours |
| **P10: Polish** | Difficulty levels, customization, stats | 2 hours |
| **P11: Test + ship** | Build, test, document | 2 hours |

**Total: ~24 hours of work**

---

## Part 7: Critical Decisions Log

| # | Decision | Alternatives rejected | Rationale |
|---|---|---|---|
| 1 | Use 0x88 board (from engine-test) instead of mailbox 10x12 (original) | Re-implement mailbox 10x12 | engine-test passes 10/10 tests with 0x88, simpler, equivalent |
| 2 | Decompose MainScript into 10+ controllers | Keep as God class; do minimal cleanup | God class is unmaintainable; decomposition allows per-controller testing |
| 3 | Stub ads via IAdService + NullAdService | Remove AdMobScript entirely | Cleaner abstraction; allows re-enabling ads in future if needed |
| 4 | Remove IAPScript entirely | Stub it like ads | IAP adds complexity with zero value for our use case |
| 5 | Migrate SaveSystem to JSON | Keep BinaryFormatter | BinaryFormatter is deprecated in .NET 5+; JSON is portable |
| 6 | Curated opening book (hard-coded) | Try to decode XOR-encoded chess_engine_data.json | Data is XOR-encoded with unknown key; not worth the effort |
| 7 | Add Zobrist + transposition table (deferred) | Skip entirely; keep simple | Original engine had these; we'll add only if performance parity requires |
| 8 | Use scene_hierarchy.json to rebuild Main.unity | Build scene from scratch | JSON has all 1,243 GameObjects with positions/rotations/components |
| 9 | Use extracted assets directly (98 meshes, 550 textures) | Re-create assets from scratch | Assets are functional; no need to redo artwork |
| 10 | Keep MoveCoordinator as a clean class (was EnSonchalok) | Decompose further | Already clean; minimal translation needed |

---

## Part 8: File Structure for Reconstructed Unity Project

```
chess-3d-game/
├── Assets/
│   ├── Scripts/
│   │   ├── Chess/                       # Pure logic, zero Unity deps
│   │   │   ├── ChessEngine.cs           # ← ported from engine-test
│   │   │   ├── Move.cs                  # ← ported from engine-test
│   │   │   ├── ScoredMove.cs
│   │   │   ├── HistoryMove.cs
│   │   │   ├── OpeningBook.cs           # ← curated opening repertoire
│   │   │   └── Enums.cs                 # Player, Difficulty, etc.
│   │   ├── Game/
│   │   │   ├── GameManager.cs           # ← root orchestrator
│   │   │   ├── MoveCoordinator.cs       # ← was EnSonchalok
│   │   │   ├── GameFlowController.cs
│   │   │   ├── InputController.cs
│   │   │   └── GameEnums.cs             # GameMode, ModeType, GamePanel, CamMode
│   │   ├── Board/
│   │   │   ├── BoardController.cs       # 3D piece GameObjects
│   │   │   └── PieceFactory.cs
│   │   ├── UI/
│   │   │   ├── UIController.cs
│   │   │   ├── PardaPanel.cs            # panel enum mapping
│   │   │   ├── NotifController.cs
│   │   │   └── MsgBoxController.cs
│   │   ├── Camera/
│   │   │   └── CameraController.cs
│   │   ├── Animation/
│   │   │   └── AnimationController.cs
│   │   ├── Audio/
│   │   │   └── AudioController.cs
│   │   ├── Indicators/
│   │   │   └── IndicatorsController.cs
│   │   ├── Tutorial/
│   │   │   └── TutorialController.cs
│   │   ├── Settings/
│   │   │   ├── SettingsController.cs
│   │   │   └── CosmeticsController.cs
│   │   ├── Save/
│   │   │   ├── SaveSystem.cs
│   │   │   ├── SaveBlockNew.cs
│   │   │   └── MoneSlt.cs
│   │   └── Ads/
│   │       ├── IAdService.cs
│   │       └── NullAdService.cs
│   ├── Art/
│   │   ├── Meshes/                      # ← 98 OBJs from extracted-assets
│   │   ├── Textures/                    # ← 550 PNGs from extracted-assets
│   │   ├── Materials/                   # ← 100 materials from extracted-assets
│   │   ├── Sprites/                     # ← 90 sprites
│   │   ├── Cubemaps/                    # ← 2 cubemaps (skybox)
│   │   └── Shaders/                     # ← 51 shaders
│   ├── Audio/                           # ← extracted SFX + music
│   ├── Prefabs/
│   │   ├── Pieces/                      # 6 piece prefabs × 3 sets = 18
│   │   ├── Board/
│   │   ├── Indicators/
│   │   └── UI/
│   └── Scenes/
│       └── Main.unity                   # ← reconstructed from scene_hierarchy.json
├── Packages/
├── ProjectSettings/
├── reference/                           # RE artifacts (not in build)
│   ├── obfuscation_map_full.json
│   ├── ghidra-decompiled/
│   ├── scene-data/
│   ├── chess_engine_data.json
│   └── stringliteral.json
├── docs/
│   ├── RECONSTRUCTION_NOTES.md
│   ├── ARCHITECTURE.md                  # ← this file
│   └── README.md
└── README.md
```
