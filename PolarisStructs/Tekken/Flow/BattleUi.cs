using PolarisStructs.Unreal.Core;

namespace PolarisStructs.Tekken.Flow;

/// <summary>The offline pause menu (<c>kamui::ui::PauseMenuImpl</c>).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x168)]
public unsafe partial struct PauseMenu
{
    /// <summary>Which list of entries to show: 9 Arcade, 10 Versus, 11 Versus against a CPU.</summary>
    [FieldOffset(0x80)] public int MenuType;

    /// <summary>Sets <see cref="MenuType"/> (+5F35DE0, vtable +0x18). The pause watcher (+5CDA1B0) calls it with the type
    /// for <see cref="Match.MatchSettings.MatchType"/> right before it opens the menu.</summary>
    [MemberFunction("40 53 48 83 EC 30 48 8B 41 78 48 8B D9")]
    public partial void SetMenuType(int menuType);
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
}
