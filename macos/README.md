# Running the mods on macOS

> **Status: experimental.** On Apple silicon, the mods work in the Mac game, but only with a patched MelonLoader. Stock MelonLoader 0.7.5 crashes this game at startup. See [what has been tested](#what-has-been-tested).

## Requirements

- **Idle Slayer from Steam.** The App Store version is an iPhone and iPad app, and MelonLoader cannot load into it.
- **[MelonLoader 0.7.5](https://github.com/LavaGang/MelonLoader/releases/tag/v0.7.5).** Extract `MelonLoader.MacOS.arm64.zip` into the game folder, next to the `.app`, then patch it as described below:
  `~/Library/Application Support/Steam/steamapps/common/Idle Slayer`
  The patch is for Apple silicon only. Intel Macs (`MelonLoader.MacOS.x64.zip`) have not been tested.
- **[.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)** to build the mods and the MelonLoader patch. Older SDKs cannot compile the C# 14 code in `IdleSlayerMods.Common`.

## Patch MelonLoader (Apple silicon)

[`melonloader-0.7.5-osx-arm64.patch`](melonloader-0.7.5-osx-arm64.patch) fixes the startup crash. It reuses parts of Igorchk's [MelonLoader pull request 1231](https://github.com/LavaGang/MelonLoader/pull/1231). Run these from the root of this repository, with the game closed:

```bash
PATCH="$PWD/macos/melonloader-0.7.5-osx-arm64.patch"
GAME="$HOME/Library/Application Support/Steam/steamapps/common/Idle Slayer"

git clone --branch v0.7.5 https://github.com/LavaGang/MelonLoader.git ../MelonLoader-macos
cd ../MelonLoader-macos
git apply "$PATCH"
for project in MelonLoader/MelonLoader.csproj Dependencies/Il2CppAssemblyGenerator/Il2CppAssemblyGenerator.csproj; do
    dotnet build "$project" -c Release -f net6 -p:Platform=arm64 -p:ForceRID=osx-arm64 -p:Version=0.7.5 "-p:SolutionDir=$PWD/"
done

# Replace the two changed DLLs, keeping each original next to it as .orig
for dll in net6/MelonLoader.dll Dependencies/Il2CppAssemblyGenerator/Il2CppAssemblyGenerator.dll; do
    cp -n "$GAME/MelonLoader/$dll" "$GAME/MelonLoader/$dll.orig"
    cp "Output/Release/osx-arm64/MelonLoader/$dll" "$GAME/MelonLoader/$dll"
done
```

To undo this, copy each `.orig` file back over its DLL. Reinstalling MelonLoader also removes the patch.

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

## What has been tested

Tested on one Apple silicon Mac with macOS 27.2.1, Idle Slayer 7.4.4 from Steam and the patched MelonLoader 0.7.5:

- MelonLoader starts and generates its assemblies. With no mods, the game ran for a minute without problems.
- `IdleSlayerMods.Common` loads when the game is started from Steam, applies its patches, backs up the saves and reaches the game itself. Quitting normally worked.
- The "Mods Core" label on the title screen is clear of the screen edge and the game version at three window shapes, according to positions logged from the game.
- All the mods in the solution compile against the libraries generated from the Mac game.
- `BonusStageCompleter` loads and reaches the title screen.
- `AutoBoost`, `DoorPuzzleSkip`, `GameSpeedChanger`, `IdleConfig`, `OneHitBossFights`, `RestoreLastMap` and `RevealMimics` have been used together in normal play, with no mod errors in the log of the longest session. Not every feature of each mod was checked.

Not tested yet:

- Gameplay with `BonusStageCompleter`, and loading `PathBuilder`.
- Loading another save while the game is running, since the fix for old components being kept.
- Intel Macs.

Known issue: the game sometimes crashes when it is stopped with a kill signal while the core mod is loaded. The cause is not known.
