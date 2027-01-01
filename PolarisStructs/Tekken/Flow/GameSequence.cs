namespace PolarisStructs.Tekken.Flow;

/// <summary>Game modes, as the IDs of the sequences that run them. The game has about 75 (0..0x4A); only the ones we
/// are sure of are named.</summary>
public enum GameMode
{
    /// <summary>Arcade Battle (its sequence has the difficulty select and arcade game-over scenes).</summary>
    Arcade = 0x01,

    /// <summary>The start-up screens and the title screen.</summary>
    Title = 0x03,
    MainMenu = 0x05,

    /// <summary>The main story (first item of the Story tab).</summary>
    Story = 0x09,

    /// <summary>The DLC story (the Story tab item with the DLC story text).</summary>
    StoryDlc = 0x0A,
    CharacterEpisodes = 0x0C,
    FightLounge = 0x0D,

    /// <summary>Watching someone else's match.</summary>
    Spectating = 0x0E,
    TekkenShop = 0x0F,
    Leaderboards = 0x10,

    /// <summary>A Player Match room.</summary>
    PlayerMatchRoom = 0x14,

    /// <summary>Player Match, before the player is in a room.</summary>
    PlayerMatch = 0x16,

    /// <summary>The battle of an online match of any kind.</summary>
    OnlineBattle = 0x17,

    /// <summary>Between choosing Ranked and waiting for the match in <see cref="Practice"/>.</summary>
    OnlineMatchSetup = 0x18,

    /// <summary>Versus, 1P vs 2P: both slots <see cref="Match.PlayerControlType.Human"/>; starts on character select.</summary>
    VersusPlayerVsPlayer = 0x1A,

    /// <summary>Versus, 1P vs CPU: 2P is <see cref="Match.PlayerControlType.Cpu"/>; starts on the side select.</summary>
    VersusPlayerVsCpu = 0x1B,

    /// <summary>Versus, CPU vs CPU: both slots CPU; starts on character select.</summary>
    VersusCpuVsCpu = 0x1C,

    /// <summary>Practice: the main menu's Practice item (menu mode 7). Its sequence opens character select first.
    /// Waiting for an online match also runs it.</summary>
    Practice = 0x1E,

    /// <summary>Watching a replay.</summary>
    Replay = 0x1F,

    /// <summary>The Replay &amp; Tips menu.</summary>
    ReplayAndTips = 0x21,

    /// <summary>Tekken Ball, 1P vs 2P (main menu mode 0x24, parameter 1). Opens character select first.</summary>
    TekkenBallPlayerVsPlayer = 0x22,

    /// <summary>Tekken Ball, 1P vs CPU (main menu mode 0x24, parameter 2). Opens character select first.</summary>
    TekkenBallPlayerVsCpu = 0x23,
    Gallery = 0x2E,
    Options = 0x2F,
    Accessibility = 0x3D,
    Jukebox = 0x3E,

    /// <summary>Choosing a character to customise, and dressing them.</summary>
    CharacterCustomization = 0x40,
    PlayerCustomization = 0x41,
    PlayData = 0x45,
    Community = 0x46,

    /// <summary>Waiting for an online Tekken Ball match.</summary>
    TekkenBallQueue = 0x49,

    /// <summary>Waiting for a Ghost vs Ghost match.</summary>
    GhostVsGhostQueue = 0x4A,
}

/// <summary>Screens ("scenes") a sequence switches between. The names come from the game's classes
/// (kamui::scene::*Scene).</summary>
public enum SceneId : uint
{
    None = 0,

    /// <summary>The starting logos, before <see cref="Title"/>. It starts its work on its first update, so skipping its
    /// updates holds it.</summary>
    Logo = 0x5C0F39D1,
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
    /// (constructor +5CD4DA0).</summary>
    PracticeBattle = 0x42597774,
    GameOver = 0x140B7354,
    ArcadeGameOver = 0x850C2174,
    Staffroll = 0xA27A239B,
    Gallery = 0xD890469D,
    JukeBox = 0xE846FEC2,
    ReplaySelect = 0x4BD1C456,
}

/// <summary>A game mode's sequence (kamui::sequence): owns the mode's scenes, switches between them, and asks for the
/// next mode through <see cref="SequenceControl"/>. Each mode's class adds fields after +0x88.</summary>
/// <remarks>The sequence manager calls the update (vtable +0x8) every frame. It runs <see cref="UpdateScene"/>, then
/// reads the scene's result and changes scene or mode.</remarks>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x88)]
public unsafe partial struct GameSequence
{
    /// <summary>The mode this sequence runs.</summary>
    [FieldOffset(0x8)] public GameMode Mode;

    /// <summary>Key of the mode's context in the game context.</summary>
    [FieldOffset(0xC)] public uint ModeHash;

    /// <summary>Head of the scene list, the nodes of a <c>std::unordered_map</c>. A scene is added the first time the
    /// sequence changes to it. Use <see cref="FindScene"/>.</summary>
    [FieldOffset(0x20)] public SceneNode* SceneList;

    /// <summary>The scene running now.</summary>
    [FieldOffset(0x70)] public SceneId CurrentScene;

    /// <summary><see cref="SequenceControl.TaskContext"/> of the last update. The scene changes need it.</summary>
    [FieldOffset(0x78)] public void* TaskContext;

    /// <summary>Runs the current scene for one frame (+5D3D530) and sets <see cref="TaskContext"/>. The scene writes
    /// its result into the control block.</summary>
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

    /// <summary>Changes to the loading screen before a battle (+5CFE8D0). Versus calls <see cref="PrepareVersusMatch"/>
    /// right after it.</summary>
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

    /// <summary>Fills the versus rules (match type, rounds, random seed) into <see cref="Match.MatchSettings"/>
    /// (+5D5D6A0, vtable +0x38). Versus calls it right after <see cref="ChangeToMakuai"/>. Versus only: other modes
    /// have other functions in that slot.</summary>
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

/// <summary>The block the sequence manager passes to the current sequence every frame. Scenes report through
/// <see cref="SceneResult"/>; a sequence asks for another mode by setting <see cref="NextMode"/> and
/// <see cref="ChangeMode"/>.</summary>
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
