using System;
using System.Collections.Generic;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Save System — handles persistence of game state and settings.
    ///
    /// Original: SaveSystem class (TypeDefIndex: 6189).
    /// Original methods: Save(SaveBlockNew), Load(), Etargim2 (migrate old format).
    /// Original files: /save.dat (settings+stats), /mone.tik (slot data).
    ///
    /// Strategy: Migrate from BinaryFormatter (deprecated) to JSON for cleaner
    /// serialization and better cross-platform support.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private const string SAVE_FILE = "/save.dat";
        private const string SLOT_FILE = "/mone.tik";

        [SerializeField] private SaveBlockNew saveData;
        [SerializeField] private bool hasSavedGame = false;

        public SaveBlockNew SaveData => saveData;
        public bool HasSavedGame => hasSavedGame;

        // For Continue Game functionality
        public string CurrentFEN { get; private set; }
        public string CurrentMoves { get; private set; }
        public int CurrentSlot { get; private set; }

        private string SavePath => Application.persistentDataPath + SAVE_FILE;
        private string SlotPath => Application.persistentDataPath + SLOT_FILE;

        private void Awake()
        {
            saveData = new SaveBlockNew();
            Load();
        }

        /// <summary>
        /// Save current game state to disk.
        /// Original: Save(SaveBlockNew d).
        /// </summary>
        public void Save()
        {
            try
            {
                string json = JsonUtility.ToJson(saveData, true);
                System.IO.File.WriteAllText(SavePath, json);
                hasSavedGame = true;
            }
            catch (Exception e)
            {
                Debug.LogError($"Save failed: {e.Message}");
            }
        }

        /// <summary>
        /// Load game state from disk.
        /// Original: Load() returns SaveBlockNew.
        /// </summary>
        public SaveBlockNew Load()
        {
            try
            {
                if (System.IO.File.Exists(SavePath))
                {
                    string json = System.IO.File.ReadAllText(SavePath);
                    saveData = JsonUtility.FromJson<SaveBlockNew>(json);
                    if (saveData == null)
                        saveData = new SaveBlockNew();
                    hasSavedGame = saveData.slts != null && saveData.slts.Count > 0;
                }
                else
                {
                    saveData = new SaveBlockNew();
                    hasSavedGame = false;
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Load failed: {e.Message}");
                saveData = new SaveBlockNew();
                hasSavedGame = false;
            }
            return saveData;
        }

        /// <summary>
        /// Save a specific slot's state.
        /// </summary>
        public void SaveSlot(int slotIndex, string fen, string moves, GameMode mode,
                              ModeType modeType, Difficulty difficulty, bool player1White,
                              int[] capturedCount, List<string> capturedWhite, List<string> capturedBlack)
        {
            if (saveData.slts == null)
                saveData.slts = new List<MoneSlt>();

            while (saveData.slts.Count <= slotIndex)
                saveData.slts.Add(new MoneSlt());

            var slot = saveData.slts[slotIndex];
            slot.e = true;
            slot.FN = fen;
            slot.mvL = moves;
            slot.gM = mode;
            slot.mdT = modeType;
            slot.dmD = difficulty;
            slot.p1W = player1White;
            slot.cC = capturedCount;
            slot.cPW = capturedWhite;
            slot.cPB = capturedBlack;
            slot.d = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            saveData.cSlt = slotIndex;
            Save();
        }

        /// <summary>
        /// Load a specific slot's state.
        /// </summary>
        public MoneSlt LoadSlot(int slotIndex)
        {
            if (saveData.slts == null || slotIndex < 0 || slotIndex >= saveData.slts.Count)
                return null;

            var slot = saveData.slts[slotIndex];
            if (!slot.e) return null;

            CurrentFEN = slot.FN;
            CurrentMoves = slot.mvL;
            CurrentSlot = slotIndex;
            return slot;
        }

        /// <summary>
        /// Delete a slot's saved game.
        /// Original: DeleteLastSavedGame(int v, bool ss).
        /// </summary>
        public void DeleteSlot(int slotIndex)
        {
            if (saveData.slts != null && slotIndex >= 0 && slotIndex < saveData.slts.Count)
            {
                saveData.slts[slotIndex] = new MoneSlt();
                Save();
            }
        }

        /// <summary>
        /// Migrate from old save format (SaveBlockOld) to new format (SaveBlockNew).
        /// Original: Etargim2(SaveBlockNew fst, SaveBlockOld snd).
        /// </summary>
        public void MigrateFromOldFormat(SaveBlockOld old)
        {
            if (old == null) return;

            saveData.eid = old.egPlayerID;
            saveData.pN = old.playerNames;
            saveData.cAv = old.chosenAvatar;
            saveData.tPVl = old.toPromoteVal;
            saveData.dmD = old.aiDifficulty;
            saveData.udOn = old.undoOptionOn;
            saveData.snV = old.soundEnabled ? 1f : 0f;
            saveData.msV = old.musicVolVal;
            saveData.senV = old.sensitivityValue;
            saveData.tnOr = old.turnOrientationOn;
            saveData.fsOn = old.fullscreenOn;
            saveData.sLegM = old.showLegalMoves;
            saveData.sLstM = old.showLastMove;
            saveData.pMvS = old.pieceMoveSpeed;
            saveData.sTb = old.selectedTable;
            saveData.sBB = old.selectedBoardBorder;
            saveData.sCh = old.selectedCheckers;
            saveData.sPT = old.selectedPieceType;
            saveData.bNO = old.boardNumberingOn;
            saveData.rmE = old.roomEnabled;
            saveData.tExO = old.tableExtrasOn;
            saveData.ttP = old.timePlayed;
            saveData.gPVC = old.gamesPlayedVsCPU;
            saveData.gWVC = old.gamesWonVsCPU;
            saveData.gPVH = old.gamesPlayedVsHuman;
            saveData.gWVH = old.gamesWonVsHuman;
            saveData.tDr = old.tDraws;
            saveData.tEnP = old.tEnPassant;
            saveData.tPr = old.tPromotion;
            saveData.tCTO = old.tCheckToOpponent;
            saveData.tCBO = old.tCheckByOpponent;
            saveData.bSHlp = old.bShowHelp;

            Save();
        }

        /// <summary>
        /// Get the player ID (used for online leaderboards).
        /// Original: GPID() returns string.
        /// </summary>
        public string GetPlayerID()
        {
            if (!string.IsNullOrEmpty(saveData.eid))
                return saveData.eid;

            // Generate new ID
            saveData.eid = System.Guid.NewGuid().ToString();
            Save();
            return saveData.eid;
        }

        // ================================================================
        // SETTINGS ACCESSORS
        // ================================================================

        public Difficulty AIDifficulty
        {
            get => saveData.dmD;
            set { saveData.dmD = value; Save(); }
        }

        public bool UndoOptionOn
        {
            get => saveData.udOn;
            set { saveData.udOn = value; Save(); }
        }

        public float SoundVolume
        {
            get => saveData.snV;
            set { saveData.snV = value; Save(); }
        }

        public float MusicVolume
        {
            get => saveData.msV;
            set { saveData.msV = value; Save(); }
        }

        public float Sensitivity
        {
            get => saveData.senV;
            set { saveData.senV = value; Save(); }
        }

        public bool ShowLegalMoves
        {
            get => saveData.sLegM;
            set { saveData.sLegM = value; Save(); }
        }

        public bool ShowLastMove
        {
            get => saveData.sLstM;
            set { saveData.sLstM = value; Save(); }
        }

        public float PieceMoveSpeed
        {
            get => saveData.pMvS;
            set { saveData.pMvS = value; Save(); }
        }

        public int SelectedTable
        {
            get => saveData.sTb;
            set { saveData.sTb = value; Save(); }
        }

        public int SelectedBoardBorder
        {
            get => saveData.sBB;
            set { saveData.sBB = value; Save(); }
        }

        public int SelectedCheckers
        {
            get => saveData.sCh;
            set { saveData.sCh = value; Save(); }
        }

        public int SelectedPieceType
        {
            get => saveData.sPT;
            set { saveData.sPT = value; Save(); }
        }

        public bool BoardNumberingOn
        {
            get => saveData.bNO;
            set { saveData.bNO = value; Save(); }
        }
    }

    /// <summary>
    /// Save block (new format). Matches original SaveBlockNew class.
    /// Original field names preserved as comments for traceability.
    /// </summary>
    [Serializable]
    public class SaveBlockNew
    {
        public string eid;          // player ID
        public string[] pN;         // player names
        public int[] cAv;           // chosen avatars
        public int tPVl;            // to promote value
        public Difficulty dmD;      // AI difficulty
        public bool udOn;           // undo option on
        public float snV;           // sound volume
        public float msV;           // music volume
        public float senV;          // sensitivity
        public bool tnOr;           // turn orientation on
        public bool fsOn;           // fullscreen on
        public bool sLegM;          // show legal moves
        public bool sLstM;          // show last move
        public float pMvS;          // piece move speed
        public int sTb;             // selected table
        public int sBB;             // selected board border
        public int sCh;             // selected checkers
        public int sPT;             // selected piece type
        public bool bNO;            // board numbering on
        public bool rmE;            // room enabled
        public bool tExO;           // table extras on
        public int ttP;             // total time played
        public int gPVC;            // games played vs CPU
        public int gWVC;            // games won vs CPU
        public int gPVH;            // games played vs human
        public int gWVH;            // games won vs human
        public int tDr;             // total draws
        public int tEnP;            // total en passant
        public int tPr;             // total promotions
        public int tCTO;            // total check to opponent
        public int tCBO;            // total check by opponent
        public bool bSHlp;          // show help
        public bool kR;             // keep rating
        public List<int> lsD;       // list of slots done
        public int cSlt;            // current slot
        public List<MoneSlt> slts;  // slots
    }

    /// <summary>
    /// Old save block (for migration).
    /// </summary>
    [Serializable]
    public class SaveBlockOld
    {
        public string egPlayerID;
        public string[] playerNames;
        public int[] chosenAvatar;
        public int toPromoteVal;
        public Difficulty aiDifficulty;
        public bool undoOptionOn;
        public bool soundEnabled;
        public float musicVolVal;
        public float sensitivityValue;
        public bool turnOrientationOn;
        public bool fullscreenOn;
        public bool showLegalMoves;
        public bool showLastMove;
        public float pieceMoveSpeed;
        public int selectedTable;
        public int selectedBoardBorder;
        public int selectedCheckers;
        public int selectedPieceType;
        public bool boardNumberingOn;
        public bool roomEnabled;
        public bool tableExtrasOn;
        public int timePlayed;
        public int gamesPlayedVsCPU;
        public int gamesWonVsCPU;
        public int gamesPlayedVsHuman;
        public int gamesWonVsHuman;
        public int tDraws;
        public int tEnPassant;
        public int tPromotion;
        public int tCheckToOpponent;
        public int tCheckByOpponent;
        public bool bShowHelp;
    }

    /// <summary>
    /// Per-slot save data. Original: MoneSlt (Mone = saved, Slt = slot).
    /// </summary>
    [Serializable]
    public class MoneSlt
    {
        public bool e;          // exists
        public string FN;       // FEN
        public string mvL;      // move list
        public GameMode gM;     // game mode
        public ModeType mdT;    // mode type
        public Difficulty dmD;  // difficulty
        public bool p1W;        // player 1 is white
        public int[] cC;        // captured count
        public List<string> cPW; // captured pieces white
        public List<string> cPB; // captured pieces black
        public string pMC;      // promo choice
        public long d;          // date (Unix timestamp)

        public MoneSlt()
        {
            e = false;
            FN = "";
            mvL = "";
            gM = GameMode.VsCPU;
            mdT = ModeType.Classic;
            dmD = Difficulty.Medium;
            p1W = true;
            cC = new int[2];
            cPW = new List<string>();
            cPB = new List<string>();
            pMC = "";
            d = 0;
        }
    }
}
