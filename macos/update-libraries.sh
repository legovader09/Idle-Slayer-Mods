#!/bin/bash
# macOS counterpart of Update-Libraries.ps1: refreshes the DLLs in Libraries from the assemblies MelonLoader
# generated for the installed game. Start the game once with MelonLoader before running this.
#
# Usage: macos/update-libraries.sh [path to the "Idle Slayer" game folder]
set -euo pipefail

LIBRARIES="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)/Libraries"
GAME_DIR="${1:-$HOME/Library/Application Support/Steam/steamapps/common/Idle Slayer}"
SOURCES=("$GAME_DIR/MelonLoader/Il2CppAssemblies" "$GAME_DIR/MelonLoader/net6")

if [ ! -f "${SOURCES[0]}/Assembly-CSharp.dll" ]; then
    echo "error: no generated assemblies in ${SOURCES[0]}" >&2
    echo "Start the game once with MelonLoader, wait for it to reach the title screen, then try again." >&2
    exit 1
fi

for dll in "$LIBRARIES"/*.dll; do
    name="$(basename "$dll")"
    for source in "${SOURCES[@]}"; do
        if [ -f "$source/$name" ]; then
            cp "$source/$name" "$dll"
            echo "updated $name"
            continue 2
        fi
    done
    echo "not found, left as is: $name" >&2
done
