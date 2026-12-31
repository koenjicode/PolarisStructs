namespace PolarisStructs.Tekken.Battle;

/// <summary>The game's global context: game modes, the battle event hub and the battle pause flag.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x15B0)]
public unsafe partial struct GameContext
{
    /// <summary>The context, or null before the game creates it. The global is at +9BEFCE8 in 3.03.05 (+9BDC458 in
    /// 3.03). The signature is a null-checked read of it.</summary>
    [StaticAddress("48 8B 0D ?? ?? ?? ?? 48 85 C9 0F 84 ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 85 C0 0F 84 ?? ?? ?? ?? 0F 57 C0 0F 11 45 A0", 3, isPointer: true)]
    public static partial GameContext* Instance();

    /// <summary>The match settings of the current game mode context, or null (+5A1EFE0; resolved through a call
    /// site).</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B F8 48 85 C0 74 49 0F BE 5B 18", 1)]
    public partial Match.MatchSettings* GetMatchSettings();

    /// <summary>The battle event hub of the current game mode context, or null (+5A1F520).</summary>
    [MemberFunction("40 53 48 83 EC 20 48 8B D9 E8 ?? ?? ?? ?? 48 85 C0 74 12 48 8B CB E8 ?? ?? ?? ?? 48 8B 40 10")]
    public partial BattleEventHub* GetBattleHub();

    /// <summary>Sets or clears one of the <see cref="PauseFlags"/> and tells the game about it (+5A2DAE0 in 3.03.05). A flag is
    /// only on or off: whoever clears it, clears it for everyone.</summary>
    /// <param name="bit">The flag's bit number: 1 for <see cref="GamePauseFlags.Menu"/>.</param>
    /// <param name="isPaused">Whether to set it.</param>
    [MemberFunction("44 0F B6 CA 4C 8B D1 41 8B C1 48 C1 E8 05")]
    public partial void SetPauseFlag(byte bit, bool isPaused);

    /// <summary>Which DLC fighters the player has the licence for.</summary>
    [FieldOffset(0x30)] public Data.FighterLicences* FighterLicences;

    /// <summary>Arcade's state. It exists in every mode.</summary>
    [FieldOffset(0x40)] public Flow.ArcadeState* Arcade;

    /// <summary>The player is in Practice waiting for an online match.</summary>
    [FieldOffset(0x12A)] public bool IsWaitingForMatch;

    /// <summary>What the game is paused for now. Change it with <see cref="SetPauseFlag"/>.</summary>
    [FieldOffset(0x1558)] public GamePauseFlags PauseFlags;

    /// <summary>When set, the battle scene skips <see cref="BattleModule.UpdateFrame"/> (the battle is paused).</summary>
    [FieldOffset(0x15AC)] public bool IsBattlePaused;
}

/// <summary><see cref="GameContext.PauseFlags"/>. The game uses other bits too, which are not mapped.</summary>
[Flags]
public enum GamePauseFlags : uint
{
    None = 0,

    /// <summary>A menu pauses the game, such as the pause menu or the Practice menu.</summary>
    Menu = 1 << 1,
}
