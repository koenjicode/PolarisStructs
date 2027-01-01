# Contributing to PolarisStructs

Thanks for wanting to help! There is a lot of the game left to map. New structs, functions and signatures are welcome, and so are better names and fixes for wrong offsets.

If you've found something but don't want to write the code, you can open an issue.

## Before you start

Most changes can go straight to a pull request; however, make sure you've read the steps present in Pull requests. For something big, such as renaming or moving many types, open an issue first so we can talk it through.

The README explains [how to build the library](README.md#building) and how to write [structs](README.md#structs), [functions](README.md#functions) and [signatures](README.md#signatures).

## Mapping the game

- Build without warnings. A warning fails the build.
- Work from the newest game version in the README's [table](README.md#supported-game-versions) if you can.
- Map **only** the fields you're sure about.
- Verify everything through static analysis or by playtesting before you submit it.
- Give types and members a `///` comment when the name is not clear, such as units, what a value means, or when a pointer is null.
- If you know the game's original name for something, put it in the comment.
- Make sure each signature matches one place in the exe, or that all its matches lead to the same address.
- Do not make any changes to `vendor`.

## Where your work comes from

Everything here has to come from your own research, or from a project whose license lets us use it. Please don't copy:

- code from Unreal Engine's source, which is under Epic's license
- anything from leaked game files or leaked source code
- code from other TEKKEN tools, unless their license allows it

If you used another project, link to it in your pull request.

## Pull requests

Keep each pull request to one change, and tell us:

- which game version you used
- how you found it, such as in reverse engineering software (Ghidra, etc.) or from another project
- whether you tested it in the game, or only worked it out from static analysis
- where you used an LLM, if you did

You're responsible for the code you submit, so make sure you understand it, can explain it and have verified it.

Your contribution will be under the [MIT license](LICENSE).