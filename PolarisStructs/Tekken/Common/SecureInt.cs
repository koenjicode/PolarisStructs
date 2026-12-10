namespace PolarisStructs.Tekken.Common;

/// <summary>Obfuscated signed 28-bit integer the game uses for HP, gauges and other values cheats would target.
/// The name is ours; the game has no type info for it.</summary>
/// <remarks>
/// Read-only here. Every simulated frame the game checks these values on each player and reports a mismatch, so
/// writing one needs to keep the related values consistent (see the Ghidra notes, <c>secure_int.md</c>).
/// </remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct SecureInt
{
    /// <summary>Value XOR a rotated pad (bits 0..27) plus a checksum nibble (bits 28..31).</summary>
    [FieldOffset(0x0)] public uint Key;

    /// <summary>Random pad the value is encoded with.</summary>
    [FieldOffset(0x8)] public long Pad;

    /// <summary>The game's own decoder (+180DA30 in the build with PE timestamp 1794591136). Returns 0 when the
    /// checksum is bad.</summary>
    [MemberFunction("48 89 5C 24 08 57 48 83 EC 20 48 8B 59 08 8B 39")]
    public partial int Decode();

    /// <summary>The decoded value.</summary>
    public int Value => Decode();

    /// <summary>The decoded value read as 16.16 fixed point, which is how HP is stored.</summary>
    public float FixedValue => Decode() / 65536f;
}
