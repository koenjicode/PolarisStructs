using PolarisStructs.Tekken.Common;

namespace PolarisStructs.Tekken.Battle;

/// <summary>A fighter in battle: the player entry + 0x90. The name is ours (no type info).</summary>
/// <remarks>Offsets come from static analysis of the build with PE timestamp 1794591136 (Ghidra notes,
/// <c>player.md</c>) and have not all been confirmed in game yet.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x64B0)]
public unsafe partial struct Player
{
    /// <summary>The CPU level of the fighter in the running match, as <see cref="Match.MatchPlayerSetup.CpuLevel"/>. It sits
    /// in the player entry, 0x10 before this struct; the CPU reads it there (+191A880).</summary>
    public static int* GetCpuLevel(Player* player) => (int*)((byte*)player - 0x10);

    /// <summary>5 = inactive.</summary>
    [FieldOffset(0x164)] public byte State;

    /// <summary>Character ID.</summary>
    [FieldOffset(0x16C)] public int FighterId;

    /// <summary>Position on the floor, in Tekken units (see <c>UECoordToTekkenCoord</c> in the Blueprint library).</summary>
    [FieldOffset(0x170)] public Vector3 BasePosition;

    /// <summary>Facing angle, fixed point.</summary>
    [FieldOffset(0x17E)] public short BaseRotation;

    /// <summary><see cref="BaseRotation"/> as an angle in radians.</summary>
    [FieldOffset(0x190)] public float BaseAngle;

    /// <summary>Height of the floor under the fighter, in Tekken units. The game's Blueprint library uses it as the height of the
    /// fighter's base position (+1925670).</summary>
    [FieldOffset(0x360)] public float FloorHeight;

    /// <summary>Frames into the current move, starting at 1.</summary>
    [FieldOffset(0x390)] public int MoveFrame;

    [FieldOffset(0x3D8)] public Move* DefaultMove;
    [FieldOffset(0x3E0)] public Move* CurrentMove;
    [FieldOffset(0x3E8)] public Move* PreviousMove;

    /// <summary>Non-zero while a Rage Art is in progress.</summary>
    [FieldOffset(0xC20)] public int RageArtState;

    /// <summary>Heat counter: above 0, or -1, while Heat is active.</summary>
    [FieldOffset(0x2510)] public SecureInt HeatCounter;

    /// <summary>Side: 0 = left, 1 = right.</summary>
    [FieldOffset(0x3AC4)] public sbyte Side;

    /// <summary>Current HP, 16.16 fixed point (use <see cref="SecureInt.FixedValue"/>).</summary>
    [FieldOffset(0x3AD0)] public SecureInt Health;

    /// <summary>Max HP, 16.16 fixed point.</summary>
    [FieldOffset(0x3AF0)] public SecureInt MaxHealth;

    [FieldOffset(0x3B78)] public Player* Opponent;

    /// <summary>Who controls the fighter: <see cref="ControlledByInput"/> or <see cref="ControlledByCpu"/>. Battle setup
    /// (+58C4530) works it out per side and stores it through +19150F0. 2 and 3 also occur; they are not mapped. With a single
    /// intro, player 0 plays it when this is 1 (+185F090).</summary>
    [FieldOffset(0x3BB8)] public int ControlKind;

    /// <summary><see cref="ControlKind"/> of a fighter that follows a player's input, local or online.</summary>
    public const int ControlledByInput = 0;

    /// <summary><see cref="ControlKind"/> of a fighter the CPU plays.</summary>
    public const int ControlledByCpu = 1;

    /// <summary>Puts the fighter somewhere else, as the game does when a round starts and when Practice resets the positions
    /// (+192DBE0). It writes every copy of the position and rotation, and doesn't look at walls or the other fighter.</summary>
    /// <param name="position">The place, in Tekken units. Only X and Z are used.</param>
    /// <param name="rotation">The new <see cref="BaseRotation"/>.</param>
    /// <param name="angle">The new <see cref="BaseAngle"/>: the same rotation in radians.</param>
    /// <param name="floorHeight">The new <see cref="FloorHeight"/>.</param>
    [MemberFunction("F3 0F 10 0A 0F 28 E3 F3 0F 10 5C 24 28 F3 0F 11 89 30 02 00 00")]
    public partial void Place(Vector3* position, short rotation, float angle, float floorHeight);

    /// <summary>A move by ID from this player's moveset; bit 15 of the ID marks an alias (+190FE00).</summary>
    [MemberFunction("4C 8B 81 50 3B 00 00 4D 85 C0 0F 84 ?? ?? ?? ??")]
    public partial Move* GetMoveById(uint moveId);

    /// <summary>True while the current move's attack is active (+1913750, <c>IsFighterAttacking</c>).</summary>
    [MemberFunction("48 8B 81 E0 03 00 00 48 85 C0 74 18 8B 91 90 03 00 00")]
    public partial bool IsAttackActive();

    /// <summary>True during a Rage Art (+1913920).</summary>
    [MemberFunction("83 B9 20 0C 00 00 00 75 15 83 B9 A4 03 00 00 01")]
    public partial bool IsDoingRageArts();

    /// <summary>True while Heat is active (+1962590, <c>IsDoingZone</c>).</summary>
    [MemberFunction("40 53 48 83 EC 20 48 8D 99 10 25 00 00 48 8B CB")]
    public partial bool IsHeatActive();

    /// <summary>Asks the game's moveset requirement check about this fighter, against its <see cref="Opponent"/>: the same code a
    /// move uses to decide whether it can come out. Battle only, on the game thread.</summary>
    /// <param name="requirementId">What to check, such as <see cref="MovesetRequirement.SelfIsBear"/>.</param>
    /// <param name="value">The requirement's first parameter, such as the health for
    /// <see cref="MovesetRequirement.SelfHealthBelow"/>. 0 for checks that have none.</param>
    /// <returns>Whether the requirement holds. False when the game version is not supported.</returns>
    public bool CheckRequirement(uint requirementId, uint value = 0)
    {
        if (MovesetRequirement.Addresses.Check.Value == 0)
        {
            return false;
        }

        var requirement = new MovesetRequirement { Id = requirementId, Param0 = value };
        fixed (Player* self = &this)
        {
            return MovesetRequirement.Check(&requirement, self, Opponent);
        }
    }
}

/// <summary>A move in a moveset (0x448 bytes). Not mapped yet.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x448)]
public struct Move;
