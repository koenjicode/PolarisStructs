namespace PolarisStructs.Tekken.Battle;

/// <summary>The game's global context: game modes, the battle event hub and the battle pause flag. The name is
/// ours (no type info).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x15B0)]
public unsafe partial struct GameContext
{
    /// <summary>The context, or null before the game creates it. The global is at +9BDC458 in the build with PE
    /// timestamp 1794591136.</summary>
    [StaticAddress("48 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B 5D 6F", 3, isPointer: true)]
    public static partial GameContext* Instance();

    /// <summary>When set, the battle scene skips <see cref="BattleModule.UpdateFrame"/> (the battle is paused).</summary>
    [FieldOffset(0x15AC)] public bool IsBattlePaused;
}
