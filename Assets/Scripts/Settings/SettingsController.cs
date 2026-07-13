using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Settings Controller — manages game settings and cosmetics.
    ///
    /// Decomposed from MainScript's settings-related fields:
    /// - settMvSpeedSldr, toPromoteSldr (sliders)
    /// - settGrpsArray, settTabBtns (settings UI groups)
    /// - rulesGroupsArray, rulesTabBtnsTransArray (rules/help UI)
    /// - avtrNames, avatarTexArray (avatar selection)
    /// - gopPlayerBtnTexts, gopDiffSliderComp (game setup options)
    ///
    /// Cosmetic settings:
    /// - T_TABLES = 2, T_BOARDS_BORDERS = 4, T_CHECKERS = 3, T_GUTI_TYPES = 3
    /// - tablesObjArray, boardBorderObjArray, checkersTexture, checkersRenderer
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SaveSystem saveSystem;

        [Header("Cosmetic Constants (from original)")]
        public const int TABLES_COUNT = 2;             // was T_TABLES
        public const int BOARD_BORDERS_COUNT = 4;      // was T_BOARDS_BORDERS
        public const int CHECKERS_COUNT = 3;           // was T_CHECKERS
        public const int PIECE_TYPES_COUNT = 3;        // was T_GUTI_TYPES
        public const int AVATARS_COUNT = 11;           // was T_AVATARS

        [Header("Cosmetic Objects")]
        [SerializeField] private GameObject tableExtrasParent;  // was tableExtrasParentObj
        [SerializeField] private GameObject[] tablesArray;       // was tablesObjArray
        [SerializeField] private GameObject[] boardBordersArray; // was boardBorderObjArray
        [SerializeField] private Texture checkersTexture;        // was checkersTexture
        [SerializeField] private Renderer checkersRenderer;      // was checkersRenderer
        [SerializeField] public Material textColorBoardMat;      // was textColorBoardMat
        [SerializeField] private Color[] textColorBoardColors;   // was textColorBoardColor

        [Header("Settings UI")]
        [SerializeField] private UnityEngine.UI.Slider moveSpeedSlider;     // was settMvSpeedSldr
        [SerializeField] private UnityEngine.UI.Slider toPromoteSlider;    // was toPromoteSldr
        [SerializeField] private GameObject[] settingsGroupsArray;         // was settGrpsArray
        [SerializeField] private Transform[] settingsTabButtons;           // was settTabBtns
        [SerializeField] private Transform settingsSelectedTabArrow;       // was settSelTabArowTrans
        [SerializeField] private int currentSettingsGroup = 0;             // was curSettGrp

        [Header("Rules UI")]
        [SerializeField] private GameObject[] rulesGroupsArray;             // was rulesGroupsArray
        [SerializeField] private Transform[] rulesTabButtonsArray;         // was rulesTabBtnsTransArray
        [SerializeField] private Transform rulesSelectedTabArrow;          // was rulesSelectedTabArrowTrans

        [Header("Avatar Selection")]
        [SerializeField] private int avatarPlayerToChoose = 0;              // was avtrPlrToChoose
        [SerializeField] private string[] avatarNames;                      // was avtrNames
        [SerializeField] private Sprite[] avatarTextures;                   // was avatarTexArray
        [SerializeField] private UnityEngine.UI.Text selectedAvatarTitle;   // was selAvtrTitleText

        [Header("Game Setup UI")]
        [SerializeField] private UnityEngine.UI.Text[] gameSetupPlayerBtnTexts;  // was gopPlayerBtnTexts
        [SerializeField] private UnityEngine.UI.Image[] gameSetupAvatars;        // was gopAvatars
        [SerializeField] private UnityEngine.UI.Image[] gameSetupPlayerColorImgs; // was gopPlayerColorImg
        [SerializeField] private UnityEngine.UI.Slider difficultySlider;          // was gopDiffSliderComp
        [SerializeField] private GameObject difficultySkillGroup;                 // was gopSkillGroup
        [SerializeField] private GameObject gameSetupErrorObject;                 // was gopErrorObj

        private void Start()
        {
            if (saveSystem != null)
            {
                ApplyLoadedSettings();
            }
        }

        /// <summary>
        /// Apply settings loaded from save data.
        /// </summary>
        public void ApplyLoadedSettings()
        {
            if (saveSystem == null) return;

            // Apply cosmetic selection
            SetTable(saveSystem.SaveData.sTb, animate: false);
            SetBoardBorder(saveSystem.SaveData.sBB, animate: false);
            SetCheckers(saveSystem.SaveData.sCh, animate: false);
            SetPieceType(saveSystem.SaveData.sPT, animate: false);

            // Apply slider values
            if (moveSpeedSlider != null)
                moveSpeedSlider.value = saveSystem.SaveData.pMvS;
            if (toPromoteSlider != null)
                toPromoteSlider.value = saveSystem.SaveData.tPVl;
        }

        // ================================================================
        // COSMETIC SETTINGS
        // ================================================================

        /// <summary>
        /// Set the table style.
        /// </summary>
        public void SetTable(int tableIdx, bool animate = true)
        {
            for (int i = 0; i < tablesArray.Length; i++)
            {
                if (tablesArray[i] != null)
                    tablesArray[i].SetActive(i == tableIdx);
            }
            if (saveSystem != null) saveSystem.SaveData.sTb = tableIdx;
        }

        /// <summary>
        /// Set the board border style.
        /// </summary>
        public void SetBoardBorder(int borderIdx, bool animate = true)
        {
            for (int i = 0; i < boardBordersArray.Length; i++)
            {
                if (boardBordersArray[i] != null)
                    boardBordersArray[i].SetActive(i == borderIdx);
            }
            if (saveSystem != null) saveSystem.SaveData.sBB = borderIdx;
        }

        /// <summary>
        /// Set the checkers (board squares) texture.
        /// </summary>
        public void SetCheckers(int checkersIdx, bool animate = true)
        {
            // Apply different checker textures
            if (saveSystem != null) saveSystem.SaveData.sCh = checkersIdx;
        }

        /// <summary>
        /// Set the piece type (Wood, Marble, etc.).
        /// </summary>
        public void SetPieceType(int pieceTypeIdx, bool animate = true)
        {
            if (saveSystem != null) saveSystem.SaveData.sPT = pieceTypeIdx;
        }

        // ================================================================
        // SETTINGS TABS
        // ================================================================

        /// <summary>
        /// Show a specific settings group.
        /// </summary>
        public void ShowSettingsGroup(int groupIdx)
        {
            for (int i = 0; i < settingsGroupsArray.Length; i++)
            {
                if (settingsGroupsArray[i] != null)
                    settingsGroupsArray[i].SetActive(i == groupIdx);
            }
            currentSettingsGroup = groupIdx;

            // Move selected tab arrow
            if (settingsSelectedTabArrow != null && groupIdx < settingsTabButtons.Length)
            {
                settingsSelectedTabArrow.position = settingsTabButtons[groupIdx].position;
            }
        }

        // ================================================================
        // AVATAR SELECTION
        // ================================================================

        /// <summary>
        /// Set the player whose avatar is being chosen.
        /// </summary>
        public void SetAvatarPlayerToChoose(int playerIdx)
        {
            avatarPlayerToChoose = playerIdx;
        }

        /// <summary>
        /// Select an avatar for the current player.
        /// </summary>
        public void SelectAvatar(int avatarIdx)
        {
            if (saveSystem == null || saveSystem.SaveData.cAv == null) return;
            if (avatarPlayerToChoose < 0 || avatarPlayerToChoose >= saveSystem.SaveData.cAv.Length) return;
            saveSystem.SaveData.cAv[avatarPlayerToChoose] = avatarIdx;
            saveSystem.Save();

            if (selectedAvatarTitle != null && avatarIdx < avatarNames.Length)
                selectedAvatarTitle.text = avatarNames[avatarIdx];
        }

        // ================================================================
        // SETTINGS SLIDERS
        // ================================================================

        public void OnMoveSpeedChanged(float value)
        {
            if (saveSystem != null) saveSystem.SaveData.pMvS = value;
        }

        public void OnPromoteValueChanged(float value)
        {
            if (saveSystem != null) saveSystem.SaveData.tPVl = (int)value;
        }

        public void OnSoundVolumeChanged(float value)
        {
            if (saveSystem != null) saveSystem.SaveData.snV = value;
            gameManager?.Audio?.SetSoundEnabled(value > 0);
        }

        public void OnMusicVolumeChanged(float value)
        {
            if (saveSystem != null) saveSystem.SaveData.msV = value;
            gameManager?.Audio?.SetMusicVolume(value);
        }

        public void OnSensitivityChanged(float value)
        {
            if (saveSystem != null) saveSystem.SaveData.senV = value;
        }

        // ================================================================
        // GAME SETUP
        // ================================================================

        public void OnDifficultyChanged(float value)
        {
            if (gameManager != null)
                gameManager.SetDifficulty((Difficulty)(int)value);
        }

        /// <summary>
        /// Get avatar sprite by index.
        /// </summary>
        public Sprite GetAvatar(int idx)
        {
            if (avatarTextures == null || idx < 0 || idx >= avatarTextures.Length) return null;
            return avatarTextures[idx];
        }
    }
}
