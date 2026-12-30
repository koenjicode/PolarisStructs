namespace PolarisStructs.Tekken.Battle;

/// <summary>One entry of a moveset's requirement list (0x14 bytes); a list ends with <see cref="EndOfList"/>. The name is
/// ours.</summary>
/// <remarks>Offsets and IDs come from static analysis of the build with PE timestamp 1796739071 (3.03.05): the evaluator
/// (+187BCC0) switches on <see cref="Id"/>, its callers step through the list 0x14 bytes at a time.
/// The community moveset sheet lists the other IDs, in decimal:
/// https://docs.google.com/spreadsheets/d/1DBkC-HfqD0KWQNeOTKjJWmPxdbEuCcGZxkPxQpsLkOY (tab Requirements).</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x14)]
public unsafe partial struct MovesetRequirement
{
    /// <summary>What is checked. Bit 15 set means the check always passes.</summary>
    [FieldOffset(0x0)] public uint Id;

    [FieldOffset(0x4)] public uint Param0;
    [FieldOffset(0x8)] public uint Param1;
    [FieldOffset(0xC)] public uint Param2;
    [FieldOffset(0x10)] public uint Param3;

    /// <summary>The <see cref="Id"/> that ends a requirement list.</summary>
    public const uint EndOfList = 0x44C;

    /// <summary>The opponent's health is below half.</summary>
    public const uint OpponentHealthBelowHalf = 0x8B;

    /// <summary>The fighter's health is at least <see cref="Param0"/>.</summary>
    public const uint SelfHealthAtLeast = 0x8C;

    /// <summary>The fighter's health is below <see cref="Param0"/>.</summary>
    public const uint SelfHealthBelow = 0x8D;

    /// <summary>The opponent's health is at least <see cref="Param0"/>.</summary>
    public const uint OpponentHealthAtLeast = 0x8E;

    /// <summary>The opponent's health is below <see cref="Param0"/>. The sheet notes it does not work in Practice.</summary>
    public const uint OpponentHealthBelow = 0x8F;

    /// <summary>The opponent's health is at most <see cref="Param0"/>.</summary>
    public const uint OpponentHealthAtMost = 0x92;

    /// <summary>The fighter's health is at most <see cref="Param0"/>.</summary>
    public const uint SelfHealthAtMost = 0x93;

    /// <summary>The fighter's stock level is at least <see cref="Param0"/> (Eddy, Lidia, Heihachi and Clive use stocks).</summary>
    public const uint SelfStockLevelAtLeast = 0x1EA;

    /// <summary>Heihachi's Warrior Instinct is active: <see cref="Param0"/> 1, or not active: 0.</summary>
    public const uint SelfWarriorInstinct = 0x1F2;

    /// <summary>The fighter is a bear (fighters 23 Kuma and 24 Panda in 3.03.05).</summary>
    public const uint SelfIsBear = 0x2AF;

    /// <summary>The fighter is male (<see cref="FighterTraits.IsMale"/>).</summary>
    public const uint SelfIsMale = 0x2B1;

    /// <summary>The fighter is female (<see cref="FighterTraits.IsFemale"/>).</summary>
    public const uint SelfIsFemale = 0x2B2;

    /// <summary>The fighter is a big character (fighters 10 Jack-8, 38 Fahkumram, 119 Jack-7 and 123 in 3.03.05). The
    /// meaning is inferred from that list.</summary>
    public const uint SelfIsBig = 0x2B3;

    /// <summary><see cref="SelfIsMale"/> for the opponent.</summary>
    public const uint OpponentIsMale = 0x2B4;

    /// <summary><see cref="SelfIsFemale"/> for the opponent.</summary>
    public const uint OpponentIsFemale = 0x2B5;

    /// <summary><see cref="SelfIsBig"/> for the opponent.</summary>
    public const uint OpponentIsBig = 0x2B6;

    /// <summary><see cref="SelfIsBear"/> for the opponent.</summary>
    public const uint OpponentIsBear = 0x2B7;

    /// <summary>Checks one requirement for a fighter (+187BCC0). <paramref name="opponent"/> may be null for checks that
    /// only look at <paramref name="self"/>. Battle only, on the game thread.</summary>
    [MemberFunction("48 89 4C 24 08 55 53 56 57 41 54 41 55 41 56 48 8D AC 24 30 FF FF FF 48 81 EC D0 01 00 00 8B 39 40 32 F6 41 BC 00 80 00 00")]
    public static partial bool Check(MovesetRequirement* requirement, Player* self, Player* opponent);
}

/// <summary>Per-fighter checks the movesets use, by fighter ID. The name is ours.</summary>
/// <remarks>Both functions are switches on the fighter ID inside the game, so they follow new fighters. A fighter can be
/// neither (Jack-8, Azazel, Jack-7, Angel Jin and True Devil Kazuya in 3.03.05). Safe to call outside battle.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x1)]
public unsafe partial struct FighterTraits
{
    /// <summary>Whether the fighter counts as male (+1886F70). The signature is the requirement evaluator's case for
    /// <see cref="MovesetRequirement.SelfIsMale"/>, followed into the call.</summary>
    [MemberFunction("41 8B 8E 6C 01 00 00 E8 ?? ?? ?? ?? 0F B6 F0 E9 ?? ?? ?? ?? 41 8B 8E 6C 01 00 00 E8 ?? ?? ?? ?? 0F B6 F0 E9", 8)]
    public static partial bool IsMale(int fighterId);

    /// <summary>Whether the fighter counts as female (+1886F10). Same signature as <see cref="IsMale"/>, following the next
    /// case's call (<see cref="MovesetRequirement.SelfIsFemale"/>); the function's own bytes are not unique.</summary>
    [MemberFunction("41 8B 8E 6C 01 00 00 E8 ?? ?? ?? ?? 0F B6 F0 E9 ?? ?? ?? ?? 41 8B 8E 6C 01 00 00 E8 ?? ?? ?? ?? 0F B6 F0 E9", 0x1C)]
    public static partial bool IsFemale(int fighterId);
}
