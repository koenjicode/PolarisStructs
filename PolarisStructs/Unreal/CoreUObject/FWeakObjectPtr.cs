namespace PolarisStructs.Unreal.CoreUObject;

/// <summary>Unreal's weak pointer to an object: its slot in the <see cref="FUObjectArray"/> and the serial number the slot had.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x8)]
public unsafe struct FWeakObjectPtr
{
    [FieldOffset(0x0)] public int ObjectIndex;
    [FieldOffset(0x4)] public int ObjectSerialNumber;

    /// <summary>The object, or null when there is none or it is gone. Call it on the game thread.</summary>
    public readonly UObject* Get()
    {
        if (ObjectSerialNumber == 0)
            return null;
        var item = FUObjectArray.Instance()->ObjObjects.GetItem(ObjectIndex);
        return item == null || item->SerialNumber != ObjectSerialNumber ? null : item->Object;
    }
}
