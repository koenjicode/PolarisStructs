using PolarisStructs.Unreal.CoreUObject;

namespace PolarisStructs.Tekken.Flow;

/// <summary>The game's menu at the end of a match (Rematch, Select Character and so on), and Arcade's win window. Only the
/// members Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x128)]
public unsafe partial struct ResultMenu
{
    /// <summary>The menu, or null when there is none (global at +9BE3150). Read in Versus's menu function (+5C68FC0).</summary>
    [StaticAddress("48 8B 1D ?? ?? ?? ?? 48 89 44 24 20 48 89 5C 24 28", 3, isPointer: true)]
    public static partial ResultMenu* Instance();

    /// <summary>The widget, <c>WBP_UI_Result_S3</c>, a <c>UPolarisUMGResultNew</c>. Empty while it loads.</summary>
    [FieldOffset(0xE8)] public FWeakObjectPtr Widget;
}
