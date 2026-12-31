namespace PolarisStructs.Tekken.Flow;

/// <summary>The menu that is open or can be opened in Practice. The game has three classes for it, so only
/// what they share is here.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct PracticeMenu
{
    /// <summary>The menu, or null outside Practice. The global is at +9BF5638 in 3.03.05. The signature is a read of it in the
    /// constructor of the scene that waits for an online match (+5CDFF44).</summary>
    [StaticAddress("48 8B 1D ?? ?? ?? ?? E8 ?? ?? ?? ?? 83 38 00 75 ?? C6 87 68 02 00 00 00", 3, isPointer: true)]
    public static partial PracticeMenu* Instance();

    /// <summary>Whether the menu is open (vtable +0xA0). While it is, the game stops looking for an online match, and starts
    /// again once the menu closes.</summary>
    [VirtualFunction(20)]
    public partial bool IsOpen();
}
