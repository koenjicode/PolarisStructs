using PolarisStructs.Unreal.Core;

namespace PolarisStructs.Unreal.CoreUObject;

// Only the members PolarisStructs uses are mapped. Struct sizes cover the mapped fields, not the engine's full size,
// so do not embed these types or index arrays of them.

/// <summary>Reflected member (function, enum, struct) of a class.</summary>
[GenerateInterop(isInherited: true)]
[Inherits<UObject>]
[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public unsafe partial struct UField
{
    [FieldOffset(0x28)] public UField* Next;
}

/// <summary>Reflected struct, class or function signature.</summary>
[GenerateInterop(isInherited: true)]
[Inherits<UField>]
[StructLayout(LayoutKind.Explicit, Size = 0x70)]
public unsafe partial struct UStruct
{
    /// <summary>Parent class or struct. +0x40, read by the game's <c>FindFunctionByName</c>.</summary>
    [FieldOffset(0x40)] public UStruct* SuperStruct;

    /// <summary>The bytecode of a Blueprint function; empty for a native one. +0x60, read by the game's
    /// <c>UObject::ProcessEvent</c> (+31A6970).</summary>
    [FieldOffset(0x60)] public TArray<byte> Script;
}

/// <summary>A class.</summary>
[GenerateInterop(isInherited: true)]
[Inherits<UStruct>]
[StructLayout(LayoutKind.Explicit, Size = 0x70)]
public unsafe partial struct UClass
{
    /// <summary>The function named <paramref name="name"/> on this class, or on its parents when
    /// <paramref name="includeSuper"/> is 1. Null if there is none. +30C5B80 in the build with PE timestamp
    /// 1794591136; it is what the game's <c>FindFunctionChecked</c> calls.</summary>
    [MemberFunction("48 89 54 24 10 53 55 56 57 41 57 48 83 EC 20 48 8B F1")]
    public partial UFunction* FindFunctionByName(FName name, int includeSuper);
}

/// <summary>A reflected function. Call it with <see cref="UObject.ProcessEvent"/>.</summary>
[GenerateInterop(isInherited: true)]
[Inherits<UStruct>]
[StructLayout(LayoutKind.Explicit, Size = 0x70)]
public unsafe partial struct UFunction;
