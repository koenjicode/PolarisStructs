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

    // Sound Settings (loaded into the sound manager by +5FDDAC0, which passes the volumes as channels 1 to 5).

    [FieldOffset(0x11A0F0)] public int MasterVolume;
    [FieldOffset(0x11A0F4)] public int BgmVolume;
    [FieldOffset(0x11A0F8)] public int SfxVolume;
    [FieldOffset(0x11A0FC)] public int VoiceVolume;
    [FieldOffset(0x11A100)] public int EnvironmentVolume;

    /// <summary>"Subtitles": 0 off, otherwise on.</summary>
    [FieldOffset(0x11A104)] public int Subtitles;

    // Camera Settings, the order of the getters behind LobbyGetCameraSetting* (+5BBB8B0 and on).

    /// <summary>"Vertical Camera Controls": inverted when set.</summary>
    [FieldOffset(0x11A13C)] public bool CameraInvertVertical;

    /// <summary>"Horizontal Camera Controls": inverted when set.</summary>
    [FieldOffset(0x11A13D)] public bool CameraInvertHorizontal;

    /// <summary>"Automatic Camera Tracking".</summary>
    [FieldOffset(0x11A13E)] public bool CameraAutoTracking;

    /// <summary>"Camera Speed". The game uses (value - 1) / 9.</summary>
    [FieldOffset(0x11A140)] public int CameraSpeed;

    /// <summary>"Camera Tracking Speed". The game uses (value - 1) / 9.</summary>
    [FieldOffset(0x11A144)] public int CameraTrackingSpeed;

    /// <summary>"Camera Controls (Mouse)": 0 type A, 1 type B.</summary>
    [FieldOffset(0x11A148)] public int CameraMouseType;

    /// <summary>The player's name, UTF-8 and ended by a zero byte (read by +5BBFFC0).</summary>
    [FieldOffset(0x11A14C)] public fixed byte PlayerName[PlayerNameSize];

    /// <summary>Room for <see cref="PlayerName"/>, up to the next field.</summary>
    public const int PlayerNameSize = 0x16;

    /// <summary>Saved Arcade difficulty: 1 easy, 2 normal, 3 hard (one more than
    /// <see cref="Flow.ArcadeState.Difficulty"/>).</summary>
    [FieldOffset(0x11A190)] public int ArcadeDifficulty;

    // Game Options (the options screen loads them at +5EA48E0 and saves them at +5EAD7EF).

    /// <summary>Rounds to win in Versus, 1 to 5.</summary>
    [FieldOffset(0x11A198)] public int VersusRounds;

    /// <summary>Round time in Versus in seconds: 30, 40, 60, 80, 99, or 0 for no limit.</summary>
    [FieldOffset(0x11A19C)] public int VersusRoundTime;

    [FieldOffset(0x11A1A0)] public int TekkenBallRounds;
    [FieldOffset(0x11A1A4)] public int TekkenBallRoundTime;
    [FieldOffset(0x11A1A8)] public int GhostBattleRounds;
    [FieldOffset(0x11A1AC)] public int GhostBattleRoundTime;

    /// <summary>Whether Tournament Settings are on. Which of them, is in <see cref="Tournament"/>.</summary>
    [FieldOffset(0x11A1B0)] public bool TournamentEnabled;

    /// <summary>"Controller Vibration Settings", by its place next to the other options; not confirmed.</summary>
    [FieldOffset(0x11A1B1)] public bool ControllerVibration;

    /// <summary>"Cross-Platform Play" (read by LobbyGetGameSettingCrossPlayFlag).</summary>
    [FieldOffset(0x11A1BA)] public bool CrossPlatformPlay;

    /// <summary>"Rollback Setting": 1 Prioritize Fluidity, 0 Standard, 2 Prioritize Response.</summary>
    [FieldOffset(0x11A1C0)] public int RollbackSetting;

    /// <summary>"Hide Friends, Following and Rivals Information" (read by LobbyShouldHideRelationshipIcon).</summary>
    [FieldOffset(0x1243B6)] public bool HideRelationshipInfo;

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

    /// <summary>"V-Sync" (+5A5C170).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 13")]
    public partial byte GetVSync();

    /// <summary>"Hide Button Help During Matches" (+5A5B940).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 14")]
    public partial byte GetHideButtonHelp();

    /// <summary>"Hide Version Info In Battle" (+5A5B980).</summary>
    [MemberFunction("48 83 EC 28 8B 01 8B C8 C1 E9 04 80 F9 04 75 0A C1 E8 15")]
    public partial byte GetHideVersionInfo();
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
