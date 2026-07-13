using System;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Move Coordinator — bridge between ChessEngine (pure logic) and Unity rendering.
    ///
    /// Original name: EnSonchalok (Marathi: "current move handler").
    /// This class is responsible for:
    /// - Tracking current FEN position
    /// - Tracking move history (CAN strings)
    /// - Managing animation state (isAnimating)
    /// - Tracking check status
    /// - Coordinating queued moves (for AI vs player sequencing)
    /// </summary>
    [Serializable]
    public class MoveCoordinator
    {
        // Position state
        [SerializeField] private string currentPositionFEN = "";
        [SerializeField] private string currentMovesList = "";
        [SerializeField] private string startingFEN = "";

        // Animation state
        public bool IsAnimating { get; set; }        // was chalatAahe
        public Player CurrentMovingSide { get; set; } // was curMovingSide
        public string QueuedMoves { get; set; }       // was movesToDo (semicolon-separated CAN strings)

        // Check state
        public string InCheckFromSquare { get; set; } // was inCheckFromPlace
        private string possibleCheckFromPlace;

        // Promotion state
        public string PromotionPiece { get; set; }    // was promoteToWhat
        private string bcPmtCtl;

        // En passant tracking
        private int enPassantMovedPawn;

        /// <summary>
        /// Current position in FEN notation.
        /// Original: curPositionList (was a property with backing field).
        /// </summary>
        public string CurrentPositionFEN
        {
            get => currentPositionFEN;
            set => currentPositionFEN = value;
        }

        /// <summary>
        /// Semicolon-separated list of moves played (CAN notation).
        /// Original: curMovesList.
        /// </summary>
        public string CurrentMovesList
        {
            get => currentMovesList;
            set => currentMovesList = value;
        }

        /// <summary>
        /// Starting FEN (for new game).
        /// Original: suruPHAN (Suru = start, PHAN = FEN rearranged).
        /// </summary>
        public string StartingFEN
        {
            get => startingFEN;
            set => startingFEN = value;
        }

        public MoveCoordinator()
        {
            IsAnimating = false;
            CurrentMovingSide = Player.White;
            QueuedMoves = "";
            InCheckFromSquare = "";
            PromotionPiece = "";
        }

        /// <summary>
        /// Initialize for a new game with the given starting FEN.
        /// </summary>
        public void Init(string fen)
        {
            StartingFEN = fen;
            CurrentPositionFEN = fen;
            CurrentMovesList = "";
            IsAnimating = false;
            CurrentMovingSide = Player.White;
            QueuedMoves = "";
            InCheckFromSquare = "";
            PromotionPiece = "";
        }

        /// <summary>
        /// Append a move to the move list.
        /// </summary>
        public void AppendMove(string moveCAN)
        {
            if (string.IsNullOrEmpty(CurrentMovesList))
                CurrentMovesList = moveCAN;
            else
                CurrentMovesList += ";" + moveCAN;
        }

        /// <summary>
        /// Get the last move played (CAN string), or null if none.
        /// </summary>
        public string GetLastMove()
        {
            if (string.IsNullOrEmpty(CurrentMovesList))
                return null;

            var moves = CurrentMovesList.Split(';');
            return moves.Length > 0 ? moves[moves.Length - 1] : null;
        }

        /// <summary>
        /// Get the total number of moves played.
        /// </summary>
        public int GetMoveCount()
        {
            if (string.IsNullOrEmpty(CurrentMovesList))
                return 0;
            return CurrentMovesList.Split(';').Length;
        }

        /// <summary>
        /// Switch the current moving side.
        /// </summary>
        public void SwitchSide()
        {
            CurrentMovingSide = CurrentMovingSide == Player.White ? Player.Black : Player.White;
        }

        /// <summary>
        /// Reset to starting position.
        /// </summary>
        public void Reset()
        {
            CurrentPositionFEN = StartingFEN;
            CurrentMovesList = "";
            IsAnimating = false;
            CurrentMovingSide = Player.White;
            QueuedMoves = "";
            InCheckFromSquare = "";
            PromotionPiece = "";
        }
    }
}
