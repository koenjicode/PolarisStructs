namespace PolarisStructs.Tekken.Sound;

/// <summary>Owns the game's <see cref="SoundManager"/>. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x10)]
public unsafe partial struct SoundSystem
{
    /// <summary>The sound system, or null before the game creates it (global at +9BE0B08).</summary>
    [StaticAddress("48 8B 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? 8B 13 41 B1 01 45 33 C0 48 89 7C 24 20 48 8B 08", 3, isPointer: true)]
    public static partial SoundSystem* Instance();

    [FieldOffset(0x8)] public SoundManager* Manager;
}

/// <summary>Plays the game's music and sound effects through Wwise. The name is ours.</summary>
/// <remarks>The music is two Wwise states, <c>BGM_Selector</c> (the song) and <c>FinalRound</c> (its version).</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x138)]
public unsafe partial struct SoundManager
{
    /// <summary>The <see cref="CurrentBgmId"/> while no music plays.</summary>
    public const int NoBgmId = -1;

    /// <summary>The music that plays now, or <see cref="NoBgmId"/>.</summary>
    [FieldOffset(0x12C)] public int CurrentBgmId;

    /// <summary>Plays a sound effect. The game passes 0xFFFFFFFF as <paramref name="target"/> for menu sounds.</summary>
    [VirtualFunction(5)]
    public partial void PlaySoundEffect(int id, uint target);

    /// <summary>Changes the music (+5D5C990, vtable +0x1F8). An unknown ID stops it; one whose selector is <c>NoBGM</c> does
    /// nothing.</summary>
    [MemberFunction("48 89 5C 24 18 48 89 74 24 20 55 57 41 54 41 56 41 57 48 8B EC 48 83 EC 70 48 8B 05 ?? ?? ?? ?? 48 33 C4 48 89 45 F0 44 8B FA")]
    public partial void PlayBgm(int bgmId);

    /// <summary>Stops the music.</summary>
    [VirtualFunction(64)]
    public partial void StopBgm();

    /// <summary>The song of a music ID (+5B9DD80), or null when there is no such ID.</summary>
    /// <param name="unused">The game passes its music table's manager; the function doesn't read it.</param>
    /// <param name="bgmId">The music ID.</param>
    [MemberFunction("40 53 48 83 EC 20 48 8B 0D ?? ?? ?? ?? 8B DA BA 3D 00 00 00 E8 ?? ?? ?? ?? 48 85 C0 74 19 8B D3 48 8B C8 E8 ?? ?? ?? ?? 48 85 C0 74 0A 48 83 C0 04")]
    public static partial BgmSelector* GetSelector(void* unused, int bgmId);
}

/// <summary>What a music ID sets the Wwise states to: part of the game's music table. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x41)]
public unsafe struct BgmSelector
{
    /// <summary>The <see cref="GetName"/> of entries that leave the music as it is.</summary>
    public const string NoBgm = "NoBGM";

    [FieldOffset(0x0)] private fixed byte _name[0x40];

    /// <summary>Whether it is the final round version of the song.</summary>
    [FieldOffset(0x40)] public bool IsFinalRound;

    /// <summary>The value of <c>BGM_Selector</c>, such as <c>T7_bgm_01</c>.</summary>
    public string GetName()
    {
        fixed (byte* name = _name)
        {
            return System.Text.Encoding.ASCII.GetString(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(name));
        }
    }
}
