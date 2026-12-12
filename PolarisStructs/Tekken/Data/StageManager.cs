namespace PolarisStructs.Tekken.Data;

/// <summary>Access to the game's stage table by row. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe partial struct StageManager
{
    /// <summary>The manager, or null before the game creates it (global at +9BDD290).</summary>
    [StaticAddress("4C 8B 3D ?? ?? ?? ?? 48 8B E9", 3, isPointer: true)]
    public static partial StageManager* Instance();

    /// <summary>Number of rows in the stage table (vtable +0x18).</summary>
    public int RowCount
    {
        get
        {
            fixed (StageManager* self = &this)
            {
                var vtable = *(delegate* unmanaged<StageManager*, int>**)self;
                return vtable[3](self);
            }
        }
    }

    /// <summary>The stage ID of a row (+5BA3410); 0xFF when the table is missing.</summary>
    [MemberFunction("40 53 48 83 EC 20 8B DA 85 D2 78 0A 48 8B 01 FF 50 18 3B D8 7C 02 33 DB 48 8B 0D ?? ?? ?? ?? BA 0E 00 00 00")]
    public partial int GetStageId(int row);

    /// <summary>The unlock ID of a row (+5BA5F10), for <see cref="UnlockBits.GetState"/>.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 8B D0 49 8D 8D 68 1B 00 00", 1)]
    public partial uint GetUnlockId(int row);

    /// <summary>Whether stage select lists the row (+5BA7930).</summary>
    /// <param name="row">The row.</param>
    /// <param name="onlyFiltered">Pointer to a flag; when set, only rows the game marks for that filter pass. The
    /// game's own random pick passes false outside special modes.</param>
    /// <param name="onlyReleased">Leave out stages the game has not released yet.</param>
    [MemberFunction("E8 ?? ?? ?? ?? 84 C0 74 2E 8B D7", 1)]
    public partial bool IsSelectable(int row, bool* onlyFiltered, bool onlyReleased);
}
