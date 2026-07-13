using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EivaaChess.Game
{
    /// <summary>
    /// Tutorial Controller — manages the 16 chess tutorials.
    ///
    /// Decomposed from MainScript's tutorial-related methods:
    /// - TutorialInit, OnClickTutorialBtn, OnClickTutSelBtn
    /// - TutStart, SetTutText, OnTutMoveComplete
    /// - FadTutBtnsGrpInv, OnClickTutMainMenuBtn, QuitTOMMFromTut
    /// - OnClickTutNextBtn, OnClickTutAgainBtn, OnClickTutStepsNextBtn
    /// - TutAnimCoro
    ///
    /// Constants from original:
    /// T_TUTORIALS = 16 (number of tutorials)
    /// EN_P_IDX = 15 (en passant tutorial index)
    /// GOOC_IDX = 9 (good opening moves tutorial index)
    /// </summary>
    public class TutorialController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private BoardController boardController;
        [SerializeField] private UIController uiController;
        [SerializeField] private GameFlowController flowController;

        [Header("Constants")]
        public const int TUTORIALS_COUNT = 16;  // was T_TUTORIALS
        public const int EN_PASSANT_IDX = 15;    // was EN_P_IDX
        public const int GOOD_OPENING_IDX = 9;   // was GOOC_IDX

        [Header("State")]
        [SerializeField] private int currentTutorialScreen = 0;  // was curTutorialScreen
        [SerializeField] private bool canClick = false;          // was tutCanClick
        [SerializeField] private bool thisTutorialDone = false;  // was bThisTutDone
        [SerializeField] private int currentMove = 0;            // was tutCurMove
        [SerializeField] private int currentText = 0;            // was tutCurText
        [SerializeField] private string lastDoneClick = "";      // was tutLastDoneClick

        [Header("Tutorial Data")]
        [SerializeField] private string[] tutorialFENArray;       // was tutFenArray
        [SerializeField] private string[][] tutorialMovesArray;   // was tutMovesArr
        [SerializeField] private string[][] tutorialTextsArray;   // was tutTexts

        [Header("UI References")]
        [SerializeField] private GameObject squareToTapIndicator;   // was sqToTapIndicObj
        [SerializeField] private ParticleSystem squareToTapParticles;  // was sqToTapIndicPar
        [SerializeField] private GameObject tutorialTextBox;        // was tutTextBoxObj
        [SerializeField] private RectTransform tutorialTextBoxRect; // was tutTextBoxRectTr
        [SerializeField] private Text tutorialText;                 // was tutTextText
        [SerializeField] private ParticleSystem tutorialCompleteParticles;  // was tutTextCmplPrtclSys
        [SerializeField] private GameObject tutorialNextButton;     // was tutStepsNextBtn
        [SerializeField] private GameObject tutorialScreenButtonsGroup;  // was tutScrnBtnsGroup
        [SerializeField] private GameObject tutorialScreenButtonsNext;   // was tutScrnBtnsNext
        [SerializeField] private GameObject tutorialScreenButtonsMM;     // was tutScrnBtnsMM
        [SerializeField] private GameObject tutorialCompleteObject;      // was tutCompldObj
        [SerializeField] private GameObject[] tutorialSelectButtonsDone; // was tutSelBtnsDon
        [SerializeField] private Coroutine tutorialTextCoroutine;        // was tutTextCoro

        /// <summary>
        /// Initialize the tutorial system.
        /// Original: TutorialInit.
        /// </summary>
        public void TutorialInit()
        {
            // Build tutorial FEN array, moves array, and texts
            BuildTutorialData();
        }

        /// <summary>
        /// Build the tutorial data (FEN positions + move sequences + instructional text).
        /// </summary>
        private void BuildTutorialData()
        {
            tutorialFENArray = new string[TUTORIALS_COUNT];
            tutorialMovesArray = new string[TUTORIALS_COUNT][];
            tutorialTextsArray = new string[TUTORIALS_COUNT][];

            // Tutorial 0: How to move the Pawn
            tutorialFENArray[0] = "4k3/8/8/8/8/8/4P3/4K3 w - - 0 1";
            tutorialMovesArray[0] = new[] { "e2e4", "e7e5", "e4e5" };
            tutorialTextsArray[0] = new[] {
                "Pawns move forward one square, or two on their first move.",
                "Pawns capture diagonally, not straight ahead.",
                "Practice moving your pawn forward!"
            };

            // Tutorial 1: How to move the Knight
            tutorialFENArray[1] = "4k3/8/8/8/8/8/8/4KN2 w - - 0 1";
            tutorialMovesArray[1] = new[] { "g1f3", "e8e7", "f3e5" };
            tutorialTextsArray[1] = new[] {
                "Knights move in an L-shape: 2 squares one direction, then 1 perpendicular.",
                "Knights are the only piece that can jump over others."
            };

            // Tutorial 2: How to move the Bishop
            tutorialFENArray[2] = "4k3/8/8/8/8/8/8/3BK3 w - - 0 1";
            tutorialMovesArray[2] = new[] { "d1e2", "e8e7", "e2h5" };
            tutorialTextsArray[2] = new[] {
                "Bishops move diagonally any number of squares.",
                "Bishops stay on their starting color forever."
            };

            // Tutorial 3: How to move the Rook
            tutorialFENArray[3] = "4k3/8/8/8/8/8/8/R3K3 w - - 0 1";
            tutorialMovesArray[3] = new[] { "a1a5", "e8e7", "a5e5" };
            tutorialTextsArray[3] = new[] {
                "Rooks move horizontally or vertically any number of squares.",
                "Rooks are powerful in open positions."
            };

            // Tutorial 4: How to move the Queen
            tutorialFENArray[4] = "4k3/8/8/8/8/8/8/3QK3 w - - 0 1";
            tutorialMovesArray[4] = new[] { "d1d5", "e8e7", "d5h5" };
            tutorialTextsArray[4] = new[] {
                "The Queen combines the moves of the Rook and Bishop.",
                "The Queen is the most powerful piece on the board."
            };

            // Tutorial 5: How to move the King
            tutorialFENArray[5] = "4k3/8/8/8/8/8/8/4K3 w - - 0 1";
            tutorialMovesArray[5] = new[] { "e1e2", "e8e7", "e2e3" };
            tutorialTextsArray[5] = new[] {
                "The King moves one square in any direction.",
                "Protect your King at all costs!"
            };

            // Tutorial 6: Capturing
            tutorialFENArray[6] = "4k3/8/8/8/8/3q4/4P3/4K3 w - - 0 1";
            tutorialMovesArray[6] = new[] { "e2d3" };
            tutorialTextsArray[6] = new[] {
                "To capture, move your piece to the opponent's piece's square.",
                "The captured piece is removed from the board."
            };

            // Tutorial 7: Check
            tutorialFENArray[7] = "4k3/8/8/8/8/8/4R3/4K3 w - - 0 1";
            tutorialMovesArray[7] = new[] { "e2e8" };
            tutorialTextsArray[7] = new[] {
                "Check is when the King is under attack.",
                "You must respond to check by moving the King, blocking, or capturing."
            };

            // Tutorial 8: Checkmate
            tutorialFENArray[8] = "6k1/5ppp/8/8/8/8/8/R3K3 w - - 0 1";
            tutorialMovesArray[8] = new[] { "a1a8" };
            tutorialTextsArray[8] = new[] {
                "Checkmate is when the King is in check and cannot escape.",
                "The game ends — checkmate means victory!"
            };

            // Tutorial 9: Good Opening Moves
            tutorialFENArray[9] = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";
            tutorialMovesArray[9] = new[] { "e2e4", "e7e5", "g1f3" };
            tutorialTextsArray[9] = new[] {
                "Control the center with your first moves.",
                "Develop your knights and bishops early.",
                "Don't move the same piece twice in the opening."
            };

            // Tutorial 10: Castling
            tutorialFENArray[10] = "r3k2r/8/8/8/8/8/8/R3K2R w KQkq - 0 1";
            tutorialMovesArray[10] = new[] { "e1g1", "e8g8", "e1c1" };
            tutorialTextsArray[10] = new[] {
                "Castling moves the King and Rook in one move.",
                "Kingside castling: King moves 2 squares right.",
                "Queenside castling: King moves 2 squares left."
            };

            // Tutorial 11: Pawn Promotion
            tutorialFENArray[11] = "4k3/4P3/8/8/8/8/8/4K3 w - - 0 1";
            tutorialMovesArray[11] = new[] { "e7e8q" };
            tutorialTextsArray[11] = new[] {
                "When a pawn reaches the last rank, it promotes.",
                "You can choose: Queen, Rook, Bishop, or Knight."
            };

            // Tutorial 12: Draw - Stalemate
            tutorialFENArray[12] = "k7/8/1Q6/8/8/8/8/K7 w - - 0 1";
            tutorialMovesArray[12] = new[] { "b6b7" };
            tutorialTextsArray[12] = new[] {
                "Stalemate is when the player to move has no legal moves and is NOT in check.",
                "Stalemate is a draw!"
            };

            // Tutorial 13: Draw - 50 Move Rule
            tutorialFENArray[13] = "4k3/8/8/8/8/8/8/4K3 w - - 100 50";
            tutorialTextsArray[13] = new[] {
                "If 50 moves pass without a capture or pawn move, the game is a draw."
            };

            // Tutorial 14: Threefold Repetition
            tutorialFENArray[14] = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1";
            tutorialTextsArray[14] = new[] {
                "If the same position occurs 3 times, the game is a draw."
            };

            // Tutorial 15: En Passant
            tutorialFENArray[15] = "4k3/8/8/3pP3/8/8/8/4K3 w - d6 0 1";
            tutorialMovesArray[15] = new[] { "e5d6" };
            tutorialTextsArray[15] = new[] {
                "En passant: when a pawn moves 2 squares and lands beside an enemy pawn.",
                "The enemy pawn can capture it as if it moved only 1 square.",
                "En passant must be done immediately on the next move!"
            };
        }

        /// <summary>
        /// Called when the tutorial button is clicked.
        /// Original: OnClickTutorialBtn.
        /// </summary>
        public void OnClickTutorialButton()
        {
            uiController.ShowScreen(GamePanel.Tutorial);
        }

        /// <summary>
        /// Called when a tutorial is selected.
        /// Original: OnClickTutSelBtn(int v).
        /// </summary>
        public void OnClickTutorialSelectButton(int tutorialIdx)
        {
            currentTutorialScreen = tutorialIdx;
            TutStart(replay: false);
        }

        /// <summary>
        /// Start a tutorial.
        /// Original: TutStart(bool r).
        /// </summary>
        public void TutStart(bool replay)
        {
            currentMove = 0;
            currentText = 0;
            thisTutorialDone = false;
            canClick = true;

            // Load FEN
            string fen = tutorialFENArray[currentTutorialScreen];
            gameManager.MoveCoord.Init(fen);
            gameManager.Engine.ParseFEN(fen);
            boardController.PositionToBoard(animate: false);

            // Show first text
            if (tutorialTextCoroutine != null)
                StopCoroutine(tutorialTextCoroutine);
            tutorialTextCoroutine = StartCoroutine(SetTutorialText(loop: false));

            // Highlight the next square to tap
            ShowNextSquareToTap();
        }

        /// <summary>
        /// Display the current tutorial text.
        /// Original: SetTutText(bool l).
        /// </summary>
        private IEnumerator SetTutorialText(bool loop)
        {
            if (tutorialTextsArray == null || currentTutorialScreen >= tutorialTextsArray.Length)
                yield break;

            var texts = tutorialTextsArray[currentTutorialScreen];
            if (texts == null || texts.Length == 0) yield break;

            if (currentText < texts.Length)
            {
                if (tutorialText != null)
                    tutorialText.text = texts[currentText];

                // Animate text in (fade)
                if (tutorialTextBoxRect != null)
                {
                    CanvasGroup cg = tutorialTextBoxRect.GetComponent<CanvasGroup>();
                    if (cg != null)
                    {
                        cg.alpha = 0;
                        float t = 0;
                        while (t < 0.3f)
                        {
                            t += Time.deltaTime;
                            cg.alpha = t / 0.3f;
                            yield return null;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Show indicator on the next square the player should tap.
        /// </summary>
        private void ShowNextSquareToTap()
        {
            if (tutorialMovesArray == null) return;
            if (currentTutorialScreen >= tutorialMovesArray.Length) return;
            var moves = tutorialMovesArray[currentTutorialScreen];
            if (moves == null || currentMove >= moves.Length) return;

            string nextMove = moves[currentMove];
            if (nextMove.Length < 4) return;

            string fromSquare = nextMove.Substring(0, 2);
            Vector3 pos = InputController.SquareToWorldPosition(fromSquare);
            pos.y = 0.1f;

            if (squareToTapIndicator != null)
            {
                squareToTapIndicator.transform.position = pos;
                squareToTapIndicator.SetActive(true);
            }
        }

        /// <summary>
        /// Called when a tutorial move is completed.
        /// Original: OnTutMoveComplete.
        /// </summary>
        public void OnTutorialMoveComplete()
        {
            currentMove++;
            currentText++;

            if (tutorialMovesArray == null || currentTutorialScreen >= tutorialMovesArray.Length)
                return;

            var moves = tutorialMovesArray[currentTutorialScreen];

            // Check if tutorial is done
            if (moves == null || currentMove >= moves.Length)
            {
                TutorialComplete();
                return;
            }

            // AI move (if applicable)
            // For tutorials, the AI plays predetermined moves
            if (currentMove < moves.Length)
            {
                // Animate next AI move
                string aiMove = moves[currentMove];
                // Execute the AI move...
            }

            // Show next text + square to tap
            if (tutorialTextCoroutine != null)
                StopCoroutine(tutorialTextCoroutine);
            tutorialTextCoroutine = StartCoroutine(SetTutorialText(loop: false));

            ShowNextSquareToTap();
        }

        /// <summary>
        /// Tutorial completed.
        /// </summary>
        private void TutorialComplete()
        {
            thisTutorialDone = true;
            canClick = false;

            if (squareToTapIndicator != null)
                squareToTapIndicator.SetActive(false);

            if (tutorialCompleteParticles != null)
                tutorialCompleteParticles.Play();

            if (tutorialCompleteObject != null)
                tutorialCompleteObject.SetActive(true);

            // Mark this tutorial as done in save data
            if (gameManager.SaveSystem != null && gameManager.SaveSystem.SaveData.lsD == null)
                gameManager.SaveSystem.SaveData.lsD = new System.Collections.Generic.List<int>();
            gameManager.SaveSystem?.SaveData?.lsD?.Add(currentTutorialScreen);
            gameManager.SaveSystem?.Save();
        }

        /// <summary>
        /// Click handler for the "Next" button.
        /// Original: OnClickTutNextBtn.
        /// </summary>
        public void OnClickNextButton()
        {
            currentTutorialScreen = (currentTutorialScreen + 1) % TUTORIALS_COUNT;
            TutStart(replay: false);
        }

        /// <summary>
        /// Click handler for the "Again" button.
        /// Original: OnClickTutAgainBtn.
        /// </summary>
        public void OnClickAgainButton()
        {
            TutStart(replay: true);
        }

        /// <summary>
        /// Click handler for the "Steps Next" button.
        /// Original: OnClickTutStepsNextBtn.
        /// </summary>
        public void OnClickStepsNextButton()
        {
            currentText++;
            if (tutorialTextCoroutine != null)
                StopCoroutine(tutorialTextCoroutine);
            tutorialTextCoroutine = StartCoroutine(SetTutorialText(loop: false));
        }

        /// <summary>
        /// Click handler for the "Main Menu" button.
        /// Original: OnClickTutMainMenuBtn.
        /// </summary>
        public void OnClickMainMenuButton()
        {
            uiController.ShowScreen(GamePanel.MainMenu);
        }

        /// <summary>
        /// Fade tutorial buttons group in/out.
        /// Original: FadTutBtnsGrpInv.
        /// </summary>
        public void FadeTutorialButtonsGroup(bool visible)
        {
            if (tutorialScreenButtonsGroup == null) return;
            var cg = tutorialScreenButtonsGroup.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.alpha = visible ? 1 : 0;
        }
    }
}
