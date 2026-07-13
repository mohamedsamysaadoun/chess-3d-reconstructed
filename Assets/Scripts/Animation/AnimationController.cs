using System;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Animation Controller — animates piece movements on the board.
    ///
    /// Decomposed from MainScript's animation-related methods:
    /// - StartPieceMovement, GutiChalneKaEtadpu (animate piece movement)
    /// - moveAnim* fields (moveAnimValue, moveAnimTimer)
    /// - OnGutiChalneKaKhatm (called when animation completes)
    /// </summary>
    public class AnimationController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private BoardController boardController;

        [Header("Animation Settings")]
        [SerializeField] private float defaultMoveSpeed = 8f;  // squares per second
        [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private float captureScaleEffect = 0.3f;
        [SerializeField] private float promotionScaleEffect = 0.5f;

        [Header("State")]
        [SerializeField] private bool isAnimating = false;
        [SerializeField] private float moveAnimValue = 0f;
        [SerializeField] private float moveAnimTimer = 0f;

        private GameObject movingPiece;
        private Vector3 moveFromPos;
        private Vector3 moveToPos;
        private Action<Move> onCompleteCallback;
        private Move currentMove;

        private void Update()
        {
            if (!isAnimating || movingPiece == null) return;

            moveAnimTimer += Time.deltaTime * defaultMoveSpeed;
            moveAnimValue = Mathf.Clamp01(moveAnimTimer);

            float curved = moveCurve.Evaluate(moveAnimValue);
            Vector3 newPos = Vector3.Lerp(moveFromPos, moveToPos, curved);
            // Add slight arc for visual appeal
            float arc = Mathf.Sin(moveAnimValue * Mathf.PI) * 0.3f;
            newPos.y += arc;

            if (movingPiece != null)
                movingPiece.transform.position = newPos;

            if (moveAnimValue >= 1f)
            {
                isAnimating = false;
                moveAnimValue = 0f;
                moveAnimTimer = 0f;

                // Update board state
                boardController.MovePiece(
                    InputController.SquareToCAN(currentMove.fromSquare),
                    InputController.SquareToCAN(currentMove.toSquare));

                onCompleteCallback?.Invoke(currentMove);
            }
        }

        /// <summary>
        /// Start animating a piece movement.
        /// Original: StartPieceMovement.
        /// </summary>
        public void StartPieceMovement(Move move, Action<Move> onComplete)
        {
            currentMove = move;
            onCompleteCallback = onComplete;
            isAnimating = true;
            moveAnimValue = 0f;
            moveAnimTimer = 0f;

            string fromCAN = InputController.SquareToCAN(move.fromSquare);
            string toCAN = InputController.SquareToCAN(move.toSquare);

            movingPiece = boardController.GetPieceAtSquare(fromCAN);
            if (movingPiece == null)
            {
                // Piece not found — skip animation
                isAnimating = false;
                onComplete?.Invoke(move);
                return;
            }

            moveFromPos = movingPiece.transform.position;
            moveToPos = InputController.SquareToWorldPosition(toCAN);
            moveToPos.y = moveFromPos.y;

            // Handle capture animation
            if (move.IsCapture)
            {
                GameObject capturedPiece = boardController.GetPieceAtSquare(toCAN);
                if (capturedPiece != null)
                {
                    // Scale down captured piece
                    StartCoroutine(ScaleOutAndDestroy(capturedPiece));
                }
            }
        }

        private System.Collections.IEnumerator ScaleOutAndDestroy(GameObject obj)
        {
            if (obj == null) yield break;

            Vector3 startScale = obj.transform.localScale;
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                float s = Mathf.Lerp(1f, 0f, t / 0.3f);
                if (obj != null)
                    obj.transform.localScale = startScale * s;
                yield return null;
            }

            if (obj != null)
                Destroy(obj);
        }

        /// <summary>
        /// Animate a promotion (pawn transforms into queen/rook/bishop/knight).
        /// </summary>
        public void AnimatePromotion(string square, int newPieceType, Action onComplete = null)
        {
            GameObject piece = boardController.GetPieceAtSquare(square);
            if (piece == null)
            {
                onComplete?.Invoke();
                return;
            }

            StartCoroutine(PromotionCoroutine(piece, newPieceType, onComplete));
        }

        private System.Collections.IEnumerator PromotionCoroutine(GameObject piece, int newPieceType, Action onComplete)
        {
            // Scale up effect
            Vector3 originalScale = piece.transform.localScale;
            float t = 0f;
            while (t < 0.4f)
            {
                t += Time.deltaTime;
                float s = 1f + Mathf.Sin(t * 10f) * 0.2f;
                if (piece != null)
                    piece.transform.localScale = originalScale * s;
                yield return null;
            }

            if (piece != null)
                piece.transform.localScale = originalScale;

            // Swap prefab/mesh here in a real implementation
            // For now, just call complete

            onComplete?.Invoke();
        }

        /// <summary>
        /// Is an animation currently in progress?
        /// </summary>
        public bool IsAnimating => isAnimating;
    }
}
