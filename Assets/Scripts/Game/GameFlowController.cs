using System;
using System.Collections;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Game Flow Controller — manages the game lifecycle.
    /// Decomposed from MainScript (was a God class with 100+ fields and 200+ methods).
    ///
    /// Responsibilities:
    /// - Start new game / continue saved game
    /// - Toss (decide who plays white)
    /// - Determine whose turn it is
    /// - Turn timer
    /// - Move execution flow (player → animation → AI → animation → ...)
    /// - Promotion prompt
    /// - Game over detection
    /// </summary>
    public class GameFlowController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private AnimationController animationController;
        [SerializeField] private BoardController boardController;
        [SerializeField] private UIController uiController;
        [SerializeField] private IndicatorsController indicatorsController;

        [Header("Turn Timer")]
        [SerializeField] private bool turnTimerRunning = false;
        [SerializeField] private float turnFullTime = 300f;  // 5 minutes default
        [SerializeField] private float turnTimeRemaining = 0f;

        [Header("Undo")]
        [SerializeField] private const int MAX_UNDO_ALLOWED = 2;
        [SerializeField] private int undoDoneCounter = 0;

        /// <summary>
        /// Start a new game with the given configuration.
        /// Original: StartNewGame(int v, bool c, bool r) where v=slot, c=continue, r=replay.
        /// </summary>
        public void StartNewGame(GameMode mode, ModeType modeType, Difficulty difficulty,
                                  Player humanSide, bool isPlayer1White)
        {
            gameManager.SetGameMode(mode);
            gameManager.SetModeType(modeType);
            gameManager.SetDifficulty(difficulty);
            gameManager.SetHumanSide(humanSide);
            gameManager.SetPlayer1White(isPlayer1White);

            // Initialize starting position
            string startFEN = FENHelper.StartingPosition;
            gameManager.MoveCoord.Init(startFEN);
            gameManager.Engine.ParseFEN(startFEN);

            // Reset state
            gameManager.ResetGameState();
            undoDoneCounter = 0;

            // Build the board
            boardController.PositionToBoard(animate: false);

            // Decide who goes first
            DetermineCurTurn();

            // Show in-game UI
            uiController.ShowScreen(GamePanel.InGame);

            // If AI is white, start AI move
            if (gameManager.CurrentTurn != gameManager.HumanSide &&
                gameManager.GameMode == GameMode.VsCPU)
            {
                StartCoroutine(RequestAIMove());
            }
        }

        /// <summary>
        /// Determine whose turn it is based on the FEN.
        /// Original: DetermineCurTurn.
        /// </summary>
        public void DetermineCurTurn()
        {
            // Read side to move from FEN
            var fen = gameManager.MoveCoord.CurrentPositionFEN;
            var parts = fen.Split(' ');
            if (parts.Length >= 2)
            {
                gameManager.SetCurrentTurn(parts[1] == "w" ? Player.White : Player.Black);
            }
            else
            {
                gameManager.SetCurrentTurn(Player.White);
            }
        }

        /// <summary>
        /// Do the toss — randomly decide who plays white.
        /// Original: DoToss.
        /// </summary>
        public void DoToss(System.Action<bool> onTossComplete)
        {
            StartCoroutine(TossCoroutine(onTossComplete));
        }

        private IEnumerator TossCoroutine(System.Action<bool> onTossComplete)
        {
            // Animate toss (placeholder — original had coin flip animation)
            yield return new WaitForSeconds(1.5f);

            bool player1IsWhite = UnityEngine.Random.value > 0.5f;
            onTossComplete?.Invoke(player1IsWhite);
        }

        /// <summary>
        /// Start the turn timer.
        /// Original: TurnTimerStart(float t).
        /// </summary>
        public void TurnTimerStart(float timeSeconds)
        {
            turnFullTime = timeSeconds;
            turnTimeRemaining = timeSeconds;
            turnTimerRunning = true;
        }

        /// <summary>
        /// Stop the turn timer.
        /// </summary>
        public void TurnTimerStop()
        {
            turnTimerRunning = false;
        }

        private void Update()
        {
            if (turnTimerRunning && gameManager != null && !gameManager.IsPaused)
            {
                turnTimeRemaining -= Time.deltaTime;
                if (turnTimeRemaining <= 0)
                {
                    turnTimeRemaining = 0;
                    turnTimerRunning = false;
                    OnTurnTimeOut();
                }
                uiController.UpdateTurnTimer(turnTimeRemaining);
            }
        }

        private void OnTurnTimeOut()
        {
            // Current player loses on time
            gameManager.SetGameComplete(
                winner: gameManager.CurrentTurn == Player.White ? Player.Black : Player.White,
                wasDraw: false);
            uiController.ShowScreen(GamePanel.GameOver);
        }

        /// <summary>
        /// Handle a player's move (from InputController).
        /// </summary>
        public void HandlePlayerMove(string fromSquare, string toSquare, string promotionPiece = "")
        {
            if (gameManager.CurrentTurn != gameManager.HumanSide &&
                gameManager.GameMode == GameMode.VsCPU)
                return;  // Not player's turn

            string moveCAN = fromSquare + toSquare;
            if (!string.IsNullOrEmpty(promotionPiece))
                moveCAN += promotionPiece;

            ExecuteMove(moveCAN);
        }

        /// <summary>
        /// Execute a move (player or AI) and trigger animation.
        /// </summary>
        public void ExecuteMove(string moveCAN)
        {
            if (gameManager.MoveCoord.IsAnimating)
                return;  // Wait for current animation

            // Parse move
            Move move = Move.ParseCAN(moveCAN);

            // Verify legal
            var legalMoves = gameManager.Engine.GenerateLegalMoves();
            bool isLegal = false;
            foreach (var m in legalMoves)
            {
                if (m.fromSquare == move.fromSquare && m.toSquare == move.toSquare)
                {
                    isLegal = true;
                    // If promotion, use the player's choice
                    if (move.IsPromotion)
                        move = m;  // Use generated promotion piece
                    break;
                }
            }
            if (!isLegal) return;

            // Check for promotion (need user input)
            if (move.IsPromotion && string.IsNullOrEmpty(move.promotionPiece.ToString()))
            {
                uiController.ShowPromotionPrompt(gameManager.CurrentTurn, (piece) =>
                {
                    move.promotionPiece = piece;
                    ProceedWithMove(move);
                });
                return;
            }

            ProceedWithMove(move);
        }

        private void ProceedWithMove(Move move)
        {
            // Apply to engine
            gameManager.Engine.MakeMove(move);
            gameManager.MoveCoord.AppendMove(move.ToString());
            gameManager.MoveCoord.SwitchSide();
            gameManager.MoveCoord.IsAnimating = true;

            // Update FEN
            gameManager.MoveCoord.CurrentPositionFEN = FENHelper.BoardToFEN(gameManager.Engine);

            // Animate
            animationController.StartPieceMovement(move, () =>
            {
                OnMoveAnimationComplete(move);
            });
        }

        /// <summary>
        /// Called when a piece movement animation finishes.
        /// Original: OnGutiChalneKaKhatm (Guti = piece, Chalne = moving, Khatm = end).
        /// </summary>
        public void OnMoveAnimationComplete(Move move)
        {
            gameManager.MoveCoord.IsAnimating = false;

            // Play SFX
            if (move.IsCapture)
                gameManager.Audio.PlayCapture();
            else
                gameManager.Audio.PlayMove();

            // Check for check
            var opponent = gameManager.CurrentTurn == Player.White ? Player.Black : Player.White;
            if (gameManager.Engine.IsInCheck((int)opponent))
            {
                gameManager.Audio.PlayCheck();
                indicatorsController.ShowCheckIndicator();
            }

            // Check for game over
            var opponentMoves = gameManager.Engine.GenerateLegalMoves();
            if (opponentMoves.Count == 0)
            {
                if (gameManager.Engine.IsInCheck((int)opponent))
                {
                    // Checkmate — current player wins
                    gameManager.SetGameComplete(
                        winner: gameManager.CurrentTurn,
                        wasDraw: false);
                }
                else
                {
                    // Stalemate
                    gameManager.SetGameComplete(
                        winner: Player.White,  // doesn't matter
                        wasDraw: true);
                }
                uiController.ShowScreen(GamePanel.GameOver);
                return;
            }

            // Switch turn
            gameManager.SwitchTurn();

            // If AI's turn, request move
            if (gameManager.GameMode == GameMode.VsCPU &&
                gameManager.CurrentTurn != gameManager.HumanSide)
            {
                StartCoroutine(RequestAIMove());
            }
        }

        /// <summary>
        /// Request a move from the chess engine (AI).
        /// Original: DMGAnurodBhejo (DMG = engine, Anurodh = request, Bhejo = send).
        /// </summary>
        private IEnumerator RequestAIMove()
        {
            // Small delay for UX (so AI feels like it's "thinking")
            yield return new WaitForSeconds(0.3f);

            var moveCoord = gameManager.MoveCoord;
            int depth = GetDepthForDifficulty(gameManager.AIDifficulty);

            // Try opening book first
            string aiMove = gameManager.OpeningBook.GetOpeningMove(
                moveCoord.CurrentPositionFEN,
                moveCoord.GetMoveCount());

            // If no opening move, search
            if (string.IsNullOrEmpty(aiMove))
            {
                // Run search on a background thread would be ideal;
                // for now, run synchronously (engine is fast enough for depth 3-4)
                aiMove = gameManager.Engine.GetBestMove(
                    moveCoord.CurrentPositionFEN,
                    moveCoord.GetLastMove() ?? "",
                    depth,
                    false);
            }

            if (!string.IsNullOrEmpty(aiMove))
            {
                ExecuteMove(aiMove);
            }
        }

        private int GetDepthForDifficulty(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => 2,
                Difficulty.Medium => 3,
                Difficulty.Hard => 4,
                Difficulty.Expert => 5,
                _ => 3
            };
        }

        /// <summary>
        /// Undo the last move (limited to MAX_UNDO_ALLOWED).
        /// </summary>
        public bool UndoLastMove()
        {
            if (undoDoneCounter >= MAX_UNDO_ALLOWED)
                return false;

            if (gameManager.MoveCoord.GetMoveCount() == 0)
                return false;

            // For vs CPU, undo 2 moves (player + AI); for vs human, undo 1
            int movesToUndo = gameManager.GameMode == GameMode.VsCPU ? 2 : 1;
            for (int i = 0; i < movesToUndo; i++)
            {
                if (gameManager.MoveCoord.GetMoveCount() == 0) break;
                gameManager.Engine.UnmakeMove(Move.ParseCAN(gameManager.MoveCoord.GetLastMove()));
                // Remove last move from list
                var moves = gameManager.MoveCoord.CurrentMovesList.Split(';');
                if (moves.Length > 1)
                    gameManager.MoveCoord.CurrentMovesList = string.Join(";", moves, 0, moves.Length - 1);
                else
                    gameManager.MoveCoord.CurrentMovesList = "";
            }

            undoDoneCounter++;
            boardController.PositionToBoard(animate: false);
            DetermineCurTurn();
            return true;
        }

        /// <summary>
        /// Pause the game.
        /// </summary>
        public void PauseGame()
        {
            gameManager.SetPaused(true);
            uiController.ShowScreen(GamePanel.Pause);
        }

        /// <summary>
        /// Resume the game.
        /// </summary>
        public void ResumeGame()
        {
            gameManager.SetPaused(false);
            uiController.ShowScreen(GamePanel.InGame);
        }

        /// <summary>
        /// Quit to main menu.
        /// Original: OnQuitMainMenu.
        /// </summary>
        public void QuitToMainMenu()
        {
            gameManager.ResetGameState();
            boardController.DestroyAllPieces();
            uiController.ShowScreen(GamePanel.MainMenu);
        }
    }
}
