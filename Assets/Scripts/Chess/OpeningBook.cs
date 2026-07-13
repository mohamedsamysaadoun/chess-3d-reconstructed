using System;
using System.Collections.Generic;

namespace EivaaChess.Game
{
    /// <summary>
    /// Opening book. Original name: KhaataKhol (Khaata = account/record, Khol = open).
    /// Original method: SuruBatao(int h) → GetOpeningMove(int moveNumber).
    ///
    /// The original opening book data was stored XOR-encoded in chess_engine_data.json
    /// and we could not decode it. This implementation uses a curated opening
    /// repertoire of common chess openings.
    /// </summary>
    public class OpeningBook
    {
        private readonly Random random;
        private readonly Dictionary<string, List<string>> book;

        public OpeningBook()
        {
            random = new Random();
            book = new Dictionary<string, List<string>>();
            BuildOpeningRepertoire();
        }

        /// <summary>
        /// Get an opening move for the current position.
        /// Returns null if no opening move is available.
        /// Original: SuruBatao(int h) returned a short (-1 = no move).
        /// </summary>
        public string GetOpeningMove(string fen, int moveNumber)
        {
            // Only use opening book for the first 10 moves (20 plies)
            if (moveNumber > 10)
                return null;

            // Normalize FEN (remove halfmove clock + fullmove number for lookup)
            string key = NormalizeFEN(fen);
            if (!book.TryGetValue(key, out var moves) || moves.Count == 0)
                return null;

            // Pick a random move from the available ones
            return moves[random.Next(moves.Count)];
        }

        /// <summary>
        /// Normalize FEN to a lookup key (first 4 fields only).
        /// </summary>
        private static string NormalizeFEN(string fen)
        {
            if (string.IsNullOrEmpty(fen)) return "";
            var parts = fen.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 4) return fen;
            return $"{parts[0]} {parts[1]} {parts[2]} {parts[3]}";
        }

        /// <summary>
        /// Build a curated opening repertoire covering the most popular chess openings.
        /// Each FEN key maps to a list of candidate moves (CAN notation).
        /// </summary>
        private void BuildOpeningRepertoire()
        {
            // Starting position
            Add("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq -", new[]
            {
                "e2e4", "d2d4", "g1f3", "c2c4", "e2e3", "d2d3", "g1f3", "b1c3"
            });

            // After 1.e4
            Add("rnbqkbnr/pppppppp/8/8/4P3/8/PPPP1PPP/RNBQKBNR b KQkq e3", new[]
            {
                "c7c5", "e7e5", "e7e6", "c7c6", "d7d5", "d7d6", "g8f6", "b8c6"
            });

            // After 1.d4
            Add("rnbqkbnr/pppppppp/8/8/3P4/8/PPP1PPPP/RNBQKBNR b KQkq d3", new[]
            {
                "d7d5", "g8f6", "e7e6", "c7c5", "f7f5", "b8c6", "g7g6"
            });

            // After 1.Nf3
            Add("rnbqkbnr/pppppppp/8/8/8/5N2/PPPPPPPP/RNBQKB1R b KQkq -", new[]
            {
                "d7d5", "g8f6", "c7c5", "e7e6", "d7d6"
            });

            // After 1.c4
            Add("rnbqkbnr/pppppppp/8/8/2P5/8/PP1PPPPP/RNBQKBNR b KQkq c3", new[]
            {
                "e7e5", "c7c5", "e7e6", "g8f6", "d7d5"
            });

            // After 1.e4 e5
            Add("rnbqkbnr/pppp1ppp/8/4p3/4P3/8/PPPP1PPP/RNBQKBNR w KQkq e6", new[]
            {
                "g1f3", "f1c4", "b1c3", "d2d4", "f1b5"
            });

            // After 1.e4 c5 (Sicilian)
            Add("rnbqkbnr/pp1ppppp/8/2p5/4P3/8/PPPP1PPP/RNBQKBNR w KQkq c6", new[]
            {
                "g1f3", "b1c3", "f1c4", "d2d4", "c2c3"
            });

            // After 1.e4 e6 (French)
            Add("rnbqkbnr/pppp1ppp/8/4p3/4P3/8/PPPP1PPP/RNBQKBNR w KQkq -", new[]
            {
                "d2d4", "g1f3", "b1d3", "c2c3"
            });

            // After 1.e4 c6 (Caro-Kann)
            Add("rnbqkbnr/pp1ppppp/8/2p5/4P3/8/PPPP1PPP/RNBQKBNR w KQkq -", new[]
            {
                "d2d4", "c2c4", "g1f3"
            });

            // After 1.d4 d5
            Add("rnbqkbnr/ppp1pppp/8/3p4/3P4/8/PPP1PPPP/RNBQKBNR w KQkq d6", new[]
            {
                "c2c4", "g1f3", "b1c3", "c1f4", "c1g5"
            });

            // After 1.d4 Nf6
            Add("rnbqkb1r/pppppppp/5n2/8/3P4/8/PPP1PPPP/RNBQKBNR w KQkq -", new[]
            {
                "c2c4", "g1f3", "g2g3", "c1f4"
            });

            // After 1.Nf3 Nf6
            Add("rnbqkb1r/pppppppp/5n2/8/8/5N2/PPPPPPPP/RNBQKB1R w KQkq -", new[]
            {
                "g2g3", "c2c4", "d2d4", "e2e3", "b1c3"
            });

            // Ruy Lopez: 1.e4 e5 2.Nf3 Nc6
            Add("r1bqkbnr/pppp1ppp/2n5/4p3/4P3/5N2/PPPP1PPP/RNBQKB1R w KQkq -", new[]
            {
                "f1b5", "b1c3", "d2d4", "f1c4"
            });

            // Italian Game: 1.e4 e5 2.Nf3 Nc6 3.Bc4
            Add("r1bqkbnr/pppp1ppp/2n5/4p3/2B1P3/5N2/PPPP1PPP/RNBQK2R b KQkq -", new[]
            {
                "f8c5", "g8f6", "d7d6", "b7b6"
            });

            // After 1.e4 e5 2.Nf3 Nc6 3.Bb5 (Ruy Lopez main)
            Add("r1bqk1nr/pppp1ppp/2n5/1b2p3/4P3/5N2/PPPP1PPP/RNBQKB1R w KQkq -", new[]
            {
                "b1c3", "a2a3", "d2d4", "f1e2", "c2c3"
            });
        }

        private void Add(string fenKey, string[] moves)
        {
            book[fenKey] = new List<string>(moves);
        }
    }
}
