namespace PolarisStructs.Tekken.Match;

/// <summary>Who controls a player slot. Read from the versus modes, which set both kinds.</summary>
public enum PlayerControlType
{
    /// <summary>The CPU. Versus "Player vs CPU" gives 2P this; character select then asks for the CPU's side.</summary>
    Cpu = 2,

    /// <summary>A person on a local pad.</summary>
    Human = 6,
}

/// <summary>One entry of <see cref="PlayerInfoList"/>: who is in a player slot and what they picked on the selection
/// screens. The screens fill these; the match itself is loaded from <see cref="MatchSettings"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0xE8)]
public unsafe partial struct PlayerInfo
{
    /// <summary>Slot ID, the key of <see cref="PlayerInfoList.Find"/>: 1 = the local user (1P), 2 = the second
    /// local player in versus, 0 = the opponent in single player modes.</summary>
    [FieldOffset(0x8)] public int Id;

    /// <summary>Who controls the slot. See <see cref="PlayerControlType"/>; ghosts (5) and online (0x10) use other
    /// values.</summary>
    [FieldOffset(0xC)] public int ControlType;

    /// <summary>Picked fighter (0xFF = none). Set it through <see cref="SetFighter"/>.</summary>
    [FieldOffset(0x10)] public int FighterId;

    /// <summary>Picked stage.</summary>
    [FieldOffset(0x14)] public int StageId;

    /// <summary>Side (0 = left, 1 = right). Set it through <see cref="SetSide"/>.</summary>
    [FieldOffset(0x18)] public byte Side;

    /// <summary>Whether the after-battle return may re-roll <see cref="Side"/> (a coin flip, when the versus rules
    /// allow it). Side select sets it from its own choice; the name is ours.</summary>
    [FieldOffset(0x19)] public bool AllowRandomSide;

    /// <summary>The player's selection record (costume, customize slot, fighter).</summary>
    [FieldOffset(0x20)] public PlayerSelection* Selection;

    /// <summary>How the stage was chosen: stage select sets 1 for a picked stage and 2 for a random one, also when it is the
    /// Quick Select panel's list.</summary>
    [FieldOffset(0x48)] public int StageChoice;

    /// <summary>Second copy of the fighter; the selection screens set it together with <see cref="FighterId"/>
    /// (purpose not mapped).</summary>
    [FieldOffset(0xE0)] public int FighterIdCopy;

    /// <summary>Sets the fighter the way the selection screens do (the game's setter plus <see cref="FighterIdCopy"/>):
    /// a different fighter also resets the costume and customize slot in <see cref="Selection"/>.</summary>
    public void SetFighter(int fighterId)
    {
        var previous = FighterId;
        FighterId = fighterId;
        FighterIdCopy = fighterId;
        Selection->FighterId = fighterId;
        if (previous != 0xFF && previous != fighterId)
        {
            Selection->CostumeType = 0;
            Selection->CustomizeSlot = -1;
        }
    }

    /// <summary>Sets the side here and in <see cref="Selection"/>, as the game's setter does.</summary>
    public void SetSide(byte side)
    {
        Side = side;
        Selection->Side = side;
    }
}

/// <summary>A player's selection record, behind <see cref="PlayerInfo.Selection"/>. Only the selection fields are
/// mapped; the record is much larger. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x15970)]
public struct PlayerSelection
{
    [FieldOffset(0x5)] public byte Side;

    /// <summary>The side the user picked on side select (0 = left, 1 = right); character select places the user's
    /// cursor and panel by it.</summary>
    [FieldOffset(0x124)] public byte SideSelectChoice;
    [FieldOffset(0x15964)] public int FighterId;

    /// <summary>Same values as <see cref="PlayerCustomize.CostumeType"/>.</summary>
    [FieldOffset(0x15968)] public int CostumeType;

    [FieldOffset(0x1596C)] public int CustomizeSlot;
}

/// <summary>The game's list of player slots (a <c>std::vector</c> of <see cref="PlayerInfo"/> pointers). The name is
/// ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe partial struct PlayerInfoList
{
    /// <summary>The list, or null before the game creates it (global at +9BDDB18).</summary>
    [StaticAddress("4C 8B 15 ?? ?? ?? ?? 44 0F B6 CA 4D 85 D2 74 71", 3, isPointer: true)]
    public static partial PlayerInfoList* Instance();

    [FieldOffset(0x0)] public PlayerInfo** First;
    [FieldOffset(0x8)] public PlayerInfo** Last;

    /// <summary>The entry with this <see cref="PlayerInfo.Id"/>, or null (+5C37EA0).</summary>
    [MemberFunction("48 8B 01 4C 8B 41 08 49 3B C0 74 15 0F 1F 40 00")]
    public partial PlayerInfo* Find(int id);

    /// <summary>Allocates an entry with this ID and adds it to the list (+5C34490). Use <see cref="FindOrCreate"/>.</summary>
    [MemberFunction("48 89 5C 24 10 48 89 74 24 18 57 48 83 EC 20 8B F2 48 8B F9 B9 E8 00 00 00")]
    public partial PlayerInfo* Create(int id);

    /// <summary>
    /// What side select does after the local user (ID 1) picks a side: the user takes <paramref name="side"/> (also
    /// kept as <see cref="PlayerSelection.SideSelectChoice"/>, with no random re-roll), and the single-player
    /// opponent slots (IDs 0 and 3), when present, take the other side.
    /// </summary>
    public void SetLocalUserSide(byte side)
    {
        var user = Find(1);
        if (user != null && user->Selection != null)
        {
            user->SetSide(side);
            user->AllowRandomSide = false;
            user->Selection->SideSelectChoice = side;
        }

        var other = (byte)(side == 0 ? 1 : 0);
        for (var it = First; it != Last; it++)
        {
            var info = *it;
            if (info != null && info->Selection != null && (info->Id == 0 || info->Id == 3))
            {
                info->SetSide(other);
            }
        }
    }

    /// <summary>The entry with this ID, created if missing (what the selection screens do).</summary>
    public PlayerInfo* FindOrCreate(int id)
    {
        var info = Find(id);
        return info != null ? info : Create(id);
    }
}
