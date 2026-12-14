namespace PolarisStructs.Tekken.Battle;

/// <summary>Stage module (type hash <see cref="ModuleType.Stage"/>): the rules of the match, filled in by the battle setup
/// (+58C4530) from <see cref="Match.MatchSettings"/>. Only the fields Hemisphere needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x168)]
public unsafe partial struct StageModule
{
    /// <summary>The stage module, or null outside a battle.</summary>
    public static StageModule* Instance() => ModuleRegistry.Get<StageModule>(ModuleType.Stage);

    /// <summary>The most rounds the match can take, draws aside: <c>RoundsToWin * 2 - 1</c> (+18B8610).</summary>
    [FieldOffset(0x14)] public int MaxRounds;

    /// <summary>Length of a round in battle frames, 60 to a second. 0 or less when there is no time limit (+18AFF50).
    /// </summary>
    [FieldOffset(0x5C)] public int RoundFrames;

    /// <summary>Rounds a player needs to win the match. 0 when rounds don't count, as in Practice.</summary>
    [FieldOffset(0x60)] public int RoundsToWin;
}
