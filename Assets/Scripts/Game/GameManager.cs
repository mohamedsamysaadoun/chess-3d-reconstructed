using System;
using UnityEngine;

namespace EivaaChess.Game
{
    /// <summary>
    /// Game Manager — root orchestrator for the entire game.
    /// Decomposed from the original MainScript God class.
    ///
    /// Responsibilities:
    /// - Hold game-level state (mode, score, paused, complete, winner)
    /// - Reference all controllers
    /// - Coordinate cross-controller operations
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        // ================================================================
        // CONTROLLER REFERENCES
        // ================================================================

        [Header("Controllers")]
        public ChessEngine Engine { get; private set; }
        public MoveCoordinator MoveCoord { get; private set; }
        public OpeningBook OpeningBook { get; private set; }
        public GameFlowController Flow { get; private set; }
        public BoardController Board { get; private set; }
        public InputController Input { get; private set; }
        public AnimationController Animation { get; private set; }
        public CameraController Camera { get; private set; }
        public UIController UI { get; private set; }
        public AudioController Audio { get; private set; }
        public IndicatorsController Indicators { get; private set; }
        public TutorialController Tutorial { get; private set; }
        public SettingsController Settings { get; private set; }
        public SaveSystem SaveSystem { get; private set; }

        [Header("Ad Service")]
        public IAdService AdService { get; private set; }

        // ================================================================
        // GAME STATE
        // ================================================================

        [Header("Game State")]
        public GameMode GameMode { get; private set; } = GameMode.VsCPU;
        public ModeType ModeType { get; private set; } = ModeType.Classic;
        public int Score { get; private set; } = 0;
        public bool IsPaused { get; private set; } = false;
        public bool IsComplete { get; private set; } = false;
        public Player Winner { get; private set; }
        public bool WasDraw { get; private set; } = false;
        public Player CurrentTurn { get; private set; } = Player.White;
        public Player HumanSide { get; private set; } = Player.White;
        public Difficulty AIDifficulty { get; private set; } = Difficulty.Medium;
        public bool Player1IsWhite { get; private set; } = true;

        // ================================================================
        // UNITY LIFECYCLE
        // ================================================================

        private void Awake()
        {
            // Create engine instances
            Engine = new ChessEngine();
            MoveCoord = new MoveCoordinator();
            OpeningBook = new OpeningBook();

            // Find controllers in scene
            Flow = GetComponent<GameFlowController>();
            Board = GetComponent<BoardController>();
            Input = GetComponent<InputController>();
            Animation = GetComponent<AnimationController>();
            Camera = GetComponent<CameraController>();
            UI = GetComponent<UIController>();
            Audio = GetComponent<AudioController>();
            Indicators = GetComponent<IndicatorsController>();
            Tutorial = GetComponent<TutorialController>();
            Settings = GetComponent<SettingsController>();
            SaveSystem = GetComponent<SaveSystem>();

            // Initialize ad service (stub — no ads)
            AdService = new NullAdService();
            AdService.Init(1f);

            // Load saved data
            SaveSystem?.Load();
        }

        private void Start()
        {
            // Show main menu
            UI?.ShowScreen(GamePanel.MainMenu);
        }

        // ================================================================
        // STATE MUTATORS
        // ================================================================

        public void SetGameMode(GameMode mode) => GameMode = mode;
        public void SetModeType(ModeType type) => ModeType = type;
        public void SetDifficulty(Difficulty difficulty) => AIDifficulty = difficulty;
        public void SetHumanSide(Player side) => HumanSide = side;
        public void SetPlayer1White(bool isWhite) => Player1IsWhite = isWhite;
        public void SetCurrentTurn(Player turn) => CurrentTurn = turn;

        public void SwitchTurn()
        {
            CurrentTurn = CurrentTurn == Player.White ? Player.Black : Player.White;
        }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
        }

        public void SetGameComplete(Player winner, bool wasDraw)
        {
            IsComplete = true;
            Winner = winner;
            WasDraw = wasDraw;
        }

        public void ResetGameState()
        {
            Score = 0;
            IsPaused = false;
            IsComplete = false;
            Winner = Player.White;
            WasDraw = false;
            CurrentTurn = Player.White;
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        // ================================================================
        // SAVE / LOAD
        // ================================================================

        public void SaveCurrentGame()
        {
            SaveSystem?.Save();
        }

        public void LoadSavedGame()
        {
            SaveSystem?.Load();
            // Apply loaded state to engine
            if (SaveSystem != null && SaveSystem.HasSavedGame)
            {
                MoveCoord.Init(SaveSystem.CurrentFEN);
                Engine.ParseFEN(SaveSystem.CurrentFEN);
                Flow?.DetermineCurTurn();
            }
        }
    }
}
