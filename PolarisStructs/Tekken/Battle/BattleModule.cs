namespace PolarisStructs.Tekken.Battle;

/// <summary>Battle module (type hash <see cref="ModuleType.Battle"/>): round, frame and battle mode. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x4C0)]
public unsafe partial struct BattleModule
{
    /// <summary>The battle module, or null outside a battle.</summary>
    public static BattleModule* Instance() => ModuleRegistry.Get<BattleModule>(ModuleType.Battle);

    /// <summary>Simulated battle frame number.</summary>
    [FieldOffset(0x14)] public int FrameNumber;

    /// <summary>Battle mode ID (3, 4, 5, 8, 10, 0x15 and 0x20 seen; meanings not mapped).</summary>
    [FieldOffset(0x28)] public int BattleMode;

    [FieldOffset(0x340)] public int Round;

    /// <summary>Simulates one battle frame (+185B220). Called by the battle scene unless
    /// <see cref="GameContext.IsBattlePaused"/> is set. The arguments are stored in <see cref="TrainingModule"/>.</summary>
    [MemberFunction("40 55 53 41 56 48 8B EC 48 83 EC 50 0F 29 74 24 30")]
    public static partial void UpdateFrame(bool flag, float stepTime);
}

/// <summary>Training and practice module (type hash <see cref="ModuleType.Training"/>). The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public unsafe partial struct TrainingModule
{
    /// <summary>The training module, or null outside a battle.</summary>
    public static TrainingModule* Instance() => ModuleRegistry.Get<TrainingModule>(ModuleType.Training);

    /// <summary>First argument of the last <see cref="BattleModule.UpdateFrame"/> call (meaning not mapped).</summary>
    [FieldOffset(0x30)] public bool LastUpdateFlag;

    /// <summary>Second argument of the last <see cref="BattleModule.UpdateFrame"/> call (meaning not mapped).</summary>
    [FieldOffset(0x34)] public float LastUpdateStepTime;
}
