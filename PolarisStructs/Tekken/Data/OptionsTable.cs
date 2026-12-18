namespace PolarisStructs.Tekken.Data;

/// <summary>MSVC's <c>std::vector</c> of rows of any type: first, last, end of storage.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x18)]
public unsafe struct StdVector
{
    [FieldOffset(0x0)] public byte* First;
    [FieldOffset(0x8)] public byte* Last;
    [FieldOffset(0x10)] public byte* End;

    /// <summary>The rows; <typeparamref name="T"/> has to be the vector's own row type.</summary>
    public readonly Span<T> As<T>() where T : unmanaged =>
        First == null ? Span<T>.Empty : new Span<T>(First, checked((int)((Last - First) / sizeof(T))));
}

/// <summary>Table 0x42, the Options menu: the top list and every settings page. Not one of the extracted
/// <c>.bin</c> files. The names are ours; layout from the page builder (+5F06280 in 3.03) and the top list (+5F05F20).</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x50)]
public struct OptionsTable
{
    /// <summary>Rows of the top Options list, <see cref="OptionsTopRow"/>.</summary>
    [FieldOffset(0x20)] public StdVector TopRows;

    /// <summary>The settings pages, <see cref="OptionsPageRow"/>; looked up by id with a linear search (+598FCB0).</summary>
    [FieldOffset(0x38)] public StdVector Pages;
}

/// <summary>A row of the top Options list.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x58)]
public struct OptionsTopRow
{
    /// <summary>Hash the Options scene maps to the next screen.</summary>
    [FieldOffset(0x0)] public uint Id;

    [FieldOffset(0x8)] public StdString TextKey;

    /// <summary>Rows with 0x33747215 here are left out of the list.</summary>
    [FieldOffset(0x28)] public uint Filter;

    /// <summary>Text key of the description line.</summary>
    [FieldOffset(0x30)] public StdString DescriptionKey;

    /// <summary>Button help preset shown while the row is selected.</summary>
    [FieldOffset(0x50)] public int NavBarPreset;
}

/// <summary>A settings page.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x48)]
public struct OptionsPageRow
{
    [FieldOffset(0x0)] public uint Id;

    [FieldOffset(0x8)] public StdString TitleKey;

    /// <summary>Picks the widget's layout variant (<c>bright</c>, <c>accessibility</c>, ...).</summary>
    [FieldOffset(0x28)] public uint Layout;

    /// <summary>The page's rows, <see cref="OptionsItemRow"/>.</summary>
    [FieldOffset(0x30)] public StdVector Items;
}

/// <summary>A row of a settings page.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x68)]
public struct OptionsItemRow
{
    [FieldOffset(0x0)] public uint Id;

    /// <summary>Hash of the row kind, see <see cref="OptionsItemKind"/>.</summary>
    [FieldOffset(0x4)] public uint Kind;

    [FieldOffset(0x8)] public StdString TextKey;

    /// <summary>The values, <see cref="OptionsValueRow"/>.</summary>
    [FieldOffset(0x28)] public StdVector Values;

    /// <summary>Text key of the description line (assumed: same place as the top list).</summary>
    [FieldOffset(0x40)] public StdString DescriptionKey;

    [FieldOffset(0x60)] public int NavBarPreset;
}

/// <summary>A value of a page row.</summary>
[StructLayout(LayoutKind.Explicit, Size = 0x30)]
public struct OptionsValueRow
{
    /// <summary>How the text is formatted; 0x2DD873B8 marks a plain text key.</summary>
    [FieldOffset(0x0)] public uint Format;

    [FieldOffset(0x8)] public StdString TextKey;

    [FieldOffset(0x28)] public int Argument;
    [FieldOffset(0x2C)] public int Argument2;
}

/// <summary>Row kind hashes (<see cref="OptionsItemRow.Kind"/>) and the widget row type the game sends for each.</summary>
public static class OptionsItemKind
{
    public const uint Select = 0x580223EF;
    public const uint Volume = 0x2943D56E;
    public const uint Volume10 = 0x9745142F;
    public const uint Button = 0x5B04B97B;
    public const uint SubWindow = 0x556B1A96;
    public const uint ButtonTable = 0x2BE775DB;

    public static string Name(uint kind) => kind switch
    {
        Select => "select",
        Volume => "volume",
        Volume10 => "volume10",
        Button => "button",
        SubWindow => "sub_window",
        ButtonTable => "button_table",
        _ => $"0x{kind:X8}",
    };
}
