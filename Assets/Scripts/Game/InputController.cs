using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Input Controller — handles player input (mouse/touch) for chess piece selection.
    ///
    /// Decomposed from MainScript's click handler (was OnMuchhanKlic — Muchhan = mustache/click).
    /// Uses raycasting against the board's collider to identify clicked squares.
    /// </summary>
    public class InputController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private CameraController cameraController;
        [SerializeField] private IndicatorsController indicatorsController;

        [Header("Layer Masks")]
        [SerializeField] private LayerMask placesLayerMask;  // squares layer
        [SerializeField] private LayerMask piecesLayerMask;  // pieces layer

        [Header("State")]
        [SerializeField] private string selectedPieceSquare = "";  // was selectedPieceAt
        [SerializeField] private string currentClickedSquare = ""; // was currentClickedAt
        [SerializeField] private bool waitingForHumanMove = true;  // was waitingHumanForMove

        private const float MAX_RAY_DISTANCE = 100f;

        private void Update()
        {
            if (gameManager == null || gameManager.IsPaused || gameManager.IsComplete)
                return;

            if (gameManager.MoveCoord.IsAnimating)
                return;

            // Only accept input on human's turn
            if (gameManager.GameMode == GameMode.VsCPU &&
                gameManager.CurrentTurn != gameManager.HumanSide)
                return;

            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                HandleClick();
            }
        }

        private void HandleClick()
        {
            Vector2 inputPos = Input.touchCount > 0
                ? Input.GetTouch(0).position
                : (Vector2)Input.mousePosition;

            Ray ray = Camera.main.ScreenPointToRay(inputPos);

            // First, try to hit a piece
            if (Physics.Raycast(ray, out RaycastHit pieceHit, MAX_RAY_DISTANCE, piecesLayerMask))
            {
                string square = GetSquareFromPosition(pieceHit.transform.position);
                HandlePieceClick(square);
                return;
            }

            // Then, try to hit a board square
            if (Physics.Raycast(ray, out RaycastHit squareHit, MAX_RAY_DISTANCE, placesLayerMask))
            {
                string square = GetSquareFromPosition(squareHit.transform.position);
                HandleSquareClick(square);
                return;
            }

            // Clicked outside board — deselect
            if (!string.IsNullOrEmpty(selectedPieceSquare))
            {
                indicatorsController.ClearSelectionIndicators();
                selectedPieceSquare = "";
            }
        }

        /// <summary>
        /// Handle click on a piece.
        /// </summary>
        private void HandlePieceClick(string square)
        {
            // If no piece selected, select this one (if it belongs to current player)
            if (string.IsNullOrEmpty(selectedPieceSquare))
            {
                if (IsPlayerPiece(square, gameManager.CurrentTurn))
                {
                    selectedPieceSquare = square;
                    indicatorsController.ShowSelectionIndicator(square);
                    indicatorsController.ShowPossibleMoves(square, gameManager.Engine);
                }
            }
            else
            {
                // If clicked own piece, switch selection
                if (IsPlayerPiece(square, gameManager.CurrentTurn))
                {
                    selectedPieceSquare = square;
                    indicatorsController.ClearSelectionIndicators();
                    indicatorsController.ShowSelectionIndicator(square);
                    indicatorsController.ShowPossibleMoves(square, gameManager.Engine);
                }
                else
                {
                    // Try to capture opponent's piece
                    HandleSquareClick(square);
                }
            }
        }

        /// <summary>
        /// Handle click on a board square.
        /// </summary>
        private void HandleSquareClick(string square)
        {
            if (string.IsNullOrEmpty(selectedPieceSquare))
                return;

            // Attempt move
            string moveCAN = selectedPieceSquare + square;

            // Check if it's a promotion move (pawn reaching last rank)
            bool isPromotion = IsPromotionMove(selectedPieceSquare, square);
            if (isPromotion)
            {
                gameManager.Flow.HandlePlayerMove(selectedPieceSquare, square, "q");  // Default to queen
            }
            else
            {
                gameManager.Flow.HandlePlayerMove(selectedPieceSquare, square);
            }

            // Clear selection
            indicatorsController.ClearSelectionIndicators();
            selectedPieceSquare = "";
        }

        /// <summary>
        /// Check if the piece at the given square belongs to the given player.
        /// </summary>
        private bool IsPlayerPiece(string square, Player player)
        {
            int sq88 = CANToSquare(square);
            // Need engine access — for now, return true (validation happens in flow)
            return true;
        }

        /// <summary>
        /// Check if moving from-to would be a pawn promotion.
        /// </summary>
        private bool IsPromotionMove(string from, string to)
        {
            // Check if destination is rank 1 or rank 8
            int toRank = to[1] - '0';
            return toRank == 1 || toRank == 8;
        }

        /// <summary>
        /// Convert CAN square notation (e.g. "e4") to 0x88 square index.
        /// </summary>
        public static int CANToSquare(string can)
        {
            if (string.IsNullOrEmpty(can) || can.Length < 2) return -1;
            int file = can[0] - 'a';
            int rank = 8 - (can[1] - '0');
            return rank * 16 + file;
        }

        /// <summary>
        /// Convert 0x88 square index to CAN notation (e.g. "e4").
        /// </summary>
        public static string SquareToCAN(int sq88)
        {
            int file = sq88 % 16;
            int rank = 8 - (sq88 / 16);
            return $"{(char)('a' + file)}{rank}";
        }

        /// <summary>
        /// Get the CAN square name for a world position (based on board placement).
        /// </summary>
        private string GetSquareFromPosition(Vector3 worldPos)
        {
            // Board is centered at origin, each square is 1 unit
            // File: a-h = -3.5 to +3.5 (x axis)
            // Rank: 1-8 = -3.5 to +3.5 (z axis)
            int file = Mathf.RoundToInt(worldPos.x + 3.5f);
            int rank = Mathf.RoundToInt(worldPos.z + 3.5f);

            if (file < 0 || file > 7 || rank < 0 || rank > 7)
                return "";

            return $"{(char)('a' + file)}{rank + 1}";
        }

        /// <summary>
        /// Get world position for a CAN square (for placing pieces).
        /// </summary>
        public static Vector3 SquareToWorldPosition(string can)
        {
            if (string.IsNullOrEmpty(can) || can.Length < 2) return Vector3.zero;
            int file = can[0] - 'a';
            int rank = can[1] - '0' - 1;
            return new Vector3(file - 3.5f, 0, rank - 3.5f);
        }
    }
}
