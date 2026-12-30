namespace PolarisStructs.Tekken.Flow;

/// <summary>A task of the game's task system, which runs a function in a fiber of its own and goes on with it each frame. The
/// name is ours.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x68)]
public unsafe partial struct GameTask
{
    /// <summary>The handle from <see cref="Create"/>. The system clears it when the function has returned.</summary>
    [FieldOffset(0x28)] public GameTask** Handle;

    /// <summary>Asks the system to end the task: its next wait then throws a C++ exception through the function.</summary>
    [FieldOffset(0x31)] public bool IsCancelled;

    /// <summary>Starts a task (+58DA9E0 in 3.03.05) that calls <c>function(argument, fiber*)</c>.</summary>
    /// <param name="priority">The game passes 5 for menus.</param>
    /// <param name="function">What to run.</param>
    /// <param name="unused">Not read.</param>
    /// <param name="argument">The function's first parameter.</param>
    /// <param name="stackSize">Which stack size; 0 for the ordinary one.</param>
    /// <returns>A handle of 8 bytes from the game's allocator, for the caller to free. To end the task early, set
    /// <see cref="IsCancelled"/> and clear <see cref="Handle"/> first.</returns>
    [MemberFunction("48 89 5C 24 08 48 89 6C 24 10 48 89 74 24 18 57 41 54 41 55 41 56 41 57 48 83 EC 50 4D 8B F9 4C 8B E2")]
    public static partial GameTask** Create(int priority, nint function, nint unused, nint argument, int stackSize);
}
