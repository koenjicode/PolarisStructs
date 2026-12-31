using PolarisStructs.Interop.Generated;

namespace PolarisStructs;

/// <summary>Resolves every signature in PolarisStructs against the running game. Hemisphere calls
/// <see cref="Initialize"/> once, before any plugin loads.</summary>
/// <remarks>What holds for every struct here: only what Hemisphere needs is mapped. Names under <c>Tekken</c> are ours
/// unless the comment gives the game's own. <c>+185B220</c> is an offset from the start of the exe. 3.03 is the build
/// with PE timestamp 1794591136, 3.03.05 the one with 1796739071.</remarks>
public static class PolarisStructsInit
{
    private static readonly Lock Gate = new();

    public static bool IsInitialized { get; private set; }

    /// <summary>Scans the game image and fills every generated function pointer and static address.</summary>
    /// <param name="moduleBase">Base address of <c>Polaris-Win64-Shipping.exe</c>.</param>
    /// <param name="moduleSize">Size of its image in bytes.</param>
    /// <param name="cacheFile">Optional JSON cache of resolved offsets, so later starts skip the scan.</param>
    /// <param name="gameVersion">Key of the cache, such as the exe's PE timestamp. A cache with another key is
    /// discarded.</param>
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
