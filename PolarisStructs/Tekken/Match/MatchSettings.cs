using PolarisStructs.Tekken.Battle;

namespace PolarisStructs.Tekken.Match;

/// <summary>The settings of the next or current match: fighters, costumes, stage and sides. Character select, stage
/// select, story and the online code all write here, and the battle scene loads the match from it. One per game mode
/// context, reached through <see cref="GameContext.GetMatchSettings"/>. The name is ours (no type info).</summary>
/// <remarks>Player index 0..2. In team (3+ player) modes the setup of players 2+ moves to +0x17180 when the byte at
/// +0x13D6A is set; that layout is not mapped here.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x29070)]
public unsafe partial struct MatchSettings
{
    /// <summary>The settings of the current game mode, or null before the game context exists.</summary>
    public static MatchSettings* Instance()
    {
        var context = GameContext.Instance();
        return context == null ? null : context->GetMatchSettings();
    }

    /// <summary>Kind of match the settings were made for (+0x0). Seen: 1 Practice (the setter +5A8EC00 also
    /// resets its options), 2 Arcade, 4 online match, 5 story and stage select, 6 versus, 0xC Tekken Ball. Practice while waiting
    /// for an online match is 1 too. The pause menu and the after-battle screens follow it, not the
    /// game mode.</summary>
    [FieldOffset(0x0)] public int MatchType;

    /// <summary>Side the local player is on (0 = left, 1 = right).</summary>
    [FieldOffset(0x4)] public byte LocalSide;

    /// <summary>This client views the match mirrored.</summary>
    [FieldOffset(0x5)] public bool IsReverse;

    [FieldOffset(0x10), FixedSizeArray] internal FixedSizeArray3<MatchPlayerSetup> _players;

    /// <summary>Side the moved player ended up on, <c>0xFF</c> when nobody moved.</summary>
    [FieldOffset(0x194)] public byte ReverseSide;

    /// <summary>Stage ID. Set it through <see cref="SetStageId"/>, which also fills <see cref="StageKey"/>.</summary>
    [FieldOffset(0x198)] public int StageId;

    /// <summary>Stage key matching <see cref="StageId"/> (C string).</summary>
    [FieldOffset(0x1A4), FixedSizeArray(isString: true)] internal FixedSizeArray255<byte> _stageKey;

    /// <summary>Length of a round in seconds, 0 for no time limit. Battle setup (+58C4530) reads it.</summary>
    [FieldOffset(0x2A4)] public int RoundSeconds;

    /// <summary>Rounds a player needs to win the match. The game's options offer 1 to <see cref="MaxRoundsToWin"/>; the
    /// versus modes copy the player's choice here before the loading screen, and battle setup (+58C4530) reads it.</summary>
    [FieldOffset(0x2A8)] public int RoundsToWin;

    /// <summary>The highest <see cref="RoundsToWin"/> the game's options offer.</summary>
    public const int MaxRoundsToWin = 5;

    /// <summary>Set to 0 by Versus, Practice and Tekken Ball when they prepare a match. Arcade puts the
    /// index of the match here, from 0, and the HUD makes "Stage N" from it.</summary>
    [FieldOffset(0x2B0)] public int Unk2B0;

    /// <summary>The Tournament Settings of this match. Versus copies them from <see cref="Data.SaveData.Tournament"/> when the
    /// mode starts (+5D687A0), and clears them when it ends (+5D5C120).</summary>
    [FieldOffset(0x6C0)] public MatchTournamentFlags TournamentFlags;

    /// <summary>Tekken Ball: ball damage in percent. Character select offers 50 and up in steps of 25.</summary>
    [FieldOffset(0x6C5)] public byte TekkenBallDamage;

    /// <summary>Tekken Ball: ID of the ball.</summary>
    [FieldOffset(0x6C8)] public int TekkenBallId;

    /// <summary>The <see cref="TekkenBallId"/> character select falls back to.</summary>
    public const int DefaultTekkenBallId = -1148395803;

    /// <summary>Saved customize slot per player, -1 = none. Set through <see cref="SetCustomizeSlot"/>, which also
    /// loads the slot into the player's costume record.</summary>
    [FieldOffset(0x6CC), FixedSizeArray] internal FixedSizeArray3<int> _customizeSlots;

    [FieldOffset(0x6E0), FixedSizeArray] internal FixedSizeArray3<PlayerCustomize> _customizes;

    /// <summary>Forced preset costume per player, -1 = none. Checked before <see cref="PlayerCustomize.CostumeType"/>.</summary>
    [FieldOffset(0x29054), FixedSizeArray] internal FixedSizeArray3<int> _costumeOverrides;

