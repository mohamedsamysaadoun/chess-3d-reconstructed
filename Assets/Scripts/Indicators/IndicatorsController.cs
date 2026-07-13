using System.Collections.Generic;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Indicators Controller — manages move/check/danger indicators on the board.
    ///
    /// Decomposed from MainScript's indicator-related methods:
    /// - BanaoRotacindi (ROTACIDNI = "Indicator" spelled backwards; Banao = make)
    /// - DestroyAllIndicators, DestroyDangerIndicators
    /// - ShowPossibleDanger, CreateDangerIndicator
    /// - ShowCheckIndicator, ShowCustomCheckIndic, HideCheckIndicator
    /// - ShowCheckIndIfInCheck
    ///
    /// Indicator types:
    /// - Red: capture / danger
    /// - Green: possible move destination
    /// - Blue: selected piece
    /// - Danger: king in danger
    /// </summary>
    public class IndicatorsController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private Transform indicatorParent;          // was indicatorMoveParentTrans
        [SerializeField] private Transform dangerIndicatorParent;    // was indicatorDangerParentTrans

        [Header("Indicator Prefabs")]
        [SerializeField] private GameObject blueIndicatorPrefab;     // was indicatorBlueObj
        [SerializeField] private GameObject greenIndicatorPrefab;    // was indicatorGreenObj
        [SerializeField] private GameObject redIndicatorPrefab;      // was indicatorRedObj
        [SerializeField] private GameObject dangerIndicatorPrefab;   // was indicatorDangerObj

        [Header("Check Indicator")]
        [SerializeField] private GameObject checkIndicatorParent;     // was IndicatorCheckParentObj
        [SerializeField] private LineRenderer checkLineRenderer;      // was indicatorCheckLineRend
        [SerializeField] private Transform checkRound1;               // was IndicatorCheckRound1
        [SerializeField] private Transform checkRound2;               // was IndicatorCheckRound2

        [Header("Pool Settings")]
        private const int MAX_INDICATORS = 40;  // was T_INDIC
        [SerializeField] private bool indPoolCreated = false;
        [SerializeField] private Transform[] redIndicatorPool;        // was indicRedAray
        [SerializeField] private Transform blueIndicator;             // was indicBlueTr
        [SerializeField] private Transform[] greenIndicatorPool;      // was indicGreenAray
        [SerializeField] private int curRedIndicatorIdx = 0;          // was curLalIndicIdx
        [SerializeField] private int curGreenIndicatorIdx = 0;        // was curHaraIndicIdx

        [Header("Particles")]
        [SerializeField] private UnityEngine.ParticleSystem promotionParticles;  // was promotPrticlSy

        private List<GameObject> activeIndicators = new List<GameObject>();

        /// <summary>
        /// Initialize the indicator pool.
        /// </summary>
        public void InitPool()
        {
            if (indPoolCreated) return;

            redIndicatorPool = new Transform[MAX_INDICATORS];
            greenIndicatorPool = new Transform[MAX_INDICATORS];

            for (int i = 0; i < MAX_INDICATORS; i++)
            {
                if (redIndicatorPrefab != null)
                {
                    var red = Instantiate(redIndicatorPrefab, indicatorParent);
                    red.SetActive(false);
                    redIndicatorPool[i] = red.transform;
                }
                if (greenIndicatorPrefab != null)
                {
                    var green = Instantiate(greenIndicatorPrefab, indicatorParent);
                    green.SetActive(false);
                    greenIndicatorPool[i] = green.transform;
                }
            }

            if (blueIndicatorPrefab != null)
            {
                blueIndicator = Instantiate(blueIndicatorPrefab, indicatorParent).transform;
                blueIndicator.gameObject.SetActive(false);
            }

            indPoolCreated = true;
        }

        /// <summary>
        /// Show a selection indicator (blue) on a square.
        /// </summary>
        public void ShowSelectionIndicator(string square)
        {
            if (!indPoolCreated) InitPool();
            if (blueIndicator == null) return;

            Vector3 pos = InputController.SquareToWorldPosition(square);
            pos.y = 0.05f;  // Just above the board
            blueIndicator.position = pos;
            blueIndicator.gameObject.SetActive(true);
        }

        /// <summary>
        /// Show possible moves for a piece at the given square.
        /// </summary>
        public void ShowPossibleMoves(string square, ChessEngine engine)
        {
            if (!indPoolCreated) InitPool();

            var moves = engine.GenerateLegalMoves();
            int fromSq = InputController.CANToSquare(square);

            curGreenIndicatorIdx = 0;
            curRedIndicatorIdx = 0;

            foreach (var move in moves)
            {
                if (move.fromSquare != fromSq) continue;

                string toSquare = InputController.SquareToCAN(move.toSquare);
                Vector3 pos = InputController.SquareToWorldPosition(toSquare);
                pos.y = 0.05f;

                if (move.IsCapture)
                {
                    // Red indicator for captures
                    if (curRedIndicatorIdx < MAX_INDICATORS && redIndicatorPool[curRedIndicatorIdx] != null)
                    {
                        redIndicatorPool[curRedIndicatorIdx].position = pos;
                        redIndicatorPool[curRedIndicatorIdx].gameObject.SetActive(true);
                        curRedIndicatorIdx++;
                    }
                }
                else
                {
                    // Green indicator for normal moves
                    if (curGreenIndicatorIdx < MAX_INDICATORS && greenIndicatorPool[curGreenIndicatorIdx] != null)
                    {
                        greenIndicatorPool[curGreenIndicatorIdx].position = pos;
                        greenIndicatorPool[curGreenIndicatorIdx].gameObject.SetActive(true);
                        curGreenIndicatorIdx++;
                    }
                }
            }
        }

        /// <summary>
        /// Clear all selection and move indicators.
        /// </summary>
        public void ClearSelectionIndicators()
        {
            if (blueIndicator != null)
                blueIndicator.gameObject.SetActive(false);

            if (redIndicatorPool != null)
                foreach (var t in redIndicatorPool)
                    if (t != null) t.gameObject.SetActive(false);

            if (greenIndicatorPool != null)
                foreach (var t in greenIndicatorPool)
                    if (t != null) t.gameObject.SetActive(false);
        }

        /// <summary>
        /// Show a danger indicator on a square (king in danger).
        /// Original: CreateDangerIndicator.
        /// </summary>
        public void ShowDangerIndicator(string square)
        {
            if (dangerIndicatorPrefab == null || dangerIndicatorParent == null) return;

            Vector3 pos = InputController.SquareToWorldPosition(square);
            pos.y = 0.1f;
            var indicator = Instantiate(dangerIndicatorPrefab, pos, Quaternion.identity, dangerIndicatorParent);
            activeIndicators.Add(indicator);
        }

        /// <summary>
        /// Show check indicator (highlight king in check).
        /// Original: ShowCheckIndicator.
        /// </summary>
        public void ShowCheckIndicator()
        {
            if (checkIndicatorParent != null)
                checkIndicatorParent.SetActive(true);
        }

        /// <summary>
        /// Show custom check indicator between two squares.
        /// Original: ShowCustomCheckIndic(string a, string b).
        /// </summary>
        public void ShowCustomCheckIndicator(string fromSquare, string toSquare)
        {
            if (checkLineRenderer == null) return;

            Vector3 from = InputController.SquareToWorldPosition(fromSquare);
            Vector3 to = InputController.SquareToWorldPosition(toSquare);
            from.y = 0.5f;
            to.y = 0.5f;

            checkLineRenderer.SetPosition(0, from);
            checkLineRenderer.SetPosition(1, to);
            checkLineRenderer.enabled = true;
        }

        /// <summary>
        /// Hide check indicator.
        /// Original: HideCheckIndicator.
        /// </summary>
        public void HideCheckIndicator()
        {
            if (checkIndicatorParent != null)
                checkIndicatorParent.SetActive(false);
            if (checkLineRenderer != null)
                checkLineRenderer.enabled = false;
        }

        /// <summary>
        /// Destroy all indicators (including danger).
        /// Original: DestroyAllIndicators.
        /// </summary>
        public void DestroyAllIndicators()
        {
            ClearSelectionIndicators();
            HideCheckIndicator();

            foreach (var ind in activeIndicators)
            {
                if (ind != null) Destroy(ind);
            }
            activeIndicators.Clear();
        }

        /// <summary>
        /// Destroy only danger indicators.
        /// Original: DestroyDangerIndicators.
        /// </summary>
        public void DestroyDangerIndicators()
        {
            foreach (var ind in activeIndicators)
            {
                if (ind != null) Destroy(ind);
            }
            activeIndicators.Clear();
        }

        /// <summary>
        /// Show possible danger indicators (king in danger from hanging pieces).
        /// Original: ShowPossibleDanger.
        /// </summary>
        public void ShowPossibleDanger()
        {
            // Iterate over all our pieces, check if any are attacked
            // and show a danger indicator on them
            // (Implementation would call engine.IsSquareAttacked for each piece)
        }

        /// <summary>
        /// Play promotion particle effect.
        /// </summary>
        public void PlayPromotionParticles(Vector3 position)
        {
            if (promotionParticles == null) return;
            promotionParticles.transform.position = position;
            promotionParticles.Play();
        }
    }
}
