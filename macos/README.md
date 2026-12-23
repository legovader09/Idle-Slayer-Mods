# Running the mods on macOS

> **Status: experimental.** The mods build for macOS, but they have not been tested in the Mac game yet.

## Requirements

- **Idle Slayer from Steam.** The App Store version is an iPhone and iPad app, and MelonLoader cannot load into it.
- **[MelonLoader](https://github.com/LavaGang/MelonLoader/releases) 0.7.4 or newer**, the first version with Apple silicon support. Use `MelonLoader.MacOS.arm64.zip` on Apple silicon or `MelonLoader.MacOS.x64.zip` on Intel, and extract it into the game folder, next to the `.app`:
  `~/Library/Application Support/Steam/steamapps/common/Idle Slayer`
- **[.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)** to build the mods. Older SDKs cannot compile the C# 14 code in `IdleSlayerMods.Common`.

## Install

1. Back up your save.
2. Run `macos/setup.sh`. It checks the game and MelonLoader, repairs a known fault in MelonLoader's launch script if it is present, and prints the launch option to paste into Steam.
3. Start the game once from Steam and let MelonLoader finish generating its assemblies. The first start is slow.
4. Quit the game, then build and install the core mod on its own first:
   `dotnet build IdleSlayerMods.Common/IdleSlayerMods.Common.csproj -c Release`
5. Once that works, build a single mod the same way, or all of them with `dotnet build IdleSlayerMods.sln -c Release`.

A build copies each mod into the game's `Mods` folder when MelonLoader is installed there. If the game is somewhere else, pass its folder to the scripts as the first argument, and to the build with `-p:IdleSlayerGameDir="/path/to/Idle Slayer"`.

After a game update, run `macos/update-libraries.sh` to refresh the DLLs in `Libraries`. It is the macOS version of `Update-Libraries.ps1`.

## Troubleshooting

- The log is `MelonLoader/Latest.log` in the game folder.
- To play without mods, clear the launch option in Steam.
- `Patched 0 method(s)` under "Applying Caller Patches" is expected on Apple silicon, because that scan only understands x86 code.
