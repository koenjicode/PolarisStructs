using PolarisStructs.Tekken.Data;
using PolarisStructs.Unreal.CoreUObject;

namespace PolarisStructs.Tekken.Flow;

/// <summary>The game's text entry dialog, used for the session name of Player Match. <see cref="Create"/> also opens it: a task
/// loads the widget, <c>WBP_UI_PM_SessionName</c>, and shows it. Wait for <see cref="HasClosed"/>, read the result and
/// <see cref="Destroy"/> it. The title and the limits are in the widget's Blueprint. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x60)]
public unsafe partial struct TextInputDialog
{
    /// <summary>Whether the player confirmed the text. Valid once <see cref="HasClosed"/>.</summary>
    [FieldOffset(0x28)] public bool IsConfirmed;

    /// <summary>Set when the widget has closed.</summary>
    [FieldOffset(0x29)] public bool HasClosed;

    /// <summary>The widget, a <see cref="TextInputWidget"/>. Empty while it loads.</summary>
    [FieldOffset(0x58)] public FWeakObjectPtr Widget;

    /// <summary>Creates and opens a dialog (+6017870).</summary>
    [MemberFunction("48 83 EC 28 B9 60 00 00 00 E8 ?? ?? ?? ?? 48 89 44 24 30 48 85 C0 74 0E 48 8B C8 E8 ?? ?? ?? ?? 90 48 83 C4 28 C3 33 C0 48 83 C4 28 C3 CC CC CC 48 83 EC 28 B9 80 00 00 00")]
    public static partial TextInputDialog* Create();

    /// <summary>Destructor (+5FBE380). Also removes the widget.</summary>
    [VirtualFunction(0)]
    public partial void Destroy(bool free);

    /// <summary>The text, filled in when the widget closes.</summary>
    [VirtualFunction(4)]
    public partial StdString* GetText();
}

/// <summary>The widget of a <see cref="TextInputDialog"/>, <c>UPolarisUMGSessionNameDialog</c>. Only the member Hemisphere needs
/// is mapped.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x340)]
public struct TextInputWidget
{
    /// <summary>The function that tells the dialog that the widget has closed. The widget skips it when it is 0.</summary>
    [FieldOffset(0x300)] public nint OnClose;
}
