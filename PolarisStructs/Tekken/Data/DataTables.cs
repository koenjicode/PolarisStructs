using System.Text;
using PolarisStructs.Unreal.Core;

namespace PolarisStructs.Tekken.Data;

/// <summary>Index of a table in <see cref="DataTableManager"/>.</summary>
public enum DataTableId
{
    /// <summary><c>character_list.bin</c>, a <see cref="DataTable"/> of <see cref="FighterRow"/>.</summary>
    Fighters = 0x2,

    /// <summary><c>stage_list.bin</c>, a <see cref="DataTable"/> of <see cref="StageRow"/>.</summary>
    Stages = 0xE,

    /// <summary>The songs of the Jukebox, a <see cref="DataTable"/> of <see cref="SongRow"/>.</summary>
    Songs = 0x36,

    /// <summary>The series of the Jukebox, a <see cref="DataTable"/> of <see cref="SongSeriesRow"/>.</summary>
    SongSeries = 0x3F,
}

/// <summary>Holds the tables the game loads from <c>Binary/fbsdata</c>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct DataTableManager
{
    /// <summary>The manager, or null before the game creates it (global at +9BD9F18, read in +5BA0E00).</summary>
    [StaticAddress("40 53 48 83 EC 20 48 8B 0D ?? ?? ?? ?? 8B DA BA 02 00 00 00 E8 ?? ?? ?? ?? 48 85 C0 74 23 8B D3 48 8B C8 E8 ?? ?? ?? ?? 48 85 C0 74 14 48 83 C0 60", 9, isPointer: true)]
    public static partial DataTableManager* Instance();

    /// <summary>A table (+5956330), or null while it is not loaded.</summary>
    [MemberFunction("48 89 5C 24 08 48 89 74 24 18 89 54 24 10 57 48 83 EC 30 8B FA 48 8B F1 E8")]
    public partial DataTable* GetTable(int index);
}

/// <summary>A loaded table. The rows are a <c>std::vector</c>, whose row type depends on the table.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public unsafe struct DataTable
{
    [FieldOffset(0x20)] public byte* First;
    [FieldOffset(0x28)] public byte* Last;

    /// <summary>The rows; <typeparamref name="T"/> has to be the table's own row type.</summary>
    public readonly Span<T> Rows<T>() where T : unmanaged =>
        First == null ? Span<T>.Empty : new Span<T>(First, checked((int)((Last - First) / sizeof(T))));
}

/// <summary>MSVC's <c>std::string</c>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public unsafe struct StdString
{
    [FieldOffset(0x0)] private fixed byte _inline[16];
    [FieldOffset(0x0)] private byte* _heap;
    [FieldOffset(0x10)] public ulong Length;
    [FieldOffset(0x18)] public ulong Capacity;

    public override readonly string ToString()
    {
        fixed (byte* inline = _inline)
        {
            return Encoding.UTF8.GetString(Capacity >= 16 ? _heap : inline, checked((int)Length));
        }
    }
}

/// <summary>A row of <see cref="DataTableId.Fighters"/>. Only the fields Hemisphere needs are mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x140)]
public unsafe partial struct FighterRow
{
    /// <summary>What <see cref="GetCode"/> returns for an ID without a codename.</summary>
    public const string UnknownCode = "Unknown";

    [FieldOffset(0x0)] public int FighterId;

    /// <summary>The row's name in the file, such as <c>chr_0006</c>. Its number is not the fighter ID.</summary>
    [FieldOffset(0x8)] public StdString Name;

    /// <summary>Text ID of the full name; "NULL" for the story-only fighters.</summary>
    [FieldOffset(0x60)] public StdString FullNameTextId;

    /// <summary>Text ID of the short name most screens show; "NULL" for the story-only fighters.</summary>
    [FieldOffset(0xA0)] public StdString NameTextId;

    /// <summary>A fighter's three-letter codename, such as ANT (+5E45CF0), as a constant ASCII string.</summary>
    [MemberFunction("83 F9 ?? 0F 87 ?? ?? ?? ?? 48 63 C1 4C 8D 05 ?? ?? ?? ?? 41 0F B6 84 00 ?? ?? ?? ?? 41 8B 8C 80 ?? ?? ?? ?? 49 03 C8 FF E1 84 D2")]
    public static partial byte* GetCode(int fighterId, bool upperCase);
}

/// <summary>A row of <see cref="DataTableId.Stages"/>. Only the fields Hemisphere needs are mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x108)]
public unsafe partial struct StageRow
{
    [FieldOffset(0x0)] public int StageId;

