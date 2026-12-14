namespace PolarisStructs.Tekken.Flow;

/// <summary>Game modes, as the IDs of the sequence objects that run them. The main menu picks one when an item is
/// decided; the sequence manager builds the matching sequence. Only modes with clear evidence are named; the
/// game has about 75 (0..0x4A).</summary>
public enum GameMode
{
    /// <summary>Arcade Battle (its sequence has the difficulty select and arcade game-over scenes).</summary>
    Arcade = 0x01,
    MainMenu = 0x05,

    /// <summary>The main story (first item of the Story tab).</summary>
    Story = 0x09,

    /// <summary>The DLC story (the Story tab item with the DLC story text).</summary>
    StoryDlc = 0x0A,

    /// <summary>Versus, 1P vs 2P: both slots <see cref="Match.PlayerControlType.Human"/>; starts on character select.</summary>
    VersusPlayerVsPlayer = 0x1A,

    /// <summary>Versus, 1P vs CPU: 2P is <see cref="Match.PlayerControlType.Cpu"/>; starts on the side select.</summary>
    VersusPlayerVsCpu = 0x1B,

    /// <summary>Versus, CPU vs CPU: both slots CPU; starts on character select.</summary>
    VersusCpuVsCpu = 0x1C,

    /// <summary>Practice: the main menu's Practice item (menu mode 7). Its sequence opens character select first.</summary>
    Practice = 0x1E,

    /// <summary>Tekken Ball, 1P vs 2P (main menu mode 0x24, parameter 1). Opens character select first.</summary>
    TekkenBallPlayerVsPlayer = 0x22,

    /// <summary>Tekken Ball, 1P vs CPU (main menu mode 0x24, parameter 2). Opens character select first.</summary>
    TekkenBallPlayerVsCpu = 0x23,
    Gallery = 0x2E,
}

/// <summary>Screens ("scenes") a sequence switches between. A scene's ID is the key it is stored under in its
/// sequence; the names come from the game's own class names (kamui::scene::*Scene).</summary>
public enum SceneId : uint
{
    None = 0,
    Title = 0x2B24A314,
    MainMenu = 0x3BE1F578,

    /// <summary>The transition into the main menu.</summary>
    ShiftMainMenu = 0x129F5975,
    SideSelect = 0x1C148DFA,
    CharacterSelect = 0xC25673CC,
    StageSelect = 0xA500E48C,
    DifficultySelect = 0xC591AE82,

    /// <summary>The loading screen between the selection screens and the battle (the game's "Makuai", interlude).
    /// It loads what <see cref="Match.MatchSettings"/> describes, then the sequence moves to <see cref="Battle"/>.</summary>
    Makuai = 0xE4C46B6F,
    Battle = 0x76086B58,

    /// <summary>The battle of Practice, which has a scene of its own: its class derives from <see cref="Battle"/>'s
    /// (constructor +5CD4DA0). The name is ours.</summary>
    PracticeBattle = 0x42597774,
    GameOver = 0x140B7354,
    ArcadeGameOver = 0x850C2174,
    Staffroll = 0xA27A239B,
    Gallery = 0xD890469D,
    JukeBox = 0xE846FEC2,
    ReplaySelect = 0x4BD1C456,
}

/// <summary>A game mode's sequence (kamui::sequence): owns the mode's scenes, switches between them as each one
/// finishes, and asks the sequence manager for the next mode through <see cref="SequenceControl"/>. The base layout
/// is shared by every mode; each mode's class adds fields after +0x88.</summary>
/// <remarks>Every frame the sequence manager calls the current sequence's update (vtable +0x8) with a
/// <see cref="SequenceControl"/>. Updates start with <see cref="UpdateScene"/>, which runs the current scene;
/// the sequence then reads the scene's result from the control block and changes scene or mode.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x88)]
public unsafe partial struct GameSequence
{
    /// <summary>The mode this sequence runs.</summary>
    [FieldOffset(0x8)] public GameMode Mode;

    /// <summary>Key of the mode's context in the game context.</summary>
    [FieldOffset(0xC)] public uint ModeHash;

    /// <summary>Head (sentinel) of the list of the sequence's scenes: the nodes of a <c>std::unordered_map</c> from
    /// <see cref="SceneId"/> to the scene, created the first time the sequence changes to it. Use
    /// <see cref="FindScene"/>.</summary>
    [FieldOffset(0x20)] public SceneNode* SceneList;

    /// <summary>The scene running now.</summary>
    [FieldOffset(0x70)] public SceneId CurrentScene;

    /// <summary>Task context of the last update (from <see cref="SequenceControl.TaskContext"/>); the scene changes
    /// hand it to the scene they end.</summary>
    [FieldOffset(0x78)] public void* TaskContext;

    /// <summary>Runs the current scene for one frame (+5D3D530). Stores <see cref="SequenceControl.TaskContext"/>
    /// in <see cref="TaskContext"/>; the scene writes its result into the control block.</summary>
    [MemberFunction("48 89 5C 24 08 48 89 6C 24 10 48 89 74 24 18 57 48 83 EC 30 48 8B 42 18")]
    public partial void UpdateScene(SequenceControl* control);

    // Scene changes. Each one ends the current scene, creates the target scene the first time (its constructor
    // takes *mode), makes it current and starts it. Call them where the game does: from the sequence's update, so
    // TaskContext is set. Resolved through call sites.

