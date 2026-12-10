using System.Text;
using PolarisStructs.Unreal.Core;

namespace PolarisStructs.Unreal.CoreUObject;

/// <summary>Base of every reflected Unreal object.</summary>
[GenerateInterop(isInherited: true)]
[StructLayout(LayoutKind.Explicit, Size = 0x28)]
public unsafe partial struct UObject
{
    /// <summary><c>RF_ClassDefaultObject</c>.</summary>
    public const uint ClassDefaultObjectFlag = 0x10;

    [FieldOffset(0x08)] public uint ObjectFlags;
    [FieldOffset(0x0C)] public int InternalIndex;
    [FieldOffset(0x10)] public UClass* ClassPrivate;
    [FieldOffset(0x18)] public FName NamePrivate;
    [FieldOffset(0x20)] public UObject* OuterPrivate;

    /// <summary>Calls a UFunction on this object with a parameter block laid out like the function's parameters
    /// (return value last). Vtable slot 77 (+0x268), the slot every Blueprint event wrapper in the game calls.</summary>
    [VirtualFunction(77)]
    public partial void ProcessEvent(UFunction* function, void* parameters);

    public readonly bool IsDefaultObject => (ObjectFlags & ClassDefaultObjectFlag) != 0;

    public readonly string GetName() => NamePrivate.ToString();

    /// <summary>True if this object's class is <paramref name="type"/> or derives from it.</summary>
    public readonly bool IsA(UClass* type)
    {
        for (var c = (UStruct*)ClassPrivate; c != null; c = c->SuperStruct)
            if (c == (UStruct*)type)
                return true;
        return false;
    }

    /// <summary>True if this object's class, or one of its parents, is named <paramref name="className"/>
    /// (without the U/A prefix, as Unreal names classes: <c>"Actor"</c>, <c>"PolarisCharacterActor"</c>).</summary>
    public readonly bool IsA(string className)
    {
        for (var c = (UStruct*)ClassPrivate; c != null; c = c->SuperStruct)
            if (c->NamePrivate.ToString() == className)
                return true;
        return false;
    }

    /// <summary>Path such as <c>/Game/Maps/Stage.Stage:PersistentLevel.Actor_0</c>.</summary>
    public readonly string GetPathName()
    {
        var parts = new List<nint>();
        for (var o = (UObject*)Unsafe.AsPointer(ref Unsafe.AsRef(in this)); o != null; o = o->OuterPrivate)
            parts.Add((nint)o);

        var sb = new StringBuilder();
        for (var i = parts.Count - 1; i >= 0; i--)
        {
            var o = (UObject*)parts[i];
            if (i < parts.Count - 1)
            {
                // ':' after an outer that is not a package but sits directly in a package (a subobject delimiter).
                var outer = (UObject*)parts[i + 1];
                var outerIsPackage = outer->IsPackage;
                var outerOuterIsPackage = outer->OuterPrivate != null && outer->OuterPrivate->IsPackage;
                sb.Append(!outerIsPackage && outerOuterIsPackage ? ':' : '.');
            }
            sb.Append(o->GetName());
        }
        return sb.ToString();
    }

    /// <summary>Class name and path, such as <c>PolarisCharacterActor /Game/...</c>.</summary>
    public readonly string GetFullName() =>
        ClassPrivate == null ? GetPathName() : $"{((UObject*)ClassPrivate)->GetName()} {GetPathName()}";

    private readonly bool IsPackage =>
        ClassPrivate != null && ClassPrivate->NamePrivate.ToString() == "Package";

    /// <summary>The UFunction with this name on the object's class or its parents, or null.</summary>
    public readonly UFunction* FindFunction(string name) =>
        ClassPrivate == null ? null : ClassPrivate->FindFunctionByName(FName.FromString(name), 1);
}
