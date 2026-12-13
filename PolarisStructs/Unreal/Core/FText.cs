using System.Threading;

namespace PolarisStructs.Unreal.Core;

/// <summary>Unreal's localised text: a thread-safe shared reference to its data, plus flags.</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe partial struct FText
{
    [FieldOffset(0x0)] public void* Data;
    [FieldOffset(0x8)] public void* Controller;
    [FieldOffset(0x10)] public uint Flags;

    /// <summary>The text as a string the text owns (+2F4F040). <see cref="Data"/> must not be null.</summary>
    [MemberFunction("40 53 48 83 EC 20 48 8B D9 E8 ?? ?? ?? ?? 48 8B 0B 48 8B 01 48 83 C4 20 5B 48 FF 60 10")]
    public partial FString* GetString();

    /// <summary>Drops this reference and clears the text, as the engine's destructor does.</summary>
    public void Release()
    {
        var controller = (nint*)Controller;
        Data = null;
        Controller = null;
        if (controller == null || Interlocked.Decrement(ref *(int*)((byte*)controller + 0x8)) != 0)
        {
            return;
        }

        // The last strong reference destroys the text, the last weak one the controller.
        var vtable = (nint*)*controller;
        ((delegate* unmanaged<nint*, void>)vtable[0])(controller);
        if (Interlocked.Decrement(ref *(int*)((byte*)controller + 0xC)) == 0)
        {
            ((delegate* unmanaged<nint*, int, void>)vtable[1])(controller, 1);
        }
    }
}
