namespace PolarisStructs.Tekken.Battle;

/// <summary>Type hashes the battle code registers its modules under (constants in the game's data).</summary>
public enum ModuleType : uint
{
    PlayerManager = 0xC7ECD634,
    Stage = 0xEDFEC9B0,
    Battle = 0x472D4C0B,
    GameMode = 0x52EE9A9E,
    Training = 0xA9AC0036,
}

/// <summary>The battle modules by type hash: the main way into battle state.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe partial struct ModuleRegistry
{
    /// <summary>The registry (+18E7AC0 in 3.03.05; +18E6A60 in 3.03). Resolved through a call site. The virtual call's
    /// offset at the end is left open, because 3.03.05 moved it.</summary>
    [MemberFunction("E8 ?? ?? ?? ?? 48 8D 15 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B C8 E8 ?? ?? ?? ?? 48 8B D3 48 8B C8 4C 8B 00 41 FF 90 ?? ?? 00 00", 1)]
    public static partial ModuleRegistry* Instance();

    /// <summary>The module registered under <c>*typeHash</c>, or null (+18E6910).</summary>
    [MemberFunction("4C 8B 41 10 44 8B 0A 49 8B 88 28 01 00 00 49 8B 90 00 01 00 00")]
    public partial void* FindByTypeId(uint* typeHash);

    public void* Find(ModuleType type)
    {
        var hash = (uint)type;
        return FindByTypeId(&hash);
    }

    /// <summary>The module of this type, or null when it or the registry does not exist.</summary>
    public static T* Get<T>(ModuleType type) where T : unmanaged
    {
        var registry = Instance();
        return registry == null ? null : (T*)registry->Find(type);
    }
}
