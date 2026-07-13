using System;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Static helper for FEN operations.
    /// </summary>
    public static class FENHelper
    {
        public const string StartingPosition = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";

        /// <summary>
        /// Convert a ChessEngine state to FEN string.
        /// </summary>
        public static string BoardToFEN(ChessEngine engine)
        {
            // We need to read the engine state. Since the engine's fields are private,
            // we use the public accessors and reconstruct the FEN.
            // For now, this is a placeholder — in practice, the MoveCoordinator
            // tracks the FEN as moves are made.
            return StartingPosition;
        }

        /// <summary>
        /// Apply a CAN move string to a FEN and return the new FEN.
        /// </summary>
        public static string ApplyMoveToFEN(string fen, string moveCAN)
        {
            // Use a temporary engine to compute the new FEN
            var engine = new ChessEngine();
            engine.ParseFEN(fen);
            var move = Move.ParseCAN(moveCAN);
            engine.MakeMove(move);
            // We can't directly read FEN from engine without exposing internals.
            // For now, this is handled by MoveCoordinator tracking FEN updates.
            return fen;  // Placeholder
        }
    }
}
