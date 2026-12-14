namespace PolarisStructs.Tekken.Flow;

/// <summary>The game's stage select. With <see cref="UseQuickSelect"/> it is the stage list of the Quick Select panel
/// (<c>WBP_UI_QuickSelect_SS</c>). Create one, set it up, <see cref="Start"/> it, and <see cref="Destroy"/> it once
/// <see cref="IsFinished"/>. It runs on the game's task system: it loads, takes input, plays its sounds and fills the button help
/// itself. The name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x118)]
public unsafe partial struct StageList
{
    /// <summary><see cref="GetResult"/> after a stage was chosen. Going back gives 9 with <see cref="UseQuickSelect"/>.</summary>
    public const int Decided = 1;

    /// <summary>The stage ID for "no stage".</summary>
    public const int NoStage = 0xFF;

    /// <summary>Creates a stage select (+60179C0), through its call in the Quick Select panel.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8B D8 48 8D 05 ?? ?? ?? ?? 48 89 45 F0 48 89 5D F8 48 8D 4F 10 48 8B 57 18 48 3B 57 20 74 0E 0F 10 45 F0 0F 11 02 48 83 47 18 10 EB 09 4C 8D 45 F0 E8 ?? ?? ?? ?? 48 8B 03 48 8B CB FF 50 20")]
    public static partial StageList* Create();

    /// <summary>Destructor. Also removes the widget, which stays on the screen until then.</summary>
    [VirtualFunction(0)]
    public partial void Destroy(bool free);

    /// <summary>Whether the player chose a stage or went back (+5FECF30).</summary>
    [VirtualFunction(1)]
    public partial bool IsFinished();

    /// <summary>0 while it runs, then <see cref="Decided"/> or another number for going back.</summary>
    [VirtualFunction(2)]
    public partial int GetResult();

    /// <summary>Clears an unmapped setting, which the Quick Select panel does first.</summary>
    [VirtualFunction(4)]
    public partial void ResetMode();

    /// <summary>Starts it (+5FF8AB0).</summary>
    [VirtualFunction(8)]
    public partial void Start();

    /// <summary>The chosen stage, once <see cref="GetResult"/> is <see cref="Decided"/>.</summary>
    [VirtualFunction(9)]
    public partial int GetStageId();

    /// <summary>Makes it the Quick Select panel's list, without the Random entry.</summary>
    [VirtualFunction(12)]
    public partial void UseQuickSelect();

    /// <summary>Sets the stage the cursor starts on. <see cref="NoStage"/>, or one that isn't in the list, is the first.</summary>
    [VirtualFunction(13)]
    public partial void SetInitialStage(int stageId);

    /// <summary>Sets the widget's layer.</summary>
    [VirtualFunction(15)]
    public partial void SetZOrder(int zOrder);
}
