namespace PolarisStructs.Unreal.Core;

/// <summary>An event that Blueprints can bind to: the list of bound functions.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct FMulticastScriptDelegate
{
    [FieldOffset(0x00)] public void* InvocationList;
    [FieldOffset(0x08)] public int Num;

    /// <summary>Calls every bound function with a parameter block laid out like the event's parameters. Does nothing when
    /// nothing is bound. Every Blueprint event in the game goes through it. +0B6D750 in the build with PE timestamp
    /// 1794591136.</summary>
    [MemberFunction("48 89 5C 24 18 48 89 6C 24 20 56 57 41 54 41 56 41 57 48 81 EC 80 00 00 00 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 44 24 70 4C 8B FA")]
    public partial void Broadcast(void* parameters);
}