    /// <summary>Changes to character select (+5CFE270).</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 41 83 FF 22 0F 85 ?? ?? ?? ?? C7 45 50 67 77 3A 95", 1)]
    public partial void ChangeToCharacterSelect(GameMode* mode);

    /// <summary>Changes to stage select (+5D0F0F0).</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 90 48 8B 4D F0 48 85 C9 74 0A 48 8B 01 BA 01 00 00 00 FF 10 48 8B 4D E8 48 85 C9 0F 84 ?? ?? ?? ??", 1)]
    public partial void ChangeToStageSelect(GameMode* mode);

    /// <summary>Changes to side select (+5CFF2B0).</summary>
    [MemberFunction("E8 ?? ?? ?? ?? E9 ?? ?? ?? ?? E8 ?? ?? ?? ?? 89 45 48", 1)]
    public partial void ChangeToSideSelect(GameMode* mode);

    /// <summary>Changes to Arcade's difficulty select (+5CFE5F0). The choice ends up in
    /// <see cref="ArcadeState.Difficulty"/>.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 83 C4 50 41 5E 5F 5E 5B 5D C3 BE 01 00 00 00", 1)]
    public partial void ChangeToDifficultySelect(GameMode* mode);

    /// <summary>Changes to the loading screen before a battle (+5CFE8D0). Versus then calls its sequence's
    /// vtable +0x38, which fills the versus rules (match type, rounds, seed) into <see cref="Match.MatchSettings"/>.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B CB E8 ?? ?? ?? ?? 0F B6 D0", 1)]
    public partial void ChangeToMakuai(GameMode* mode);

    /// <summary>Changes straight to the battle (+5CFD930). Story uses this after its own loading.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 83 C4 50 41 5E 5F 5E 5B 5D C3 83 EB 01 0F 84 ?? ?? ?? ?? 83 FB 01 0F 85 ?? ?? ?? ?? 48 8B CF", 1)]
    public partial void ChangeToBattle(GameMode* mode);

    /// <summary>The sequence's scene with this ID (a kamui scene object), or null if it was never created.</summary>
    public void* FindScene(SceneId scene)
    {
        var head = SceneList;
        if (head == null)
        {
            return null;
        }

        for (var node = head->Next; node != null && node != head; node = node->Next)
        {
            if (node->Id == scene)
            {
                return node->Scene;
            }
        }

        return null;
    }

    /// <summary>
    /// Versus only: fills the versus rules (match type, round count, random seed) into
    /// <see cref="Match.MatchSettings"/>, through the sequence's vtable +0x38 (+5D5D6A0). Versus calls it right after
    /// <see cref="ChangeToMakuai"/>. Other modes' sequences have other functions in that slot.
    /// </summary>
    public void PrepareVersusMatch()
    {
        fixed (GameSequence* self = &this)
        {
            var vtable = *(delegate* unmanaged<GameSequence*, void>**)self;
            vtable[7](self);
        }
    }

    /// <summary>Changes to one of the scenes above. Returns false for other scenes.</summary>
    public bool ChangeScene(SceneId scene)
    {
        var mode = Mode;
        switch (scene)
        {
            case SceneId.CharacterSelect: ChangeToCharacterSelect(&mode); return true;
            case SceneId.StageSelect: ChangeToStageSelect(&mode); return true;
            case SceneId.SideSelect: ChangeToSideSelect(&mode); return true;
            case SceneId.DifficultySelect: ChangeToDifficultySelect(&mode); return true;
            case SceneId.Makuai: ChangeToMakuai(&mode); return true;
            case SceneId.Battle: ChangeToBattle(&mode); return true;
            default: return false;
        }
    }
}

/// <summary>A node of <see cref="GameSequence.SceneList"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public unsafe struct SceneNode
{
    [FieldOffset(0x0)] public SceneNode* Next;
    [FieldOffset(0x8)] public SceneNode* Previous;
    [FieldOffset(0x10)] public SceneId Id;
    [FieldOffset(0x18)] public void* Scene;
}

/// <summary>The block the sequence manager passes to the current sequence every frame (a local of the manager's
/// tick). Scenes report through <see cref="SceneResult"/>; a sequence asks for another mode by setting
/// <see cref="NextMode"/> and <see cref="ChangeMode"/>. The name is ours.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public unsafe struct SequenceControl
{
    /// <summary>Mode to switch to when <see cref="ChangeMode"/> is set.</summary>
    [FieldOffset(0x8)] public GameMode NextMode;

    /// <summary>Destroy and rebuild the target mode's sequence if it already exists.</summary>
    [FieldOffset(0xC)] public bool RecreateSequence;

    /// <summary>Set by the sequence: after its update the manager ends it and starts <see cref="NextMode"/>.</summary>
    [FieldOffset(0xD)] public bool ChangeMode;

    /// <summary>Result the current scene reported this frame: 0 none, 1 back, 2 done/decided, others scene
    /// specific. The sequence clears it once read.</summary>
    [FieldOffset(0x10)] public int SceneResult;

    /// <summary>Detail of <see cref="SceneResult"/>, such as the choice on the after-battle menu.</summary>
    [FieldOffset(0x14)] public int SceneResultParam;

    /// <summary>The manager's task context.</summary>
    [FieldOffset(0x18)] public void* TaskContext;
}
