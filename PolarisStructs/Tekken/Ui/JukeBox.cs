using PolarisStructs.Unreal.Core;
using PolarisStructs.Unreal.CoreUObject;

namespace PolarisStructs.Tekken.Ui;

/// <summary>Base of the game's widgets, <c>UPolarisUserWidget</c>. Only the members Hemisphere needs are mapped. The names of
/// the fields are ours.</summary>
[GenerateInterop]
[Inherits<UObject>]
[StructLayout(LayoutKind.Explicit, Size = 0x288)]
public unsafe partial struct PolarisUserWidget
{
    /// <summary>How <see cref="Remove"/> takes the widget away. False for one that was added to the viewport itself.</summary>
    [FieldOffset(0x280)] public bool IsInActor;

    /// <summary>The game sets it on every widget it adds to the viewport. Meaning not mapped.</summary>
    [FieldOffset(0x282)] public bool IsManaged;

    /// <summary>The game's way to take a widget off the screen for good (+2EA9830).</summary>
    [MemberFunction("40 56 48 83 EC 30 80 B9 81 02 00 00 00 48 8B F1")]
    public partial void Remove();
}

/// <summary>A row of the song list in the Jukebox's widget, the game's <c>JukeBoxBGM</c>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public struct JukeBoxBgm
{
    [FieldOffset(0x0)] public int Index;
    [FieldOffset(0x4)] public int BgmId;
    [FieldOffset(0x8)] public FString BgmTextId;

    /// <summary>It is the song of the My List row being edited.</summary>
    [FieldOffset(0x18)] public bool Equipped;
    [FieldOffset(0x19)] public bool Store;
    [FieldOffset(0x1A)] public bool Playing;
    [FieldOffset(0x1B)] public bool Unlocked;
    [FieldOffset(0x1C)] public bool NewMark;
}

/// <summary>A series tab of the song list in the Jukebox's widget, the game's <c>JukeBoxSeriesTab</c>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x28)]
public unsafe struct JukeBoxSeriesTab
{
    [FieldOffset(0x0)] public int Index;

    /// <summary>The logo, a <c>UTexture2D</c>.</summary>
    [FieldOffset(0x8)] public UObject* Thumbnail;
    [FieldOffset(0x10)] public FString TextId;
    [FieldOffset(0x20)] public bool NewMark;
}
