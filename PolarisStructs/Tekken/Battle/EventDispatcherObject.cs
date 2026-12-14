using PolarisStructs.Unreal.Core;
using PolarisStructs.Unreal.CoreUObject;

namespace PolarisStructs.Tekken.Battle;

/// <summary>The game's <c>UEventDispatcherObject</c>: about 115 Blueprint events of the battle, each fired with one struct of
/// parameters. There is one per world. Only the events Hemisphere uses are mapped.</summary>
/// <remarks>Offsets and field names are the game's own, from its reflection data.</remarks>
[GenerateInterop]
[Inherits<UObject>]
[StructLayout(LayoutKind.Explicit, Size = 0x758)]
public unsafe partial struct EventDispatcherObject
{
    public const int OnZoneBeginOffset = 0x128;
    public const int OnZoneEndOffset = 0x158;
    public const int OnTimeUpOffset = 0x268;
    public const int OnRageStateChangedOffset = 0x298;
    public const int OnRageArtsBeginOffset = 0x308;
    public const int OnRageArtsEndOffset = 0x318;
    public const int OnHitOffset = 0x348;
    public const int OnGuardOffset = 0x368;
    public const int OnWallHitOffset = 0x508;
    public const int OnWallBreakOffset = 0x518;

    /// <summary>The current world's dispatcher, or null when its game mode has none. Call it on the game thread. +2EACE80 in the
    /// build with PE timestamp 1794591136, behind the Blueprint function <c>GetEventDispatcherObject</c>.</summary>
    [MemberFunction("40 53 48 83 EC 20 E8 ?? ?? ?? ?? 48 8B D8 48 85 C0 74 74 E8 ?? ?? ?? ?? 48 8B 4B 10 48 83 C0 30 48 63 50 08 3B 51 38 7F 5E 48 8B 49 30 48 39 04 D1 75 54 48 8B 8B A0 03 00 00")]
    public static partial EventDispatcherObject* Instance();

    /// <summary>Heat starts ("Zone" is the game's name for Heat). Fired with <see cref="EventOnZoneBeginParam"/>.</summary>
    [FieldOffset(OnZoneBeginOffset)] public FMulticastScriptDelegate OnZoneBeginDelegate;

    /// <summary>Heat ends. Fired with <see cref="EventOnZoneEndParam"/>.</summary>
    [FieldOffset(OnZoneEndOffset)] public FMulticastScriptDelegate OnZoneEndDelegate;

    /// <summary>The round ran out of time. Fired with <see cref="EventOnTimeUpParam"/>.</summary>
    [FieldOffset(OnTimeUpOffset)] public FMulticastScriptDelegate OnTimeUpDelegate;

    /// <summary>A fighter enters or leaves Rage. Fired with <see cref="EventOnRageStateChangedParam"/>.</summary>
    [FieldOffset(OnRageStateChangedOffset)] public FMulticastScriptDelegate OnRageStateChangedDelegate;

    /// <summary>A Rage Art starts. Fired with <see cref="EventOnRageArtsBeginParam"/>.</summary>
    [FieldOffset(OnRageArtsBeginOffset)] public FMulticastScriptDelegate OnRageArtsBeginDelegate;

    /// <summary>A Rage Art ends. Fired with <see cref="EventOnRageArtsEndParam"/>.</summary>
    [FieldOffset(OnRageArtsEndOffset)] public FMulticastScriptDelegate OnRageArtsEndDelegate;

    /// <summary>An attack hits. Fired with <see cref="EventOnHitParam"/>.</summary>
    [FieldOffset(OnHitOffset)] public FMulticastScriptDelegate OnHitDelegate;

    /// <summary>An attack is blocked. Fired with <see cref="EventOnGuardParam"/>.</summary>
    [FieldOffset(OnGuardOffset)] public FMulticastScriptDelegate OnGuardDelegate;

    /// <summary>A fighter hits a wall. Fired with <see cref="EventOnWallHitParam"/>.</summary>
    [FieldOffset(OnWallHitOffset)] public FMulticastScriptDelegate OnWallHitDelegate;