    /// <summary>The row's name in the file, such as <c>stg_0100</c>.</summary>
    [FieldOffset(0x8)] public StdString Name;

    /// <summary>Text ID of the display name.</summary>
    [FieldOffset(0xA8)] public StdString NameTextId;

    /// <summary>A stage's key, such as Arena (+5BA3C00), as a constant ASCII string; empty for an unknown ID.</summary>
    /// <param name="unused">The game passes the <see cref="StageManager"/>; the function doesn't read it.</param>
    /// <param name="stageId">The stage.</param>
    [MemberFunction("81 FA FF 00 00 00 0F 84 ?? ?? ?? ?? 83 FA ?? 0F 87 ?? ?? ?? ?? 48 63 C2 48 8D 15 ?? ?? ?? ?? 0F B6 84 02")]
    public static partial byte* GetKey(void* unused, int stageId);
}

/// <summary>A row of <see cref="DataTableId.Songs"/>. Only the fields Hemisphere needs are mapped. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0xD8)]
public struct SongRow
{
    /// <summary>What <see cref="Sound.SoundManager.PlayBgm"/> takes.</summary>
    [FieldOffset(0x0)] public int BgmId;

    /// <summary>The <see cref="SongSeriesRow.SeriesId"/> it belongs to.</summary>
    [FieldOffset(0x4)] public sbyte SeriesId;

    /// <summary>For <see cref="UnlockBits.GetState"/>. 0 when the song is always unlocked.</summary>
    [FieldOffset(0x8)] public uint UnlockId;

    /// <summary>Text ID of the song's name.</summary>
    [FieldOffset(0x30)] public StdString NameTextId;
}

/// <summary>A row of <see cref="DataTableId.SongSeries"/>: one game of the series, as the Jukebox groups its songs. Only the
/// fields Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x90)]
public unsafe partial struct SongSeriesRow
{
    [FieldOffset(0x0)] public int SeriesId;

    /// <summary>Text ID of the series' name on the tabs of the song list.</summary>
    [FieldOffset(0x8)] public StdString NameTextId;

    /// <summary>Name of its logo in <c>/Game/UI/Rep_Texture/JB_Logo</c>, such as <c>T_UI_JB_Logo_TK7</c>.</summary>
    [FieldOffset(0x68)] public StdString LogoTexture;

    /// <summary>Whether the Jukebox leaves a row out (+5BA7080). It looks like a check for DLC.</summary>
    /// <param name="unused">The game passes its series manager; the function doesn't read it.</param>
    /// <param name="row">Index of the row.</param>
    [MemberFunction("48 89 5C 24 08 57 48 83 EC 20 48 8B 0D ?? ?? ?? ?? 8B DA BA 3F 00 00 00 E8 ?? ?? ?? ?? 48 8B F8 48 85 C0 74 58")]
    public static partial bool IsHidden(void* unused, int row);
}

/// <summary>Resolves the game's text IDs in the player's language. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public unsafe partial struct TextManager
{
    /// <summary>The manager, or null before the game creates it (global at +9BDD3E0, read in +5BC23F0).</summary>
    [StaticAddress("49 8B D8 48 8B F2 48 8D 4C 24 38 E8 ?? ?? ?? ?? 90 48 8B 2D ?? ?? ?? ?? E8 ?? ?? ?? ?? 48 8B CB", 20, isPointer: true)]
    public static partial TextManager* Instance();

    /// <summary>Looks a text up (+5BC1740). Replaces <paramref name="text"/>, which may be zeroed, and copies the ID.</summary>
    /// <returns>False when there is no such text; <paramref name="text"/> is then an error message.</returns>
    [MemberFunction("48 89 5C 24 08 48 89 6C 24 18 56 57 41 56 48 83 EC 30 49 8B F0 48 8B DA 48 8B E9 E8 ?? ?? ?? ?? 48 8B CB E8")]
    public partial bool GetText(FString* textId, FText* text);

    /// <summary>A text in the player's language, or null when there is none.</summary>
    public string? GetText(string textId)
    {
        FText text = default;
        fixed (char* characters = textId) // null-terminated, as .NET strings are
        {
            FString id = default;
            id.Chars.Data = characters;
            id.Chars.Num = id.Chars.Max = textId.Length + 1;
            var found = GetText(&id, &text);
            try
            {
                return found && text.Data != null ? text.GetString()->ToString() : null;
            }
            finally
            {
                text.Release();
            }
        }
    }
}
