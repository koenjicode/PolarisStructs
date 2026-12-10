namespace PolarisStructs.Unreal.CoreUObject;

/// <summary>The global table of every live <see cref="UObject"/> (UE's <c>GUObjectArray</c>).</summary>
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public unsafe partial struct FUObjectArray
{
    /// <summary>+9A62420 in the build with PE timestamp 1794591136.</summary>
    [StaticAddress("8B 05 ?? ?? ?? ?? 8B 1D ?? ?? ?? ?? 41 0F 45 C4", 2)]
    public static partial FUObjectArray* Instance();

    [FieldOffset(0x00)] public int ObjFirstGCIndex;
    [FieldOffset(0x04)] public int ObjLastNonGCIndex;
    [FieldOffset(0x08)] public int MaxObjectsNotConsideredByGC;
    [FieldOffset(0x0C)] public bool OpenForDisregardForGC;
    [FieldOffset(0x10)] public FChunkedFixedUObjectArray ObjObjects;

    /// <summary>Number of slots in use, including freed ones (whose object is null).</summary>
    public readonly int Count => ObjObjects.NumElements;

    /// <summary>The object at an index, or null for a free slot or an index out of range.</summary>
    public UObject* GetObject(int index)
    {
        var item = ObjObjects.GetItem(index);
        return item == null ? null : item->Object;
    }

    /// <summary>The first live object whose class (or a parent class) is named <paramref name="className"/>,
    /// such as <c>"EventDispatcherObject"</c>. Skips class default objects. Call it on the game thread.</summary>
    public UObject* FindFirstOf(string className)
    {
        var count = Count;
        for (var i = 0; i < count; i++)
        {
            var obj = GetObject(i);
            if (obj != null && !obj->IsDefaultObject && obj->IsA(className))
                return obj;
        }
        return null;
    }

    /// <summary>The live object with this path name, such as <c>"/Script/Polaris.Default__PolarisBlueprintLibrary"</c>.
    /// Linear search; cache the result. Call it on the game thread.</summary>
    public UObject* FindObject(string pathName)
    {
        var cut = pathName.AsSpan().LastIndexOfAny('.', ':');
        var name = cut < 0 ? pathName : pathName[(cut + 1)..];
        var count = Count;
        for (var i = 0; i < count; i++)
        {
            var obj = GetObject(i);
            if (obj != null && obj->NamePrivate.ToString() == name && obj->GetPathName() == pathName)
                return obj;
        }
        return null;
    }
}

/// <summary>The object table's storage: chunks of 64K <see cref="FUObjectItem"/>s.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x20)]
public unsafe struct FChunkedFixedUObjectArray
{
    public const int ElementsPerChunk = 64 * 1024;

    [FieldOffset(0x00)] public FUObjectItem** Objects;
    [FieldOffset(0x08)] public FUObjectItem* PreAllocatedObjects;
    [FieldOffset(0x10)] public int MaxElements;
    [FieldOffset(0x14)] public int NumElements;
    [FieldOffset(0x18)] public int MaxChunks;
    [FieldOffset(0x1C)] public int NumChunks;

    public readonly FUObjectItem* GetItem(int index)
    {
        if ((uint)index >= (uint)NumElements || Objects == null)
            return null;
        var chunk = Objects[index / ElementsPerChunk];
        return chunk == null ? null : chunk + index % ElementsPerChunk;
    }
}

/// <summary>One slot of the object table.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe struct FUObjectItem
{
    [FieldOffset(0x00)] public UObject* Object;
    [FieldOffset(0x08)] public int Flags;
    [FieldOffset(0x0C)] public int ClusterRootIndex;
    [FieldOffset(0x10)] public int SerialNumber;
}
