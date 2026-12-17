namespace PolarisStructs.Tekken.Battle;

/// <summary>The game's global context: game modes, the battle event hub and the battle pause flag. The name is
/// ours (no type info).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x15B0)]
public unsafe partial struct GameContext
{
    /// <summary>The context, or null before the game creates it. The global is at +9BEFCE8 in 3.03.05 (PE timestamp
    /// 1796739071; +9BDC458 in 3.03). The pattern is a null-checked read of it, unique in both builds.</summary>
    [StaticAddress("48 8B 0D ?? ?? ?? ?? 48 85 C9 0F 84 ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 85 C0 0F 84 ?? ?? ?? ?? 0F 57 C0 0F 11 45 A0", 3, isPointer: true)]
    public static partial GameContext* Instance();

    /// <summary>The match settings of the current game mode context, or null (+5A1EFE0; resolved through a call
    /// site).</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B F8 48 85 C0 74 49 0F BE 5B 18", 1)]
    public partial Match.MatchSettings* GetMatchSettings();

    /// <summary>The battle event hub of the current game mode context, or null (+5A1F520).</summary>
    [MemberFunction("40 53 48 83 EC 20 48 8B D9 E8 ?? ?? ?? ?? 48 85 C0 74 12 48 8B CB E8 ?? ?? ?? ?? 48 8B 40 10")]
    public partial BattleEventHub* GetBattleHub();

    /// <summary>Which DLC fighters the player has the licence for.</summary>
    [FieldOffset(0x30)] public Data.FighterLicences* FighterLicences;

    /// <summary>Arcade's state. It exists in every mode.</summary>
    [FieldOffset(0x40)] public Flow.ArcadeState* Arcade;

    /// <summary>When set, the battle scene skips <see cref="BattleModule.UpdateFrame"/> (the battle is paused).</summary>
    [FieldOffset(0x15AC)] public bool IsBattlePaused;
}
