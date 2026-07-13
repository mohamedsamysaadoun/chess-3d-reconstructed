using System;

namespace EivaaChess.Game
{
    /// <summary>
    /// Represents a single chess move. Matches the original IL2CPP struct layout
    /// (4 bytes: from, to, promote, bits) for binary compatibility.
    ///
    /// Original obfuscated name: SechChal (Sech = search, Chal = move in Hindi).
    /// </summary>
    [Serializable]
    public struct Move
    {
        // 0x88 board square (0-127, with off-board squares having bit 0x88 set)
        public byte fromSquare;
        public byte toSquare;
        public byte promotionPiece;  // 0=none, 2=knight, 3=bishop, 4=rook, 5=queen
        public byte moveFlags;

        // Move flag bits
        public const byte FLAG_CAPTURE = 0x01;
        public const byte FLAG_CASTLE = 0x02;
        public const byte FLAG_EN_PASSANT = 0x04;
        public const byte FLAG_PROMOTION = 0x08;
        public const byte FLAG_DOUBLE_PAWN = 0x10;

        public static Move Empty => new Move();

        public bool IsCapture => (moveFlags & FLAG_CAPTURE) != 0;
        public bool IsCastle => (moveFlags & FLAG_CASTLE) != 0;
        public bool IsEnPassant => (moveFlags & FLAG_EN_PASSANT) != 0;
        public bool IsPromotion => (moveFlags & FLAG_PROMOTION) != 0;
        public bool IsDoublePawnPush => (moveFlags & FLAG_DOUBLE_PAWN) != 0;

        public static bool operator ==(Move m1, Move m2) =>
            m1.fromSquare == m2.fromSquare &&
            m1.toSquare == m2.toSquare &&
            m1.promotionPiece == m2.promotionPiece;

        public static bool operator !=(Move m1, Move m2) => !(m1 == m2);

        public override bool Equals(object obj) => obj is Move m && this == m;

        public override int GetHashCode() =>
            fromSquare | (toSquare << 6) | (promotionPiece << 12);

        /// <summary>
        /// Parse CAN (Coordinate Algebraic Notation) string.
        /// Example: "e2e4", "e7e8q" (with promotion).
        ///
        /// Note: original method was ParseRegularCAN in dump.cs (RVA 0xEE4CD4).
        /// </summary>
        public static Move ParseCAN(string can)
        {
            if (string.IsNullOrEmpty(can) || can.Length < 4)
                return Empty;

            var move = new Move();
            // FEN rank 8 is our rank 0 (top of board in 0x88 representation)
            move.fromSquare = (byte)((8 - (can[1] - '0')) * 16 + (can[0] - 'a'));
            move.toSquare = (byte)((8 - (can[3] - '0')) * 16 + (can[2] - 'a'));

            if (can.Length >= 5)
            {
                move.promotionPiece = can[4] switch
                {
                    'q' => 5,
                    'r' => 4,
                    'b' => 3,
                    'n' => 2,
                    _ => (byte)0
                };
                move.moveFlags |= FLAG_PROMOTION;
            }
            return move;
        }

        /// <summary>
        /// Convert move to CAN string.
        /// Original method: Move.ToString() (RVA 0xEE4BB8).
        /// </summary>
        public override string ToString()
        {
            int fromFile = fromSquare % 16;
            int fromRank = 8 - (fromSquare / 16);
            int toFile = toSquare % 16;
            int toRank = 8 - (toSquare / 16);

            string result = $"{(char)('a' + fromFile)}{fromRank}{(char)('a' + toFile)}{toRank}";

            if (promotionPiece != 0)
            {
                result += promotionPiece switch
                {
                    5 => 'q',
                    4 => 'r',
                    3 => 'b',
                    2 => 'n',
                    _ => '?'
                };
            }
            return result;
        }

        /// <summary>
        /// Helper to construct a Move from components.
        /// </summary>
        public static Move Create(int from, int to, byte flags, int promo = 0) => new Move
        {
            fromSquare = (byte)from,
            toSquare = (byte)to,
            moveFlags = flags,
            promotionPiece = (byte)promo
        };
    }

    /// <summary>
    /// Move + score for move sorting. Original: KeemtiChal (Keemti = valuable in Hindi).
    /// </summary>
    [Serializable]
    public struct ScoredMove
    {
        public Move move;
        public int score;  // was 's' field
    }

    /// <summary>
    /// Stored on the history stack for UnmakeMove. Original struct layout matches
    /// IL2CPP HistoryMove (TypeDefIndex 6235).
    /// </summary>
    [Serializable]
    public struct HistoryMove
    {
        public Move move;
        public int capture;           // captured piece type
        public int castlingRights;    // castling rights before move
        public int enPassantSquare;   // ep square before move
        public int fiftyMoveRule;     // 50-move counter before move
        // Extended fields (added for clean en passant unmake)
        public int capturedColor;
        public int epCapturedSquare;
        public int epCapturedPiece;
        public int epCapturedColor;
    }
}
