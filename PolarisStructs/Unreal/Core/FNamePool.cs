using System.Text;

namespace PolarisStructs.Unreal.Core;

/// <summary>The global name table every <see cref="FName"/> indexes into. Only the entry allocator at the start
/// is mapped.</summary>
/// <remarks>
/// Entries live in blocks of 64 KiB. A name's comparison index is <c>block &lt;&lt; 16 | offset / 2</c>. Each entry
/// starts with a 16-bit header: bit 0 = UTF-16, bits 6..15 = length in characters; the characters follow.
/// The header layout is the stock UE 5.2 one and still has to be confirmed in game.
/// </remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10010)]
public unsafe partial struct FNamePool
{
    public const int BlockCount = 8192;
    private const int Stride = 2;

    /// <summary>The pool (UE's <c>NamePoolData</c>), +99BC380 in the build with PE timestamp 1794591136.</summary>
    [StaticAddress("48 8D 05 ?? ?? ?? ?? E9 ?? ?? ?? ?? 4D 85 C0", 3)]
    public static partial FNamePool* Instance();

    [FieldOffset(0x8)] public uint CurrentBlock;
    [FieldOffset(0xC)] public uint CurrentByteCursor;
    [FieldOffset(0x10)] public fixed ulong Blocks[BlockCount];

    /// <summary>Address of the entry for a comparison index, or null if its block is not allocated.</summary>
    public byte* GetEntry(uint comparisonIndex)
    {
        var block = comparisonIndex >> 16;
        if (block > CurrentBlock || block >= BlockCount)
            return null;
        var start = (byte*)Blocks[block];
        return start == null ? null : start + (comparisonIndex & 0xFFFF) * Stride;
    }

    /// <summary>The text of a comparison index, without the instance number. Empty if it is not valid.</summary>
    public string GetText(uint comparisonIndex)
    {
        var entry = GetEntry(comparisonIndex);
        if (entry == null)
            return string.Empty;

        var header = *(ushort*)entry;
        var length = header >> 6;
        var data = entry + 2;
        return (header & 1) != 0
            ? new string((char*)data, 0, length)
            : Encoding.Latin1.GetString(data, length);
    }
}
