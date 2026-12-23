#!/bin/bash
# Checks that the Mac (Steam) version of Idle Slayer and MelonLoader are ready for these mods,
# and prints the Steam launch option to use.
#
# Usage: macos/setup.sh [path to the "Idle Slayer" game folder]
set -euo pipefail

GAME_DIR="${1:-$HOME/Library/Application Support/Steam/steamapps/common/Idle Slayer}"
LAUNCHER="$GAME_DIR/melonloader-launch.sh"

fail() { echo "error: $*" >&2; exit 1; }

[ -d "$GAME_DIR" ] || fail "game folder not found: $GAME_DIR
Install Idle Slayer from Steam, or pass the game folder as the first argument."

shopt -s nullglob
apps=("$GAME_DIR"/*.app)
shopt -u nullglob
[ "${#apps[@]}" -eq 1 ] || fail "expected exactly one .app in $GAME_DIR, found ${#apps[@]}"
APP="${apps[0]}"

# App Store iPhone/iPad apps have a Wrapper folder instead of Contents/MacOS. MelonLoader cannot load into them.
[ -d "$APP/Contents/MacOS" ] || fail "$APP is not a native Mac app. The App Store (iPad) version cannot be modded; use the Steam version."
[ -f "$APP/Contents/Frameworks/GameAssembly.dylib" ] || echo "warning: GameAssembly.dylib not found in $APP; is this an IL2CPP build?" >&2
echo "Game:        $APP"

if [ ! -d "$GAME_DIR/MelonLoader" ] || [ ! -f "$GAME_DIR/MelonLoader.Bootstrap.dylib" ] || [ ! -f "$LAUNCHER" ]; then
    fail "MelonLoader is not installed in $GAME_DIR
Install version 0.7.4 or newer (first with Apple silicon support): https://github.com/LavaGang/MelonLoader/releases
On Apple silicon use MelonLoader.MacOS.arm64.zip, on Intel use MelonLoader.MacOS.x64.zip."
fi
echo "MelonLoader: $GAME_DIR/MelonLoader"

# Some MelonLoader releases ship a launcher with a missing line continuation before "$@", so on Apple silicon
# it runs `arch` without the game. Add the backslash if, and only if, that exact line is there.
BROKEN='^([[:space:]]*-e "DOTNET_TieredCompilation=0")[[:space:]]*$'
if grep -Eq "$BROKEN" "$LAUNCHER"; then
    [ -f "$LAUNCHER.orig" ] || cp -p "$LAUNCHER" "$LAUNCHER.orig"
    sed -E "s/$BROKEN/\\1 \\\\/" "$LAUNCHER.orig" > "$LAUNCHER.tmp"
    cat "$LAUNCHER.tmp" > "$LAUNCHER"
    rm -f "$LAUNCHER.tmp"
    echo "Launcher:    repaired (original kept as melonloader-launch.sh.orig)"
else
    echo "Launcher:    ok"
fi
bash -n "$LAUNCHER" || fail "$LAUNCHER has a syntax error"
chmod +x "$LAUNCHER"

mkdir -p "$GAME_DIR/Mods"

cat <<EOF

Ready. In Steam, open Idle Slayer > Properties > General and set Launch Options to:

  "$LAUNCHER" %command%

Then build the mods (dotnet build IdleSlayerMods.sln -c Release) to install them into:

  $GAME_DIR/Mods
EOF
