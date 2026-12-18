namespace PolarisStructs.Tekken.Data;

/// <summary>The list of players the game keeps data for: a vector of <see cref="PlayerDataEntry"/> pointers. The global is
/// at +9BF13D8 in 3.03.05; the function that copies the local player's data into the save (+5C3F420) reads it. The name is
/// ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe partial struct PlayerDataList
{
    [StaticAddress("48 81 EC D8 02 00 00 48 8B 15 ?? ?? ?? ?? 48 85 D2 74 1F 48 8B 02 48 8B 52 08 48 3B C2 74 13 90 48 8B 08 83 79 08 01 74 13 48 83 C0 08 48 3B C2 75 EE 32 C0 48 81 C4 D8 02 00 00 C3 48 85 C9", 10, isPointer: true)]
    public static partial PlayerDataList* Instance();

    [FieldOffset(0x0)] public PlayerDataEntry** First;
    [FieldOffset(0x8)] public PlayerDataEntry** Last;

    /// <summary>The local player's data, or null.</summary>
    public PlayerData* FindLocal()
    {
        for (var entry = First; entry < Last; entry++)
        {
            if (*entry != null && (*entry)->Kind == PlayerDataEntry.LocalKind)
            {
                return (*entry)->Data;
            }
        }

        return null;
    }
}

/// <summary>One player of <see cref="PlayerDataList"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x28)]
public unsafe partial struct PlayerDataEntry
{
    /// <summary><see cref="Kind"/> of the local player.</summary>
    public const int LocalKind = 1;

    [FieldOffset(0x8)] public int Kind;
    [FieldOffset(0x20)] public PlayerData* Data;
}

/// <summary>A player's play data. Only the per-fighter records are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x164 + FighterRecord.Size * FighterCount)]
public unsafe partial struct PlayerData
{
    /// <summary>Record slots; the Play Data screen counts 44 fighters.</summary>
    public const int FighterCount = 64;

    /// <summary>One record per fighter, by fighter ID. The save keeps a copy at <see cref="SaveData"/> +0x1147D8 (slots 0
    /// to 32) and +0x11A908 (the rest).</summary>
    [FieldOffset(0x164)] public FighterRecord FirstFighter;

    public FighterRecord* GetFighter(int fighterId) =>
        fighterId is < 0 or >= FighterCount ? null : (FighterRecord*)((byte*)Unsafe.AsPointer(ref this) + 0x164) + fighterId;
}

/// <summary>A fighter's play data, as the Play Data screen's Character Data pages show it (filled at +5F71AF0). Every
/// value is an <see cref="ObscuredInt"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = Size)]
public unsafe partial struct FighterRecord
{
    public const int Size = 0x2B0;

    /// <summary>The rank on the offline page.</summary>
    [FieldOffset(0x004)] public ObscuredInt OfflineRank;

    [FieldOffset(0x00C)] public ObscuredInt HighestOfflineRank;

    /// <summary>The online rank.</summary>
    [FieldOffset(0x044)] public ObscuredInt Rank;

    [FieldOffset(0x04C)] public ObscuredInt HighestRank;

    [FieldOffset(0x084)] public ModeRecord ArcadeBattle;
    [FieldOffset(0x0E4)] public ModeRecord RankedMatch;
    [FieldOffset(0x114)] public ModeRecord QuickMatch;
    [FieldOffset(0x144)] public ModeRecord PlayerMatch;
    [FieldOffset(0x174)] public ModeRecord GroupMatch;
    [FieldOffset(0x1D4)] public ModeRecord ArcadeQuest;
}

/// <summary>A fighter's results in one mode. The screen shows <see cref="Wins"/> as wins and the sum of the three counts as
/// battles; the other two are probably losses and draws. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public unsafe partial struct ModeRecord
{
    [FieldOffset(0x00)] public ObscuredInt Wins;
    [FieldOffset(0x08)] public ObscuredInt Count2;
    [FieldOffset(0x10)] public ObscuredInt Count3;

    /// <summary>Longest winning streak; the screen only shows it for online modes.</summary>
    [FieldOffset(0x20)] public ObscuredInt LongestWinStreak;
}

/// <summary>An int the game keeps obscured, 8 bytes. Read it with <see cref="Read"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct ObscuredInt
{
    /// <summary>The plain value (+58C51D0, through its call in the Play Data screen); 0 when the check fails.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 49 8D 4D F8 8B F8 E8 ?? ?? ?? ?? 49 8B CD 8B D8 E8")]
    public partial int Read();
}
