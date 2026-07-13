using System;

namespace EivaaChess.Game
{
    /// <summary>
    /// Chess piece types (matching original IL2CPP encoding).
    /// Note: original used HAST=1 (elephant/rook), BAJIR=2, NOKA=3 (boat/bishop),
    /// CHAMYA=4 (queen), SENSA=5 (king). We use standard names with the same values.
    /// </summary>
    public enum PieceType
    {
        Empty = 0,
        Rook = 1,      // was HAST (elephant in Marathi)
        Knight = 2,    // was BAJIR
        Bishop = 3,    // was NOKA (boat in Marathi)
        Queen = 4,     // was CHAMYA
        King = 5,      // was SENSA
        Pawn = 6       // was SUNYA in some places, but original PIECE_EMPTY=6; we use Pawn=6 for engine-test compatibility
    }

    /// <summary>
    /// Player color. Original enum Player { EK=0 (White), DO=1 (Black) }.
    /// </summary>
    public enum Player
    {
        White = 0,  // was EK
        Black = 1   // was DO
    }

    /// <summary>
    /// AI difficulty levels. Original enum Difficulty { EK=0, DO=1, TEEN=2, CHAR=3 }.
    /// Numbers 1-4 in Hindi.
    /// </summary>
    public enum Difficulty
    {
        Easy = 0,     // was EK
        Medium = 1,   // was DO
        Hard = 2,     // was TEEN
        Expert = 3    // was CHAR
    }

    /// <summary>
    /// Game mode. Original enum MainScript.GAME_MODE.
    /// </summary>
    public enum GameMode
    {
        VsCPU = 0,
        VsHuman = 1,
        Online = 2
    }

    /// <summary>
    /// Mode type variation. Original enum MainScript.MODE_TYPE.
    /// </summary>
    public enum ModeType
    {
        Classic = 0,
        Timed = 1,
        Tournament = 2
    }

    /// <summary>
    /// UI panel identifier. Original enum MainScript.Parda (Parda = curtain/screen in Hindi).
    /// 12 panels covering the entire UI navigation.
    /// </summary>
    public enum GamePanel
    {
        FirstLoading = 0,
        MainMenu = 1,
        NewGameSetup = 2,
        GameLobby = 3,
        InGame = 4,
        Pause = 5,
        PromotePrompt = 6,
        UndoConfirm = 7,
        GameOver = 8,
        Settings = 9,
        Customize = 10,
        Stats = 11,
        Help = 12,
        RateUs = 13,
        IAP = 14,
        Tutorial = 15,
        TutorialComplete = 16,
        HighScores = 17,
        AvatarSelect = 18
    }

    /// <summary>
    /// Camera mode. Original enum MainScript.CAM_MODE.
    /// </summary>
    public enum CamMode
    {
        ThreeD = 0,
        TwoD = 1,
        Locked = 2
    }

    /// <summary>
    /// Indicator colors. Original enum MainScript.ROTACIDNI (Indicator spelled backwards).
    /// </summary>
    public enum IndicatorColor
    {
        Red = 0,     // capture / danger
        Green = 1,   // possible move
        Blue = 2,    // selected piece
        Danger = 3   // king in danger
    }
}