    /// <summary>Sets the fighter of player <paramref name="index"/> (+5A8EA90). Character select calls it per side
    /// for each pick; indices 3 and up are ignored.</summary>
    [MemberFunction("83 FA 03 73 0E 8B C2 48 69 D0 84 00 00 00 44 89 44 0A 10 C3")]
    public partial void SetFighterId(uint index, int fighterId);

    /// <summary>Sets <see cref="PlayerCustomize.CostumeType"/> of player <paramref name="index"/> (+5A8E890).</summary>
    [MemberFunction("83 FA 03 73 11 8B C2 48 69 D0 60 67 00 00 44 89 84 0A F0 06 00 00 C3")]
    public partial void SetCostumeType(uint index, int costumeType);

    /// <summary>Sets <see cref="MatchPlayerSetup.CpuLevel"/> of player <paramref name="index"/> (+5A8E8B0). Character
    /// select and the in-match quick select write it.</summary>
    [MemberFunction("83 FA 03 73 10 8B C2 48 FF C0 48 69 C0 84 00 00 00 44 89 04 08 C3")]
    public partial void SetCpuLevel(uint index, int level);

    /// <summary>Sets <see cref="LocalSide"/> (+5A23F70); character select calls it with 1P's side on decide.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 0F BE 53 18 48 8B CE 44 8B 43 10 E8", 1)]
    public partial void SetLocalSide(byte side);

    /// <summary>Sets <see cref="StageId"/> and the matching <see cref="StageKey"/> (+5A8F910).</summary>
    [MemberFunction("48 89 5C 24 08 48 89 74 24 10 57 48 83 EC 20 89 91 98 01 00 00")]
    public partial void SetStageId(int stageId);

    /// <summary>Sets the customize slot of player <paramref name="index"/> and loads the saved slot into its
    /// costume record (+5A8E8D0).</summary>
    [MemberFunction("4C 8B C9 83 FA 03 0F 83 ?? ?? ?? ?? 8B CA 4C 69 D9 60 67 00 00")]
    public partial void SetCustomizeSlot(uint index, int slot);
}

/// <summary>Per-player block of <see cref="MatchSettings"/> (0x84 bytes; only the fields Hemisphere needs are
/// mapped).</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x84)]
public struct MatchPlayerSetup
{
    [FieldOffset(0x0)] public int FighterId;

    /// <summary>Max health, <see cref="DefaultMaxHealth"/> in a normal match. The round setup (+1910BF0) adds the fighter's
    /// own bonus and scales the sum with the stage rules, which gives <see cref="Player.MaxHealth"/>.</summary>
    /// <remarks>Versus doesn't write this or the two fields below; story and Tekken Ball do, and put the defaults back.</remarks>
    [FieldOffset(0xC)] public int MaxHealth;

    /// <summary>The game always sets this to the same value as <see cref="MaxHealth"/>. Its use is not known.</summary>
    [FieldOffset(0x10)] public int MaxHealth2;

    /// <summary>Health at the start of every round, in percent of the max.</summary>
    [FieldOffset(0x14)] public float StartHealthPercent;

    /// <summary>The <see cref="MaxHealth"/> of a normal match.</summary>
    public const int DefaultMaxHealth = 190;

    /// <summary>CPU difficulty of the player: 0..4, the five levels of character select, or
    /// <see cref="NoCpuLevel"/>. Set it through <see cref="MatchSettings.SetCpuLevel"/>.</summary>
    [FieldOffset(0x74)] public int CpuLevel;

    /// <summary>The <see cref="CpuLevel"/> character select writes for a player that is not a CPU.</summary>
    public const int NoCpuLevel = 5;
}

/// <summary>A player's costume record in <see cref="MatchSettings"/> (0x6760 bytes; only the costume type is
/// mapped). The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x6760)]
public struct PlayerCustomize
{
    /// <summary>Below 50: preset costume number. 50: custom (the record's customize data). 51 and up: special
    /// sources (ghosts, arcade, online).</summary>
    [FieldOffset(0x10)] public int CostumeType;
}

/// <summary><see cref="MatchSettings.TournamentFlags"/>. The names are ours.</summary>
[Flags]
public enum MatchTournamentFlags : byte
{
    None = 0,

    /// <summary>Tournament Settings are on. The game ignores the other flags without it.</summary>
    Enabled = 1,

    /// <summary>3 rounds to win, 60 seconds each.</summary>
    FixedRules = 1 << 1,

    /// <summary>The pause menu cannot be opened (+5CDA1B0). Only for Versus and Tekken Ball (match types 6 and 0xC).</summary>
    PauseDisabled = 1 << 2,

    /// <summary>The pause button has to be held for 61 frames.</summary>
    PauseHold = 1 << 3,

    ConfirmRematch = 1 << 4,
    HideWinStreak = 1 << 5,
    DisableIntroSkip = 1 << 6,
    RandomStageRematch = 1 << 7,
}
