namespace PolarisStructs.Tekken.Battle;

/// <summary>Battle module that owns the players (type hash <see cref="ModuleType.PlayerManager"/>). The name is ours.</summary>
/// <remarks>Player IDs: 0 = 1P, 1 = 2P; some modes use more.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct PlayerManager
{
    /// <summary>Implementation: +0x08 entries by player ID, +0x20 active slots in order.</summary>
    [FieldOffset(0x0)] public void* Impl;

    /// <summary>The player manager, or null outside a battle.</summary>
    public static PlayerManager* Instance() => ModuleRegistry.Get<PlayerManager>(ModuleType.PlayerManager);

    /// <summary>The player with ID <c>*playerId</c>, or null (+191AD40). The game asserts on an ID past the end of
    /// its list, so prefer <see cref="GetPlayer(int)"/>.</summary>
    [MemberFunction("48 83 EC 28 48 63 02 4C 8B 01 83 F8 FF 74 2B 49 8B 50 08 48 8B C8 49 8B 40 10 48 2B C2 48 C1 F8 03 48 3B C1 76 1B 48 8B 04 CA 48 85 C0 74 0B 48 05 90 00 00 00")]
    public partial Player* GetPlayerById(int* playerId);

    /// <summary>True if the player entry exists and is in use (+191B4C0).</summary>
    [MemberFunction("48 83 EC 28 48 63 02 4C 8B 01 83 F8 FF 74 2C 49 8B 50 08 48 8B C8 49 8B 40 10 48 2B C2 48 C1 F8 03 48 3B C1 76 1C 48 8B 04 CA 48 85 C0 74 0C 80 38 00")]
    public partial bool IsActiveById(int* playerId);

    /// <summary>Number of active players (+191AB00).</summary>
    [MemberFunction("48 8B 11 48 8B 42 28 48 2B 42 20 48 C1 F8 03 C3")]
    public partial uint GetCount();

    /// <summary>Writes the ID of the <paramref name="index"/>-th active player to <c>*playerId</c> (+191AF20).</summary>
    [MemberFunction("48 8B 01 4D 63 C8 48 8B 48 20 48 8B 40 28 48 2B C1")]
    public partial int* GetIdAt(int* playerId, uint index);

    public bool IsActive(int playerId) => IsActiveById(&playerId);

    /// <summary>The player with this ID, or null if it is not active.</summary>
    public Player* GetPlayer(int playerId) => IsActiveById(&playerId) ? GetPlayerById(&playerId) : null;

    /// <summary>The ID of the <paramref name="index"/>-th active player.</summary>
    public int GetIdAt(uint index)
    {
        var id = -1;
        GetIdAt(&id, index);
        return id;
    }
}
