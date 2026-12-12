namespace PolarisStructs.Tekken.Data;

/// <summary>Character select's panels, in two lists: everyone, and everyone who is unlocked. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x90)]
public unsafe partial struct FighterRoster
{
    /// <summary>The roster, or null before the game creates it (global at +9BDD288).</summary>
    [StaticAddress("4C 8B 2D ?? ?? ?? ?? 45 33 F6", 3, isPointer: true)]
    public static partial FighterRoster* Instance();

    /// <summary>Whether the fighter has a panel and is unlocked (+5B99E00).</summary>
    [MemberFunction("48 89 5C 24 08 48 89 6C 24 10 48 89 74 24 18 57 41 56 41 57 48 83 EC 20 33 F6 4C 8D 35")]
    public partial bool IsAvailable(int fighterId);
}

/// <summary>DLC fighter licences, reached through <see cref="Battle.GameContext.FighterLicences"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct FighterLicences
{
    /// <summary>The DLC manager the check asks; while it is null, <see cref="Check"/> returns 0 for every fighter.</summary>
    [FieldOffset(0x8)] public void* Manager;

    /// <summary>What character select runs on a confirmed pick (+5A53AD0): the same ID when the fighter may be
    /// played, 0 (Paul) when it is a DLC fighter without a licence or a fighter that cannot be picked.</summary>
    [MemberFunction("48 89 5C 24 08 57 48 83 EC 20 48 8B 79 08 8B DA")]
    public partial int Check(int fighterId);
}
