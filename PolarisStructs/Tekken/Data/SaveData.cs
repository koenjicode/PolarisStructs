namespace PolarisStructs.Tekken.Data;

/// <summary>The player's save data. Only the fields Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x11A194)]
public unsafe partial struct SaveData
{
    /// <summary>The save data, or null before the game creates it (global at +9BDC510).</summary>
    [StaticAddress("48 8B 05 ?? ?? ?? ?? 0F B6 F2", 3, isPointer: true)]
    public static partial SaveData* Instance();

    /// <summary>The unlock bits of every item in the game.</summary>
    [FieldOffset(0x1B68)] public UnlockBits Unlocks;

    /// <summary>Saved Arcade difficulty: 1 easy, 2 normal, 3 hard (one more than
    /// <see cref="Flow.ArcadeState.Difficulty"/>).</summary>
    [FieldOffset(0x11A190)] public int ArcadeDifficulty;
}

/// <summary>The unlock bits in <see cref="SaveData"/>. The name is ours; the two bit arrays are not mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct UnlockBits
{
    /// <summary>The <see cref="GetState"/> of a locked item. Unlocked items return 0 or 2.</summary>
    public const int Locked = 1;

    /// <summary>State of an unlock ID (+5A57950). ID 0 is always unlocked.</summary>
    [MemberFunction("48 89 5C 24 08 44 8B C2")]
    public partial int GetState(uint unlockId);
}
