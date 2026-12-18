namespace PolarisStructs.Tekken.Battle;

/// <summary>One "extra property" of a move: an effect the move fires, such as healing, self damage or a status. The name is
/// ours; the size is not known, the handler reads the first 0xC bytes.</summary>
/// <remarks>From static analysis of the build with PE timestamp 1796739071 (3.03.05): the handler (+1899370) switches on
/// <see cref="Id"/> − 0x8001 through a jump table (+18AAD94, 0x7FF entries). The game also calls it outside movesets, with a
/// property it builds on the stack and the other arguments zero (+5D911DF in 3.03).</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct ExtraProperty
{
    /// <summary>What the property does. Bit 15 must be set (0x8000 and up) for the switch.</summary>
    [FieldOffset(0x0)] public uint Id;

    /// <summary>The property's parameter. Some cases read it as a signed 16-bit value.</summary>
    [FieldOffset(0x4)] public int Value;

    /// <summary>A second parameter a few cases read (the damage cases copy it to Player +0x1044).</summary>
    [FieldOffset(0x8)] public int Value2;

    /// <summary>Applies one property to a fighter (+1899370), as a move would. Battle only, on the game thread.</summary>
    /// <param name="player">The fighter the property runs on; its opponent is Player +0x3B78.</param>
    /// <param name="property">The property.</param>
    /// <param name="flag1">Unknown; the game passes false outside movesets.</param>
    /// <param name="flag2">Unknown; the game passes false outside movesets.</param>
    /// <param name="context">Unknown pointer; the game passes null outside movesets.</param>
    /// <param name="flag3">Unknown; the game passes false outside movesets.</param>
    [MemberFunction("40 55 53 56 57 41 54 41 56 41 57 48 8D AC 24 ?? ?? ?? ?? B8 ?? ?? 00 00 E8 ?? ?? ?? ?? 48 2B E0 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 ?? ?? 00 00 44 8B 3A 41 0F B6 D9")]
    public static partial void Apply(Player* player, ExtraProperty* property, bool flag1, bool flag2, void* context, bool flag3);
}
