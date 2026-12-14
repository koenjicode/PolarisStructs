namespace PolarisStructs.Tekken.Data;

/// <summary>The player's save data. Only the fields Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x134308)]
public unsafe partial struct SaveData
{
    /// <summary>The save data, or null before the game creates it (global at +9BDC510).</summary>
    [StaticAddress("48 8B 05 ?? ?? ?? ?? 0F B6 F2", 3, isPointer: true)]
    public static partial SaveData* Instance();

    /// <summary>The unlock bits of every item in the game.</summary>
    [FieldOffset(0x1B68)] public UnlockBits Unlocks;

    /// <summary>Saved Arcade difficulty: 1 easy, 2 normal, 3 hard (one more than
    /// <see cref="Flow.ArcadeState.Difficulty"/>).</summary>
    [FieldOffset(0x11A190)] public int ArcadeDifficulty;

    /// <summary>Whether Tournament Settings are on. Which of them, is in <see cref="Tournament"/>.</summary>
    [FieldOffset(0x11A1B0)] public bool TournamentEnabled;

    [FieldOffset(0x124694)] public TournamentOptions Tournament;

    /// <summary>Language of the game's texts. Set from the Steam language each time the game starts (+5A4F8C0).</summary>
    [FieldOffset(0x134304)] public TextLanguage TextLanguage;
}

/// <summary>Languages of the game's texts, as the game numbers them. The names are ours.</summary>
public enum TextLanguage
{
    Arabic = 0,
    German = 1,
    English = 2,
    Spanish = 3,
    SpanishLatinAmerica = 4,
    French = 5,
    Italian = 6,
    Japanese = 7,
    Korean = 8,
    Polish = 9,
    PortugueseBrazil = 10,
    Russian = 11,
    Thai = 12,
    ChineseSimplified = 13,
    ChineseTraditional = 14,
}

/// <summary>The player's choices on the Tournament Settings screen. The functions also know what the presets stand for. The
/// name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x4)]
public unsafe partial struct TournamentOptions
{
    /// <summary>Bits 4 to 11: the preset, 4 for the player's own choices, which follow from bit 12.</summary>
    [FieldOffset(0x0)] public uint Bits;

    /// <summary>"Fixed Rules": 3 rounds to win, 60 seconds each (+5A5B5D0).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 0E")]
    public partial byte GetFixedRules();

    /// <summary>"Disable Pause Menu": 0 off, 1 on, 2 hold (+5A55000).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 0C")]
    public partial byte GetPauseMenu();

    /// <summary>"Show Confirmation Pop-Up for Rematches" (+5A5B500).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 0F")]
    public partial byte GetConfirmRematch();

    /// <summary>"Hide Win Streak" (+5A5B9C0).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 10")]
    public partial byte GetHideWinStreak();

    /// <summary>"Disable Intro/Outro Skipping" (+5A5B460).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 11")]
    public partial byte GetDisableIntroSkip();

    /// <summary>"Rematch with Random Stage" (+5A5BAE0).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 12")]
    public partial byte GetRandomStageRematch();
}

/// <summary>The unlock bits in <see cref="SaveData"/>. The name is ours; the two bit arrays are not mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct UnlockBits
{
    /// <summary>The <see cref="GetState"/> of a locked item. Unlocked items return 0 or 2.</summary>
    public const int Locked = 1;

    /// <summary>State of an unlock ID (+5A57950). ID 0 is always unlocked.</summary>
    [MemberFunction("48 89 5C 24 08 44 8B C2")]
    public partial int GetState(uint unlockId);
}
