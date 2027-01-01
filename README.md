# PolarisStructs

PolarisStructs is a C# library for reading TEKKEN 8's native objects and calling its native functions from inside the running game. The project aims to map the game's own classes and some Unreal Engine types.

The library is written for [Hemisphere](https://github.com/koenjicode/Hemisphere), a C# plugin framework for TEKKEN 8. It maps only what Hemisphere has needed so far. The design follows [FFXIVClientStructs](https://github.com/aers/FFXIVClientStructs), and the library uses its source generator.

This library is unsafe. Its types are explicit-layout structs over the game's memory, and most calls go through pointers. A null pointer or a wrong offset can crash the game.

## Supported game versions

| Game version | PE timestamp | Signatures found |
| --- | --- | --- |
| 3.03.05 | 1796739071 | 92 of 92 |
| 3.03 | 1794591136 | 91 of 92 |

3.03 is missing the signature in `ExtraProperty.cs`.

A signature that is found shows where a function or global is. It does not show that every struct offset is right. Some offsets come from static analysis and have not been checked in the game. Comments in the code say which version an address or layout comes from where that matters.

## For library users

### Using it in a Hemisphere plugin

Hemisphere's plugin SDK already references PolarisStructs, and Hemisphere initializes it before any plugin loads. Add the `using` lines you need and leave `PolarisStructs.dll` out of your plugin's folder.

This prints the health of player 1:

```csharp
using PolarisStructs.Tekken.Battle;

public static unsafe void PrintHealth()
{
    var players = PlayerManager.Instance();
    if (players == null)
    {
        return; // Not in a battle.
    }

    var player = players->GetPlayer(0);
    if (player != null)
    {
        Console.WriteLine($"{player->Health.FixedValue} / {player->MaxHealth.FixedValue}");
    }
}
```

The SDK turns on `AllowUnsafeBlocks` for you.

### Using it without Hemisphere

Your code must run inside the game's process, and your project needs `AllowUnsafeBlocks` set to `true`. Call `Initialize` once, before you use anything else:

```csharp
using System.Diagnostics;
using PolarisStructs;

var module = Process.GetCurrentProcess().MainModule!;
var missing = PolarisStructsInit.Initialize(
    module.BaseAddress,
    module.ModuleMemorySize,
    new FileInfo("PolarisStructs.cache.json"),
    gameVersion);

foreach (var name in missing)
{
    Console.WriteLine($"Signature not found: {name}");
}
```

`Initialize` scans the game's code for every signature and returns the names of those it did not find. Calling a member whose signature is missing throws an exception.

The last two arguments are optional. The cache file stores the addresses that were found, so later starts can skip the scan. `gameVersion` is a string that must change with every game build, because a cache from another build holds wrong addresses. Hemisphere uses the exe's PE timestamp.

### Finding your way around

| Namespace | Contents |
| --- | --- |
| `PolarisStructs.Tekken.Battle` | Players, rounds, stages, battle events and the global game context |
| `PolarisStructs.Tekken.Match` | Match settings and player info |
| `PolarisStructs.Tekken.Flow` | Game modes, scenes, menus and dialogs |
| `PolarisStructs.Tekken.Data` | Data tables, the fighter roster, options, profiles and save data |
| `PolarisStructs.Tekken.Sound` | The sound manager |
| `PolarisStructs.Tekken.Ui` | The Jukebox |
| `PolarisStructs.Tekken.Common` | `SecureInt` |
| `PolarisStructs.Unreal` | `UObject`, `UClass`, `FName`, `FText`, `TArray` and other engine types |

Most singletons have a static `Instance()` method. Many return null while the object does not exist, such as the battle modules outside a battle. Check the result before you use it.

### Caveats

- **Strings.** Unreal strings are UTF-16, like C# strings. `FName` and `FString` have `ToString()`, and `FName.FromString` makes a name from a C# string.
- **`StdString`.** Some of the game's own data uses `std::string` instead, which is mapped as `StdString`.
- **Arrays.** `TArray<T>` is a view of an Unreal array. You can read and change its elements through `AsSpan()`, but you can't grow or free it.
- **Protected values.** The game stores health and some other values as `SecureInt`. Read them with `Value` or `FixedValue`. Don't write to them, because the game checks them every battle frame and reports a mismatch.
- **Threads.** Some members must be called on the game thread. Their comments say so.

## For library developers

### Building

You need the .NET 10 SDK.

```powershell
dotnet build PolarisStructs.slnx
```

Hemisphere's build looks for this repository in a folder named `PolarisStructs` next to its own. To use another place, set the MSBuild property `PolarisStructsRoot`, with a trailing slash.

To read the generated code, build with `-p:EmitGenerated=true`. The files are written to `PolarisStructs/Generated`, which git ignores.

### Structs

```csharp
[GenerateInterop]
[StructLayout(LayoutKind.Explicit, Size = 0x15B0)]
public unsafe partial struct GameContext
{
    [FieldOffset(0x15AC)] public bool IsBattlePaused;
}
```

Every field needs a `FieldOffset`. A struct that uses the generator must be `partial` and have `[GenerateInterop]`.

Names under `Tekken` are ours unless the comment gives the game's own name. Types under `Unreal` use Unreal's names. An address such as `+185B220` in a comment is an offset from the start of the exe.

### Inheritance

`[Inherits<T>]` gives a struct the members of its base. The base needs `[GenerateInterop(isInherited: true)]`.

```csharp
[GenerateInterop]
[Inherits<UObject>]
[StructLayout(LayoutKind.Explicit, Size = 0x758)]
public unsafe partial struct EventDispatcherObject
```

### Fixed-size arrays

```csharp
[FieldOffset(0x40), FixedSizeArray] internal FixedSizeArray2<BattleSideRecord> _sides;
```

The generator adds a `Span<BattleSideRecord>` property named `Sides`.

### Functions

Declare a function as a `partial` method with one of these attributes. The generator writes the body and passes `this` for instance methods.

`[MemberFunction]` finds a function by its signature. It also works for static functions.

```csharp
[MemberFunction("83 B9 20 0C 00 00 00 75 15 83 B9 A4 03 00 00 01")]
public partial bool IsDoingRageArts();
```

If the start of the function has no unique signature, use the signature of a call to it. The second argument is the position of the call's 4-byte relative address, which the resolver follows:

```csharp
[MemberFunction("E8 ?? ?? ?? ?? 48 8B F8 48 85 C0 74 49 0F BE 5B 18", 1)]
public partial Match.MatchSettings* GetMatchSettings();
```

`[VirtualFunction]` calls a function by its index in the object's virtual table.

```csharp
[VirtualFunction(77)]
public partial void ProcessEvent(UFunction* function, void* parameters);
```

`[StaticAddress]` returns the address of a global. The second argument is the position of the relative address in the signature. Set `isPointer: true` when the global holds a pointer to the object instead of the object itself.

```csharp
[StaticAddress("48 8B 05 ?? ?? ?? ?? 0F B6 F2", 3, isPointer: true)]
public static partial SaveData* Instance();
```

### Signatures

Write two characters per byte and `??` for a wildcard. Use wildcards for relative addresses, because they change with every build. A signature should match one place in the exe's `.text` section. If it matches more, every match must lead to the same address.

`tools/sigmaker.py` makes and checks signatures with Ghidra. It has fixed paths to a Ghidra setup outside this repository, so change the paths at the top of the file before you use it.

## Contributing

Contributions are welcome! Before you open a pull request, please read the [contribution guidelines](CONTRIBUTING.md).

## LLM usage

This codebase uses LLMs in the following areas:

- reverse engineering assistance with Ghidra, finding functions, offsets and structures
- code assistance with the structs and tools
- drafting documentation and comments

Every change that goes into PolarisStructs has been reviewed and and I take responsibility for what gets merged.

## Credits

- [aers](https://github.com/aers) and the [FFXIVClientStructs contributors](https://github.com/aers/FFXIVClientStructs/graphs/contributors), for InteropGenerator and the design this library follows.
- [Sergio Pedri](https://github.com/Sergio0694), for [ComputeSharp](https://github.com/Sergio0694/ComputeSharp), which InteropGenerator takes code from. See [its third-party licenses](vendor/InteropGenerator/ThirdPartyLicenses.txt).

## License

PolarisStructs is under the [MIT license](LICENSE).

##### PolarisStructs is not affiliated with Bandai Namco Entertainment Inc. (BNEI) in any way.