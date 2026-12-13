namespace PolarisStructs.Unreal.Core;

/// <summary>Unreal's dynamic array: a heap buffer, its element count and its capacity.</summary>
/// <remarks>Read-only view: growing or freeing it needs the engine allocator, which is not mapped. Sequential on
/// purpose: .NET refuses to load a generic type with explicit layout.</remarks>
[StructLayout(LayoutKind.Sequential)]
public unsafe struct TArray<T> where T : unmanaged
{
    public T* Data;
    public int Num;
    public int Max;

    public readonly Span<T> AsSpan() => Data == null || Num <= 0 ? Span<T>.Empty : new Span<T>(Data, Num);

    public readonly ref T this[int index]
    {
        get
        {
            if ((uint)index >= (uint)Num)
                throw new IndexOutOfRangeException();
            return ref Data[index];
        }
    }
}

/// <summary>Unreal's string: a null-terminated UTF-16 <see cref="TArray{T}"/>, where Num counts the terminator.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe struct FString
{
    [FieldOffset(0x0)] public TArray<char> Chars;

    public override readonly string ToString() =>
        Chars.Data == null || Chars.Num <= 1 ? string.Empty : new string(Chars.Data, 0, Chars.Num - 1);
}
