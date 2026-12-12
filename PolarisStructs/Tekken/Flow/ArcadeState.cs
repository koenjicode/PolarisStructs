namespace PolarisStructs.Tekken.Flow;

/// <summary>Arcade's state, reached through <see cref="Battle.GameContext.Arcade"/>. It exists in every mode, but is only
/// active while an Arcade sequence runs; that sequence resets it when it starts and ends. Only the fields Hemisphere
/// needs are mapped. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public unsafe partial struct ArcadeState
{
    /// <summary>An Arcade sequence is running. The HUD, the menus and the scripted boss intros check this, not the game
    /// mode.</summary>
    [FieldOffset(0x0)] public bool IsActive;

    /// <summary>The opponent is a ghost from Arcade's table.</summary>
    [FieldOffset(0x10)] public bool IsGhostOpponent;

    /// <summary>The opponent is one of Arcade's bosses, with their own HUD art and win window.</summary>
    [FieldOffset(0x11)] public bool IsBossOpponent;

    /// <summary>The last choice on the difficulty select: 0 easy, 1 normal, 2 hard. The difficulty modal (+58CC4B0)
    /// writes it when the player decides, and copies it to <see cref="Data.SaveData.ArcadeDifficulty"/>.</summary>
    [FieldOffset(0x28)] public int Difficulty;

    /// <summary>Puts this state's opponent into player slot 0 and the match settings, and drops the other slots but the
    /// user's (+58CBED0). Runs before each Arcade match, and from the lose menu when the player changed the
    /// difficulty.</summary>
    [MemberFunction("48 8B C4 48 89 58 10 48 89 70 18 48 89 78 20 55 41 54 41 55 41 56 41 57 48 8D A8 08 FF FF FF 48 81 EC D0 01 00 00 0F 29 70 C8 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 85 B0 00 00 00 48 8B F9 45 33 FF")]
    public partial byte SetUpOpponent();
}
