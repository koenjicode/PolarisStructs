namespace PolarisStructs.Unreal.Engine;

/// <summary>The engine's main loop object (UE's <c>GEngineLoop</c>). Only <see cref="Tick"/> is mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct FEngineLoop
{
    /// <summary>Runs one engine frame on the game thread (+A62800 in the build with PE timestamp 1794591136).</summary>
    [MemberFunction("48 8B C4 48 89 48 08 55 57 41 57 48 8D A8 E8 FE FF FF")]
    public partial void Tick();
}
