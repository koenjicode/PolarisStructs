using PolarisStructs.Unreal.Core;

namespace PolarisStructs.Tekken.Flow;

/// <summary>The offline pause menu (<c>kamui::ui::PauseMenuImpl</c>).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x168)]
public unsafe partial struct PauseMenu
{
    /// <summary>Which list of entries to show: 9 Arcade, 10 Versus, 11 Versus against a CPU.</summary>
    [FieldOffset(0x80)] public int MenuType;

    /// <summary>The ID of the entry that was picked last.</summary>
    [FieldOffset(0x88)] public int DecidedItem;

    /// <summary>How many entries the menu has.</summary>
    [FieldOffset(0x94)] public int EntryCount;

    /// <summary>The index of the entry under the cursor.</summary>
    [FieldOffset(0x9C)] public int Cursor;

    /// <summary>Whether the menu is on screen.</summary>
    [FieldOffset(0xAB)] public bool IsOpen;

    /// <summary>The head of the <c>std::map</c> with the entries for each menu type. It is this menu's own copy, made when the
    /// battle starts, and the menu reads it each time it opens.</summary>
    [FieldOffset(0x128)] public PauseMenuListNode* Lists;

    /// <summary>Constructor (+5F2F300 in 3.03.05). It needs 0x168 bytes from the game's allocator, and starts loading the menu's
    /// widget on the task system. The new menu has no lists; the game copies its own in with vtable +0x8, during a battle.</summary>
    [MemberFunction("48 89 4C 24 08 53 55 56 57 41 54 41 56 41 57 48 83 EC 50 4C 8B F1 E8 ?? ?? ?? ?? 90 48 8D 05 ?? ?? ?? ?? 49 89 06 49 8D B6 38 01 00 00")]
    public partial void Ctor();

    /// <summary>Destructor. Also removes the widget.</summary>
    [VirtualFunction(0)]
    public partial void Destroy(bool free);

    // vtable +0x10 shows the menu and returns once it has closed: void Open(fiber*). Only for a function that runs as a GameTask.

    /// <summary>Sets <see cref="MenuType"/> (+5F35DE0, vtable +0x18). The pause watcher (+5CDA1B0) calls it with the type
    /// for <see cref="Match.MatchSettings.MatchType"/> right before it opens the menu.</summary>
    [MemberFunction("40 53 48 83 EC 30 48 8B 41 78 48 8B D9")]
    public partial void SetMenuType(int menuType);

    /// <summary>The entries for a menu type, or null when the menu has none for it.</summary>
    public PauseMenuListNode* FindList(int menuType)
    {
        if (Lists == null)
        {
            return null;
        }

        var node = Lists->Parent;
        while (!node->IsNil && node->MenuType != menuType)
        {
            node = menuType < node->MenuType ? node->Left : node->Right;
        }

        return node->IsNil ? null : node;
    }
}

/// <summary>An entry in a list of the <see cref="PauseMenu"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public struct PauseMenuEntry
{
    /// <summary>The key of its <see cref="PauseMenuItemNode"/>. The menu skips an entry whose item doesn't exist.</summary>
    [FieldOffset(0x0)] public int ItemId;

    [FieldOffset(0x4)] public bool IsEnabled;
}

/// <summary>A node of <see cref="PauseMenu.Lists"/>: <c>std::map&lt;int, std::vector&lt;PauseMenuEntry&gt;&gt;</c>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe struct PauseMenuListNode
{
    [FieldOffset(0x00)] public PauseMenuListNode* Left;
    [FieldOffset(0x08)] public PauseMenuListNode* Parent;
    [FieldOffset(0x10)] public PauseMenuListNode* Right;

    /// <summary>True for the head, which also ends every branch.</summary>
    [FieldOffset(0x19)] public bool IsNil;

    [FieldOffset(0x20)] public int MenuType;

    // std::vector; the buffer comes from the game's allocator.
    [FieldOffset(0x28)] public PauseMenuEntry* First;
    [FieldOffset(0x30)] public PauseMenuEntry* Last;
    [FieldOffset(0x38)] public PauseMenuEntry* End;
}

/// <summary>A node of the table with every entry a pause menu can have, a global <c>std::map</c> (+9BE1D38) that the game
/// fills once at startup.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0xC8)]
public unsafe struct PauseMenuItemNode
{
    [FieldOffset(0x00)] public PauseMenuItemNode* Left;
    [FieldOffset(0x08)] public PauseMenuItemNode* Parent;
    [FieldOffset(0x10)] public PauseMenuItemNode* Right;
    [FieldOffset(0x19)] public bool IsNil;
    [FieldOffset(0x20)] public int ItemId;

    /// <summary>The text ID of the label, a <c>std::string</c>.</summary>
    [FieldOffset(0x28)] public fixed byte Label[0x20];

    /// <summary>The implementation of a <c>std::function&lt;void(PauseMenu*)&gt;</c> (which starts at +0x48), called when the
    /// entry is picked. It must not be null.</summary>
    [FieldOffset(0x80)] public nint OnDecided;

    /// <summary>The implementation of a <c>std::function&lt;bool(TaskBase*, PauseMenu*, ObjectCreator&amp;)&gt;</c> (which starts
    /// at +0x88), called in the menu's fiber once the menu has slid away. True closes the menu, false brings it back.</summary>
    [FieldOffset(0xC0)] public nint Action;
}

/// <summary>The HUD of a battle. Only the fields Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x198)]
public unsafe partial struct BattleHud
{
    /// <summary>Weak object pointer to the HUD widget (<c>WBP_UI_HUD_S2</c>).</summary>
    [FieldOffset(0x190)] public long Widget;

    /// <summary>Creates the widget and fills it (+5EBE3C0, vtable +0x160).</summary>
    [MemberFunction("48 8B C4 48 89 58 10 48 89 70 18 48 89 78 20 55 41 54 41 55 41 56 41 57 48 8D A8 F8 FD FF FF 48 81 EC E0 02 00 00 0F 29 70 C8 0F 29 78 B8 44 0F 29 40 A8 48 8B 05")]
    public partial void CreateWidget();
}

/// <summary>The HUD widget of <see cref="BattleHud.Widget"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct BattleHudWidget
{
    /// <summary>Shows the "Stage 1" text (+2C74EB0, widget function <c>SetStage</c>). Takes a text ID: Arcade passes
    /// <c>TEXT_000_UI_ARCADE_021</c> and up, and <c>TEXT_000_UI_ARCADE_049</c> for the last match.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 90 48 8B 4D E0 48 85 C9 74 06 E8 ?? ?? ?? ?? 90 48 8B 0D", 1)]
    public partial void SetStage(FString* textId);

    /// <summary>Shows or hides the game's version text (+2C75110, widget function <c>SetVersionVisibility</c>), through its
    /// call where the HUD is set up. The HUD hides it for "Hide Version Info In Battle".</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 49 8B CF E8 ?? ?? ?? ?? 48 8B D8 48 8D 54 24 48", 1)]
    public partial void SetVersionVisibility(bool visible);
}

/// <summary>Battle UI checks that are not tied to an object. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x1)]
public unsafe partial struct BattleUiChecks
{
    /// <summary>Whether the button help of the battle should be hidden now (+6030210): the player's "Hide Button Help
    /// During Matches", with Tournament Settings on and outside a list of modes. Many screens call it.</summary>
    [MemberFunction("48 83 EC 28 48 8B 0D ?? ?? ?? ?? 80 B9 B0 A1 11 00 00")]
    public static partial bool ShouldHideButtonHelp();
}