    /// <summary>A wall breaks. Fired with <see cref="EventOnWallBreakParam"/>.</summary>
    [FieldOffset(OnWallBreakOffset)] public FMulticastScriptDelegate OnWallBreakDelegate;
}

/// <summary>The game's <c>EZoneType</c>.</summary>
public enum ZoneType : byte
{
    Normal = 0,
    Free = 1,
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnZoneBeginDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public struct EventOnZoneBeginParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;

    /// <summary>zone_type</summary>
    [FieldOffset(0x4)] public ZoneType Type;

    /// <summary>hit_pos</summary>
    [FieldOffset(0x8)] public FVector Position;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnZoneEndDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public struct EventOnZoneEndParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;

    /// <summary>is_doing_zone</summary>
    [FieldOffset(0x4)] public bool IsDoingZone;

    /// <summary>is_rage</summary>
    [FieldOffset(0x5)] public bool IsRage;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnTimeUpDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public struct EventOnTimeUpParam
{
    /// <summary>WinningPlayerId</summary>
    [FieldOffset(0x0)] public int WinningPlayerId;

    /// <summary>bMatchDraw</summary>
    [FieldOffset(0x4)] public bool IsMatchDraw;

    /// <summary>bGameDecided; the game always passes false (+5A8ADF0)</summary>
    [FieldOffset(0x5)] public bool IsGameDecided;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnRageStateChangedDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public struct EventOnRageStateChangedParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;

    /// <summary>isRage</summary>
    [FieldOffset(0x4)] public bool IsRage;

    /// <summary>isZone</summary>
    [FieldOffset(0x5)] public bool IsZone;

    /// <summary>isResume</summary>
    [FieldOffset(0x6)] public bool IsResume;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnRageArtsBeginDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x4)]
public struct EventOnRageArtsBeginParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnRageArtsEndDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x4)]
public struct EventOnRageArtsEndParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnHitDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public struct EventOnHitParam
{
    /// <summary>DamageCauser</summary>
    [FieldOffset(0x0)] public int DamageCauser;

    /// <summary>hit_player_id</summary>
    [FieldOffset(0x4)] public int HitPlayerId;

    /// <summary>Damage</summary>
    [FieldOffset(0x8)] public int Damage;

    /// <summary>position</summary>
    [FieldOffset(0x10)] public FVector Position;

    /// <summary>HitDirectionNormal</summary>
    [FieldOffset(0x28)] public FVector HitDirectionNormal;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnGuardDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public struct EventOnGuardParam
{
    /// <summary>DamageCauser</summary>
    [FieldOffset(0x0)] public int DamageCauser;

    /// <summary>Damage</summary>
    [FieldOffset(0x4)] public int Damage;

    /// <summary>position</summary>
    [FieldOffset(0x8)] public FVector Position;

    /// <summary>HitDirectionNormal</summary>
    [FieldOffset(0x20)] public FVector HitDirectionNormal;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnWallHitDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x40)]
public struct EventOnWallHitParam
{
    /// <summary>player_id</summary>
    [FieldOffset(0x0)] public int PlayerId;

    /// <summary>position</summary>
    [FieldOffset(0x8)] public FVector Position;

    /// <summary>Direction</summary>
    [FieldOffset(0x20)] public FVector Direction;

    /// <summary>Damage</summary>
    [FieldOffset(0x38)] public int Damage;
}

/// <summary>Parameters of <see cref="EventDispatcherObject.OnWallBreakDelegate"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x38)]
public struct EventOnWallBreakParam
{
    /// <summary>position</summary>
    [FieldOffset(0x0)] public FVector Position;

    /// <summary>Direction</summary>
    [FieldOffset(0x18)] public FVector Direction;

    /// <summary>wall_attribute</summary>
    [FieldOffset(0x30)] public int WallAttribute;

    /// <summary>player_id</summary>
    [FieldOffset(0x34)] public int PlayerId;
}
