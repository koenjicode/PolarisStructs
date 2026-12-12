namespace PolarisStructs.Tekken.Flow;

/// <summary>The character select scene (kamui::scene::CharacterSelectScene, <see cref="SceneId.CharacterSelect"/>).
/// Its start creates <see cref="Controller"/>, which runs the screen. Only the fields Hemisphere needs are mapped.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0xB0)]
public unsafe struct CharacterSelectScene
{
    /// <summary>The screen's controller, created when the scene starts; null before.</summary>
    [FieldOffset(0x98)] public CharacterSelectController* Controller;
}

/// <summary>The controller that runs the character select screen. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x100)]
public unsafe struct CharacterSelectController
{
    /// <summary>Set for the versus modes (0x1A..0x1D) and Tekken Ball when the scene starts.</summary>
    [FieldOffset(0x49)] public bool IsVersus;

    /// <summary>Set by the controller in a versus mode when 2P is <see cref="Match.PlayerControlType.Cpu"/>, the
    /// case where the sequence's back goes to side select. Character select then lets 1P pick for the CPU, and the
    /// back confirmation takes any pad's answer instead of the pad that pressed Back. The question itself is picked
    /// from the player slots' control types (+5E432F0). The name is ours.</summary>
    [FieldOffset(0x4A)] public bool BackReturnsToSideSelect;
}
