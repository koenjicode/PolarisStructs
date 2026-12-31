namespace PolarisStructs.Tekken.Flow;

/// <summary>The loading screen scene before a battle (<see cref="SceneId.Makuai"/>). Its load task (+5CAD080) runs on
/// the scene's first update after it is created.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0xA8)]
public unsafe struct MakuaiScene
{
    /// <summary>Load both fighters and the stage from <see cref="Match.MatchSettings"/> again. The load task sets it
    /// for Arcade and a few other modes. Versus leaves it clear, because its selection screens have loaded the picks
    /// already.</summary>
    [FieldOffset(0x9A)] public bool ReloadAll;
}
