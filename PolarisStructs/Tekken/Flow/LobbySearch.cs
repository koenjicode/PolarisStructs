namespace PolarisStructs.Tekken.Flow;

/// <summary>The game's lobby systems. Only the Fight Lounge's search is mapped.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x360)]
public unsafe partial struct LobbyContext
{
    /// <summary>The lobby systems, or null before the game creates them. The global is at +995BAA0 in 3.03.05. The signature is
    /// the function behind the widgets' <c>IsAnywhereMatchingSuspend</c> (+2E053D0).</summary>
    [StaticAddress("40 53 48 83 EC 20 48 8B 1D ?? ?? ?? ?? 48 8B 8B 58 03 00 00 E8 ?? ?? ?? ?? 84 C0 74 11 48 8B 8B 58 03 00 00", 9, isPointer: true)]
    public static partial LobbyContext* Instance();

    /// <summary>The search for an opponent while walking around in the Fight Lounge.</summary>
    [FieldOffset(0x358)] public LobbySearch* Search;
}

/// <summary>The search for an opponent while walking around in the Fight Lounge.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x2B)]
public struct LobbySearch
{
    /// <summary>A search is on. Stays set while it is paused.</summary>
    [FieldOffset(0x28)] public bool IsSearching;

    /// <summary>The search is paused. Only means something while <see cref="IsSearching"/> is set.</summary>
    [FieldOffset(0x29)] public bool IsPaused;

    /// <summary>The game resumes a paused search by itself.</summary>
    [FieldOffset(0x2A)] public bool ResumesByItself;
}
