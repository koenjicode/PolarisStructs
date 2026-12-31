namespace PolarisStructs.Tekken.Battle;

/// <summary>The objects that pass battle events on to the HUD, held by the game mode context (built by
/// +5AB5DE0).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe partial struct BattleEventHub
{
    /// <summary>Passes counter hits, punishments, combos and damage on to the in-battle status display.</summary>
    [FieldOffset(0x38)] public BattleStatusEvents* Status;
}

/// <summary>What <see cref="BattleEventHub"/> passes the events with (vtable +8594B20, built by +5A98760). Each of its
/// functions checks <see cref="IsEnabled"/> first.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct BattleStatusEvents
{
    /// <summary>Whether the display gets the events. It starts off; some modes, such as Character Episodes, leave it
    /// off.</summary>
    [FieldOffset(0x8)] public bool IsEnabled;
}
