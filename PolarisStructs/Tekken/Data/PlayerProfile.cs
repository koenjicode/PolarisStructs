namespace PolarisStructs.Tekken.Data;

/// <summary>The local player's profile values that are not in <see cref="SaveData"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x1)]
public unsafe partial struct PlayerProfile
{
    /// <summary>The Fight Money the player has now (+58BDC50). The game keeps it obscured; this returns the plain
    /// value.</summary>
    [MemberFunction("48 83 EC 28 E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 85 C0")]
    public static partial int GetFightMoney();
}
