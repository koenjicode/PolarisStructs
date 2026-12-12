namespace PolarisStructs.Tekken.Flow;

/// <summary>The sequence of <see cref="GameMode.Practice"/>: a <see cref="GameSequence"/> whose scene changes also
/// store which scene gets the mode's messages. Use these in place of the base changes. The name is ours.</summary>
/// <remarks>Its players are slots 1 (the user) and 0 (the opponent), not 1 and 2.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x220)]
public unsafe partial struct PracticeSequence
{
    [FieldOffset(0x0)] public GameSequence Base;

    /// <summary>Changes to side select (+5CFF210), Practice's first screen.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 90 48 8B C6 48 8B 8C 24 80 00 00 00 48 33 CC E8 ?? ?? ?? ?? 4C 8D 9C 24 90 00 00 00", 1)]
    public partial void OpenSideSelect();

    /// <summary>Changes to the loading screen (+5D234B0), after stage select or straight away when the mode starts
    /// with the player's last picks.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? EB 09 48 8B CE E8 ?? ?? ?? ?? 90 48 8B C6 48 8B 8C 24 80 00 00 00", 1)]
    public partial void OpenMakuai();
}

/// <summary>The sequence of the Tekken Ball versus modes. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x90)]
public unsafe struct TekkenBallSequence
{
    [FieldOffset(0x0)] public GameSequence Base;

    /// <summary>The mode's work, created when the sequence starts.</summary>
    [FieldOffset(0x88)] public TekkenBallWork* Work;
}

/// <summary>What <see cref="TekkenBallSequence"/> runs on. Only the field Hemisphere needs is mapped.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x48)]
public unsafe struct TekkenBallWork
{
    [FieldOffset(0x28)] public TekkenBallPlayers* Players;
}

/// <summary>The player slots of a Tekken Ball match. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct TekkenBallPlayers
{
    /// <summary>Fills the Tekken Ball rules into <see cref="Match.MatchSettings"/> (+5D059C0): 1P's side, health,
    /// rounds, time, random seed and the mode's own stage (0x20, the beach). The mode calls it right before
    /// the loading screen.</summary>
    [MemberFunction("48 89 5C 24 08 48 89 6C 24 10 48 89 74 24 18 48 89 7C 24 20 41 56 48 83 EC 40 48 8B D9 48 8B 0D")]
    public partial void PrepareMatch();
}
