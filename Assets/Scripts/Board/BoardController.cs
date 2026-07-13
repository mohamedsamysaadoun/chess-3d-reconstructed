using System.Collections.Generic;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Board Controller — manages 3D chess piece GameObjects on the board.
    ///
    /// Decomposed from MainScript's board-related methods:
    /// - CreatePiece, PositionToBoard, DestroyAllPieces
    /// - CreateOutPiece, PositionToOutBoard (captured pieces)
    /// - piecePrefabsArray, piecePrefabsNames management
    /// </summary>
    public class BoardController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform piecesParent;        // was piecesParentTrans
        [SerializeField] private Transform piecesOutParent;     // was piecesOutParentTrans
        [SerializeField] private Transform boardPlacesParent;   // was boardPlacesParentTrans

        [Header("Piece Prefabs (3 sets: Wood, Marble, ...)")]
        [SerializeField] private GameObject[][] piecePrefabsArray;  // [setIdx, pieceType]
        [SerializeField] private string[] piecePrefabsNames = {
            "pawn", "knight", "bishop", "rook", "queen", "king"
        };

        [Header("Captured Pieces Display")]
        [SerializeField] private Vector3[] moveOutPlacesW;  // was moveOutPlacesWArray
        [SerializeField] private Vector3[] moveOutPlacesB;  // was moveOutPlacesBArray

        // Active pieces on the board: square → GameObject
        private Dictionary<string, GameObject> activePieces = new Dictionary<string, GameObject>();

        // Captured pieces (for display)
        private List<GameObject> capturedWhitePieces = new List<GameObject>();
        private List<GameObject> capturedBlackPieces = new List<GameObject>();

        [Header("Y positions for pieces on board")]
        [SerializeField] private float[] piecesYPos = { 0f, 0.5f };  // [empty, occupied]

        /// <summary>
        /// Position all pieces on the board based on current FEN.
        /// Original: PositionToBoard(bool s = True) where s=animate.
        /// </summary>
        public void PositionToBoard(bool animate = true)
        {
            DestroyAllPieces();
            // Parse FEN and create pieces
            // For now, this is a placeholder — full implementation reads FEN and instantiates pieces
            // The FEN is in gameManager.MoveCoord.CurrentPositionFEN
            string fen = gameManager?.MoveCoord?.CurrentPositionFEN ?? FENHelper.StartingPosition;
            CreatePiecesFromFEN(fen);
        }

        /// <summary>
        /// Create all pieces from FEN string.
        /// </summary>
        private void CreatePiecesFromFEN(string fen)
        {
            if (string.IsNullOrEmpty(fen)) return;

            string[] parts = fen.Split(' ');
            if (parts.Length == 0) return;

            int rank = 0, file = 0;
            foreach (char c in parts[0])
            {
                if (c == '/')
                {
                    rank++;
                    file = 0;
                }
                else if (char.IsDigit(c))
                {
                    file += c - '0';
                }
                else
                {
                    string square = $"{(char)('a' + file)}{8 - rank}";
                    CreatePiece(c, square);
                    file++;
                }
            }
        }

        /// <summary>
        /// Create a single piece at a square.
        /// Original: CreatePiece(int t, string a, bool s = False) where t=piece type, a=square, s=shadow.
        /// </summary>
        public void CreatePiece(char fenChar, string square)
        {
            int pieceType = char.ToLower(fenChar) switch
            {
                'p' => 1,  // pawn
                'n' => 2,  // knight
                'b' => 3,  // bishop
                'r' => 4,  // rook
                'q' => 5,  // queen
                'k' => 6,  // king
                _ => 0
            };

            if (pieceType == 0) return;

            int setIdx = 0;  // Default to set 0 (Wood)
            if (piecePrefabsArray == null || piecePrefabsArray.Length == 0) return;
            if (piecePrefabsArray[setIdx] == null || piecePrefabsArray[setIdx].Length < pieceType) return;

            GameObject prefab = piecePrefabsArray[setIdx][pieceType - 1];
            if (prefab == null) return;

            Vector3 pos = InputController.SquareToWorldPosition(square);
            pos.y = piecesYPos[1];
            GameObject piece = Instantiate(prefab, pos, Quaternion.identity, piecesParent);
            piece.name = $"{fenChar}_{square}";

            // Set material color based on case (uppercase = white)
            bool isWhite = char.IsUpper(fenChar);
            // Material assignment would happen here based on the piece set

            activePieces[square] = piece;
        }

        /// <summary>
        /// Destroy all pieces on the board.
        /// Original: DestroyAllPieces.
        /// </summary>
        public void DestroyAllPieces()
        {
            foreach (var kvp in activePieces)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value);
            }
            activePieces.Clear();
        }

        /// <summary>
        /// Move a piece from one square to another (called by AnimationController).
        /// </summary>
        public void MovePiece(string fromSquare, string toSquare)
        {
            if (!activePieces.ContainsKey(fromSquare)) return;

            GameObject piece = activePieces[fromSquare];
            activePieces.Remove(fromSquare);

            // If there's a piece at the destination (capture), remove it
            if (activePieces.ContainsKey(toSquare))
            {
                GameObject captured = activePieces[toSquare];
                MoveToCapturedPile(captured);
                activePieces.Remove(toSquare);
            }

            activePieces[toSquare] = piece;
        }

        /// <summary>
        /// Move a captured piece to the captured pile display.
        /// Original: CreateOutPiece (was for displaying captured pieces).
        /// </summary>
        private void MoveToCapturedPile(GameObject piece)
        {
            // Position captured pieces in a row beside the board
            Vector3 pilePos = piecesOutParent != null
                ? piecesOutParent.position + new Vector3(capturedWhitePieces.Count * 0.5f, 0, 0)
                : new Vector3(5, 0, 0);
            piece.transform.position = pilePos;
            piece.transform.SetParent(piecesOutParent);

            capturedWhitePieces.Add(piece);
        }

        /// <summary>
        /// Get the GameObject for a piece at a given square.
        /// </summary>
        public GameObject GetPieceAtSquare(string square)
        {
            return activePieces.TryGetValue(square, out var piece) ? piece : null;
        }

        /// <summary>
        /// Get the Transform for a piece at a given square.
        /// </summary>
        public Transform GetPieceTransformAtSquare(string square)
        {
            var piece = GetPieceAtSquare(square);
            return piece != null ? piece.transform : null;
        }

        /// <summary>
        /// Number of pieces currently on the board.
        /// </summary>
        public int ActivePieceCount => activePieces.Count;
    }

    /// <summary>
    /// Factory for creating chess piece prefabs at runtime.
    /// </summary>
    public static class PieceFactory
    {
        public static readonly string[] PieceNames = { "Pawn", "Knight", "Bishop", "Rook", "Queen", "King" };

        public static int GetPieceType(char fenChar)
        {
            return char.ToLower(fenChar) switch
            {
                'p' => 1,
                'n' => 2,
                'b' => 3,
                'r' => 4,
                'q' => 5,
                'k' => 6,
                _ => 0
            };
        }

        public static char GetFENChar(int pieceType, bool isWhite)
        {
            char c = pieceType switch
            {
                1 => 'p',
                2 => 'n',
                3 => 'b',
                4 => 'r',
                5 => 'q',
                6 => 'k',
                _ => '?'
            };
            return isWhite ? char.ToUpper(c) : c;
        }
    }
}
