namespace PolarisStructs.Tekken.Flow;

/// <summary>The game's general dialog: an optional text and a list of entries, such as Arcade's menu after a lost match and
/// most Yes / No questions. The dialog launcher shows its requests with it too. Create one, add the entries, <see cref="Open"/> it, and <see cref="Destroy"/> it once
/// <see cref="IsDecided"/>. It updates itself on the game's task system. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x148)]
public unsafe partial struct ListDialog
{
    /// <summary>Creates a dialog (+6016480). The game passes 0 for an ordinary one.</summary>
    [MemberFunction("40 53 48 83 EC 20 8B D9 B9 48 01 00 00 E8 ?? ?? ?? ?? 48 89 44 24 38 48 85 C0 74 11 8B D3 48 8B C8 E8 ?? ?? ?? ?? 90 48 83 C4 20 5B C3 33 C0")]
    public static partial ListDialog* Create(int kind);

    /// <summary>Destructor. Also removes the widget when the dialog is still open.</summary>
    [VirtualFunction(0)]
    public partial void Destroy(bool free);

    /// <summary>Sets the text above the entries (+5E870D0). Copies the ID.</summary>
    [VirtualFunction(4)]
    public partial void SetText(byte* textId);

    /// <summary>Adds an entry (+5E86390). Copies the ID. The game always passes 0, -1 and true for the last three.</summary>
    [VirtualFunction(8)]
    public partial void AddEntry(byte* textId, int index, int unknown1, int unknown2, bool isTextId);

    /// <summary>Opens the dialog (+5E83F30). The game passes false, 3 and true.</summary>
    [VirtualFunction(14)]
    public partial void Open(bool unknown1, int unknown2, bool unknown3);

    /// <summary>Closes the open dialog without a pick (+5E86570). It plays its closing animation; <see cref="IsDecided"/> is
    /// true after it. The only way to close a dialog without entries, which takes no input.</summary>
    [VirtualFunction(15)]
    public partial void Close();

    /// <summary>The entry the cursor is on, which is the picked one once <see cref="IsDecided"/> (+1299770).</summary>
    [VirtualFunction(21)]
    public partial int GetCursor();

    [VirtualFunction(22)]
    public partial void SetCursor(int index);

    /// <summary>Whether the dialog has closed (+1686750).</summary>
    [VirtualFunction(25)]
    public partial bool IsDecided();

    /// <summary>Whether the player closed the dialog with the cancel button (+5E81940).</summary>
    [VirtualFunction(27)]
    public partial bool IsCancelled();

    /// <summary>Whether the cancel button closes the dialog (+5E86550). Off by default.</summary>
    [VirtualFunction(36)]
    public partial void SetCancelEnabled(bool isEnabled);

    /// <summary>Leaves out the widget's background (+5E7D9A0), as Arcade does after a match.</summary>
    [VirtualFunction(44)]
    public partial void HideBackground();
}
