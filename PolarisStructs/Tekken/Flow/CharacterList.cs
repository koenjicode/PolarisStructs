namespace PolarisStructs.Tekken.Flow;

/// <summary>The character list of the Quick Select panel (<c>WBP_UI_QuickSelect_CS</c>), with a cursor for each side. Create one,
/// <see cref="Load"/> it, wait while it <see cref="IsLoading"/>, then <see cref="Open"/> it and start a cursor with
/// <see cref="StartSide"/>. It closes itself once every started cursor is done. It updates itself on the game's task system and
/// changes nothing outside itself. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public unsafe partial struct CharacterList
{
    /// <summary>Menu pad slot that follows whoever is using the menus. The game passes it to <see cref="StartSide"/>.</summary>
    public const int MenuPad = 3;

    /// <summary>Creates a list (+6017590), through its call in the Quick Select panel.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B 53 18 48 8D 4B 10 48 8B F8 48 8D 05 ?? ?? ?? ?? 48 89 44 24 20 48 89 7C 24 28 48 3B 53 20 74 0F 0F 10 44 24 20 0F 11 02 48 83 43 18 10 EB 0A 4C 8D 44 24 20 E8 ?? ?? ?? ?? 8B 53 78")]
    public static partial CharacterList* Create();

    /// <summary>Destructor. Also removes the widget, whatever the list is doing.</summary>
    [VirtualFunction(0)]
    public partial void Destroy(bool free);

    /// <summary>Starts loading the widget (+5FB03B0). The game always passes 1.</summary>
    [VirtualFunction(1)]
    public partial void Load(int mode);

    /// <summary>Shows the list (+5FB3E20).</summary>
    [VirtualFunction(4)]
    public partial void Open(bool unknown);

    /// <summary>Whether the widget is not ready yet (+5FAE4C0).</summary>
    [VirtualFunction(7)]
    public partial bool IsLoading();

    /// <summary>Whether the closing animation is playing (+5FAE530).</summary>
    [VirtualFunction(8)]
    public partial bool IsClosing();

    /// <summary>Whether the list has closed after a choice or a cancel (+5FAE4B0).</summary>
    [VirtualFunction(10)]
    public partial bool HasClosed();

    /// <summary>Whether this side (0 or 1) went back instead of choosing.</summary>
    [VirtualFunction(11)]
    public partial bool IsCancelled(byte side);

    /// <summary>The fighter ID this side chose; 0xFF before that.</summary>
    [VirtualFunction(13)]
    public partial int GetFighterId(byte side);

    /// <summary>Starts a side's cursor on a fighter (+5FA52D0), or on the first one when the fighter is not in the list.</summary>
    [VirtualFunction(14)]
    public partial void StartSide(byte side, int fighterId, int padSlot);

    /// <summary>Sets the widget's layer (+5FB2BA0). Call it before <see cref="Load"/>.</summary>
    [VirtualFunction(15)]
    public partial void SetZOrder(int zOrder);

    /// <summary>Sets where the list is on the screen (+5FB0F30): 1 is the centre. Call it before <see cref="Open"/>.</summary>
    [VirtualFunction(16)]
    public partial void SetLayout(int layout);
}
