using PolarisStructs.Interop.Generated;

namespace PolarisStructs;

/// <summary>Resolves every signature in PolarisStructs against the running game. The host (Hemisphere) calls
/// <see cref="Initialize"/> once, on start-up, before any plugin touches a struct.</summary>
public static class PolarisStructsInit
{
    private static readonly Lock Gate = new();

    public static bool IsInitialized { get; private set; }

    /// <summary>Scans the game image and fills every generated function pointer and static address.</summary>
    /// <param name="moduleBase">Base address of <c>Polaris-Win64-Shipping.exe</c>.</param>
    /// <param name="moduleSize">Size of its image in bytes.</param>
    /// <param name="cacheFile">Optional JSON cache of resolved offsets, so later starts skip the scan.</param>
    /// <param name="gameVersion">Key for the cache; use something that changes with every game patch, such as the
    /// exe's PE timestamp. The cache is discarded when it does not match.</param>
    /// <returns>Signatures that did not resolve; members that use them throw or return null.</returns>
    public static IReadOnlyList<string> Initialize(nint moduleBase, int moduleSize, FileInfo? cacheFile = null, string gameVersion = "")
    {
        lock (Gate)
        {
            if (!IsInitialized)
            {
                var resolver = Resolver.GetInstance;
                resolver.Setup(moduleBase, moduleSize, 0, gameVersion, cacheFile);
                Addresses.Register();
                resolver.Resolve();
                IsInitialized = true;
            }

            return Resolver.GetInstance.Addresses
                .Where(static a => a.Value == 0)
                .Select(static a => a.Name)
                .ToList();
        }
    }
}
