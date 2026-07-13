using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EivaaChess.Game
{
    /// <summary>
    /// UI Controller — manages UI panels and transitions.
    ///
    /// Decomposed from MainScript's UI-related fields and methods:
    /// - screensObjArray (array of all UI panels)
    /// - curScreen, prevScreen (GamePanel enum)
    /// - ShowScreen (was screen switcher)
    /// - AnimateGui (was bAnimateGui)
    /// - Notif system (notifTopCoro, notifBtmCoro, notifTextComp, etc.)
    /// - MsgBox system (msgBoxMsgText, msgBoxBtnObjs, msgCBAction)
    /// - Turn switch fade (igTurnSwitchFadeCG)
    /// </summary>
    public class UIController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;

        [Header("Screens")]
        [SerializeField] private GameObject[] screensArray;  // was screensObjArray
        [SerializeField] private GamePanel currentScreen = GamePanel.MainMenu;
        [SerializeField] private GamePanel previousScreen = GamePanel.MainMenu;

        [Header("Animation")]
        [SerializeField] private bool animateGui = true;     // was bAnimateGui
        [SerializeField] private float btnAnimValue = 0f;    // was btnAnimValue
        [SerializeField] private float btnAnimVel = 0f;
        [SerializeField] private float btnAnimTarget = 1f;
        [SerializeField] private Action onAnimComplete;

        [Header("Turn Switch Fade")]
        [SerializeField] private CanvasGroup turnSwitchFadeCG;  // was igTurnSwitchFadeCG
        [SerializeField] private float turnSwitchFadeAlpha = 0f;

        [Header("In-Game UI")]
        [SerializeField] private Text blinkingText;            // was igBlinkingTextText
        [SerializeField] private Text scoreDisplay;            // was igScoreDisplayText
        [SerializeField] private Text turnTimerText;

        [Header("Notifications")]
        [SerializeField] private RectTransform notifRect;      // was notifRectTrans
        [SerializeField] private Text notifText;               // was notifTextComp
        [SerializeField] private Image[] notifAvatars;         // was notifAvtrImages
        [SerializeField] private Coroutine notifTopCoroutine; // was notifTopCoro
        [SerializeField] private RectTransform notifBottomRect; // was igNotfBtmRectT
        [SerializeField] private Text notifBottomText;         // was igNotfBtmText
        [SerializeField] private Coroutine notifBottomCoroutine;

        [Header("Message Box")]
        [SerializeField] private Text msgBoxMessage;           // was msgBoxMsgText
        [SerializeField] private GameObject[] msgBoxButtons;  // was msgBoxBtnObjs
        [SerializeField] private Text[] msgBoxButtonTexts;    // was msgBoxBtnTexts
        [SerializeField] private Action[] msgBoxCallbacks;    // was msgCBAction

        [Header("Game Over")]
        [SerializeField] private Text gameOverTitle;           // was gmOvrTitleText
        [SerializeField] private GameObject[] gameOverAvatars;
        [SerializeField] private Text[] gameOverNameTexts;
        [SerializeField] private Transform gameOverWinGroup;
        [SerializeField] private Text[] gameOverButtonTexts;
        [SerializeField] private GameObject gameOverParticles;
        [SerializeField] private GameObject gameOverUndoButton;

        [Header("Promotion Prompt")]
        [SerializeField] private GameObject promotionPromptPanel;
        [SerializeField] private Image[] promotionPieceImages;

        private Action<int> promotionCallback;

        /// <summary>
        /// Show a specific UI panel.
        /// Original: implicit in screensObjArray management.
        /// </summary>
        public void ShowScreen(GamePanel screen)
        {
            if (screensArray == null || screensArray.Length == 0) return;

            // Hide all
            foreach (var screenObj in screensArray)
            {
                if (screenObj != null)
                    screenObj.SetActive(false);
            }

            // Show target
            int idx = (int)screen;
            if (idx >= 0 && idx < screensArray.Length && screensArray[idx] != null)
            {
                previousScreen = currentScreen;
                currentScreen = screen;
                screensArray[idx].SetActive(true);

                // Animate button transition
                if (animateGui)
                {
                    btnAnimValue = 0f;
                    btnAnimTarget = 1f;
                    StartCoroutine(AnimateButtons());
                }
            }
        }

        /// <summary>
        /// Show the previous screen (back button).
        /// </summary>
        public void ShowPreviousScreen()
        {
            ShowScreen(previousScreen);
        }

        private IEnumerator AnimateButtons()
        {
            while (btnAnimValue < btnAnimTarget)
            {
                btnAnimValue = Mathf.SmoothDamp(btnAnimValue, btnAnimTarget, ref btnAnimVel, 0.15f);
                yield return null;
            }
            onAnimComplete?.Invoke();
            onAnimComplete = null;
        }

        /// <summary>
        /// Show a top notification (e.g., "Check!").
        /// </summary>
        public void ShowNotification(string text, float duration = 2f)
        {
            if (notifText != null)
                notifText.text = text;

            if (notifTopCoroutine != null)
                StopCoroutine(notifTopCoroutine);
            notifTopCoroutine = StartCoroutine(AnimateNotification(duration));
        }

        private IEnumerator AnimateNotification(float duration)
        {
            if (notifRect == null) yield break;

            // Slide in
            Vector2 startPos = notifRect.anchoredPosition;
            Vector2 targetPos = new Vector2(startPos.x, 0);
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                notifRect.anchoredPosition = Vector2.Lerp(startPos, targetPos, t / 0.3f);
                yield return null;
            }

            // Wait
            yield return new WaitForSeconds(duration);

            // Slide out
            t = 0f;
            while (t < 0.3f)
            {
                t += Time.deltaTime;
                notifRect.anchoredPosition = Vector2.Lerp(targetPos, startPos, t / 0.3f);
                yield return null;
            }
        }

        /// <summary>
        /// Show a message box with buttons.
        /// </summary>
        public void ShowMessageBox(string message, string[] buttonLabels, Action[] callbacks)
        {
            if (msgBoxMessage != null)
                msgBoxMessage.text = message;

            msgBoxCallbacks = callbacks;

            for (int i = 0; i < msgBoxButtons.Length; i++)
            {
                if (i < buttonLabels.Length)
                {
                    msgBoxButtons[i].SetActive(true);
                    if (msgBoxButtonTexts != null && i < msgBoxButtonTexts.Length)
                        msgBoxButtonTexts[i].text = buttonLabels[i];
                }
                else
                {
                    msgBoxButtons[i].SetActive(false);
                }
            }
        }

        /// <summary>
        /// Called when a message box button is clicked.
        /// </summary>
        public void OnMessageBoxButtonClicked(int buttonIndex)
        {
            msgBoxCallbacks?[buttonIndex]?.Invoke();
        }

        /// <summary>
        /// Show the promotion prompt.
        /// </summary>
        public void ShowPromotionPrompt(Player player, Action<int> onPromotionChosen)
        {
            promotionCallback = onPromotionChosen;
            if (promotionPromptPanel != null)
                promotionPromptPanel.SetActive(true);
        }

        /// <summary>
        /// Called when a promotion piece is selected.
        /// Original: OnPromoteAskChoosen(int val).
        /// </summary>
        public void OnPromotionPieceSelected(int pieceType)
        {
            if (promotionPromptPanel != null)
                promotionPromptPanel.SetActive(false);
            promotionCallback?.Invoke(pieceType);
        }

        /// <summary>
        /// Update the turn timer display.
        /// </summary>
        public void UpdateTurnTimer(float timeRemaining)
        {
            if (turnTimerText != null)
            {
                int minutes = Mathf.FloorToInt(timeRemaining / 60f);
                int seconds = Mathf.FloorToInt(timeRemaining % 60f);
                turnTimerText.text = $"{minutes}:{seconds:D2}";
            }
        }

        /// <summary>
        /// Update the score display.
        /// </summary>
        public void UpdateScore(int score)
        {
            if (scoreDisplay != null)
                scoreDisplay.text = score.ToString();
        }

        /// <summary>
        /// Show the game over screen with the result.
        /// </summary>
        public void ShowGameOver(Player winner, bool wasDraw)
        {
            if (gameOverTitle != null)
            {
                gameOverTitle.text = wasDraw
                    ? "Draw!"
                    : $"{winner} Wins!";
            }

            if (gameOverParticles != null && !wasDraw)
                gameOverParticles.SetActive(true);

            ShowScreen(GamePanel.GameOver);
        }

        /// <summary>
        /// Trigger turn switch fade animation.
        /// </summary>
        public IEnumerator TurnSwitchFade()
        {
            if (turnSwitchFadeCG == null) yield break;

            // Fade in
            float t = 0f;
            while (t < 0.2f)
            {
                t += Time.deltaTime;
                turnSwitchFadeCG.alpha = t / 0.2f;
                yield return null;
            }

            // Fade out
            t = 0f;
            while (t < 0.2f)
            {
                t += Time.deltaTime;
                turnSwitchFadeCG.alpha = 1f - (t / 0.2f);
                yield return null;
            }
            turnSwitchFadeCG.alpha = 0f;
        }
    }
}
