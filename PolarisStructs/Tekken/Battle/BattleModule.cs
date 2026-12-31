namespace PolarisStructs.Tekken.Battle;

/// <summary>Battle module (type hash <see cref="ModuleType.Battle"/>): round, frame and battle mode. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x4C0)]
public unsafe partial struct BattleModule
{
    /// <summary>The battle module, or null outside a battle.</summary>
    public static BattleModule* Instance() => ModuleRegistry.Get<BattleModule>(ModuleType.Battle);

    /// <summary>Simulated battle frame number. Starts at 1 again for each intro and each round.</summary>
    [FieldOffset(0x14)] public int FrameNumber;

    /// <summary>Battle frames left in the round, 60 to a second. Set to <see cref="StageModule.RoundFrames"/> when the round is
    /// set up, and counted down while fighting (+185CB00). Means nothing when the round has no time limit.</summary>
    [FieldOffset(0x1C)] public int FramesLeft;

    /// <summary>What the battle is doing now; picks the per-frame update (+1866320). <see cref="ModeFighting"/> is the
    /// round itself; 3, 5, 8, 10, 0x15 and 0x20 are also seen, 3 before a round starts.</summary>
    [FieldOffset(0x28)] public int BattleMode;

    /// <summary><see cref="BattleMode"/> while a round is fought (+185CB00). It lasts until a few frames after the
    /// knockout or time up, when the winner is decided.</summary>
    public const int ModeFighting = 4;

    /// <summary><see cref="BattleMode"/> while the fighter of player 0 plays its intro (+185F090).</summary>
    public const int ModeIntroPlayer0 = 0;

    /// <summary><see cref="BattleMode"/> while the fighter of player 1 plays its intro (+185F3F0).</summary>
    public const int ModeIntroPlayer1 = 1;

    /// <summary><see cref="BattleMode"/> when only one fighter plays an intro (+185F090); see
    /// <see cref="GetIntroPlayer"/>.</summary>
    public const int ModeSingleIntro = 2;

    /// <summary><see cref="BattleMode"/> while the round is announced, up to "Fight" (+1860B30).</summary>
    public const int ModeRoundCall = 3;

    /// <summary><see cref="BattleMode"/> in Practice, in place of <see cref="ModeFighting"/> (+185E9A0).</summary>
    public const int ModePractice = 0x15;

    /// <summary>What each side has done in this match, by <see cref="Player.Side"/> (+1910410).</summary>
    [FieldOffset(0x40), FixedSizeArray] internal FixedSizeArray2<BattleSideRecord> _sides;

    /// <summary>The current round, from 1. It goes up when the round is set up, before <see cref="ModeRoundCall"/>.</summary>
    [FieldOffset(0x340)] public int Round;

    /// <summary>The round is decided: someone was knocked out or the time is up. Set a few frames before
    /// <see cref="BattleMode"/> leaves <see cref="ModeFighting"/>.</summary>
    [FieldOffset(0x344)] public bool IsRoundDecided;

    /// <summary>The side that won the match: 0 or 1, or 0xFF when it is a draw. Set in the same step as the last round's win
    /// (+186EDD0), and <see cref="NoWinner"/> until then. The after-battle menu compares it
    /// with the player's side (+5C697F0).</summary>
    [FieldOffset(0x3B8)] public byte WinnerSide;

    /// <summary><see cref="WinnerSide"/> before a winner is decided (set by +1889D20).</summary>
    public const byte NoWinner = 0xFE;

    /// <summary>With <see cref="SwapIntros"/>: 2 swaps the fighters of the two intros. The name is ours.</summary>
    [FieldOffset(0x438)] public int IntroKind;

    [FieldOffset(0x460)] public bool SwapIntros;

    /// <summary>The player ID of the fighter whose intro plays, or -1 when none does. Worked out as the intro updates
    /// do.</summary>
    public static int GetIntroPlayer(BattleModule* battle, Player* player0)
    {
        int player;
        switch (battle->BattleMode)
        {
            case ModeIntroPlayer0:
                player = 0;
                break;

            case ModeIntroPlayer1:
                player = 1;
                break;

            case ModeSingleIntro:
                player = player0 != null && player0->State == 1 && player0->ControlKind == Player.ControlledByCpu ? 0 : 1;
                break;

            default:
                return -1;
        }

        return battle->IntroKind == 2 && battle->SwapIntros ? 1 - player : player;
    }

    /// <summary>Simulates one battle frame (+185B220). Called by the battle scene unless
    /// <see cref="GameContext.IsBattlePaused"/> is set. The arguments are stored in <see cref="TrainingModule"/>.</summary>
    [MemberFunction("40 55 53 41 56 48 8B EC 48 83 EC 50 0F 29 74 24 30")]
    public static partial void UpdateFrame(bool flag, float stepTime);
}

/// <summary>One side's part of <see cref="BattleModule"/>. Only the rounds are mapped. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x180)]
public struct BattleSideRecord
{
    /// <summary>Rounds this side has won in the match. A round that ends in a draw counts for both.</summary>
    [FieldOffset(0x0)] public int RoundsWon;
}

/// <summary>Training and practice module (type hash <see cref="ModuleType.Training"/>). The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public unsafe partial struct TrainingModule
{
    /// <summary>The training module, or null outside a battle.</summary>
    public static TrainingModule* Instance() => ModuleRegistry.Get<TrainingModule>(ModuleType.Training);

    /// <summary>First argument of the last <see cref="BattleModule.UpdateFrame"/> call (meaning not mapped).</summary>
    [FieldOffset(0x30)] public bool LastUpdateFlag;

    /// <summary>Second argument of the last <see cref="BattleModule.UpdateFrame"/> call (meaning not mapped).</summary>
    [FieldOffset(0x34)] public float LastUpdateStepTime;
}
