namespace PolarisStructs.Unreal.Core;

/// <summary>An interned name: an index into <see cref="FNamePool"/> plus an instance number.</summary>
/// <remarks>Tekken 8 does not keep a separate display index (no case-preserving names), so this is 8 bytes.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct FName : IEquatable<FName>
{
    [FieldOffset(0x0)] public uint ComparisonIndex;

    /// <summary>0 for no number; otherwise the number shown after an underscore, plus one.</summary>
    [FieldOffset(0x4)] public uint Number;

    public readonly bool IsNone => ComparisonIndex == 0 && Number == 0;

    /// <summary>Constructs the name in place from a UTF-16 string, adding it to the pool if needed.</summary>
    /// <remarks>+3010050 in the build with PE timestamp 1794591136.</remarks>
    [MemberFunction("40 53 48 83 EC 30 45 33 D2 48 89 54 24 20 48 8B D9 48 8B C2 48 85 D2 74 2C")]
    public partial FName* Ctor(char* name, int number);

    /// <summary>Returns the name for <paramref name="text"/>, adding it to the pool if needed. A trailing
    /// "_123" is kept as part of the text; set <see cref="Number"/> yourself for numbered names.</summary>
    public static FName FromString(string text)
    {
        var name = default(FName);
        fixed (char* p = text)
            name.Ctor(p, 0);
        return name;
    }

    /// <summary>The name's text, read from the pool.</summary>
    public override readonly string ToString()
    {
        var text = FNamePool.Instance()->GetText(ComparisonIndex);
        return Number == 0 ? text : $"{text}_{Number - 1}";
    }

    public readonly bool Equals(FName other) => ComparisonIndex == other.ComparisonIndex && Number == other.Number;

    public override readonly bool Equals(object? obj) => obj is FName other && Equals(other);

    public override readonly int GetHashCode() => HashCode.Combine(ComparisonIndex, Number);

    public static bool operator ==(FName left, FName right) => left.Equals(right);

    public static bool operator !=(FName left, FName right) => !left.Equals(right);
}
