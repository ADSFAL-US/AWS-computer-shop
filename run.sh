#!/bin/bash
# Run the published ElectronCash Client under Wine on Linux.
# Usage: ./run.sh
#
# Note: the exe must be launched from its release folder, because it needs
# the .dll files next to it. The copy in ./build/ alone will not start.

set -e

RELEASE_DIR="$(cd "$(dirname "$0")" && pwd)/build/release"
EXE="ElectronCash.Client.exe"

if [ ! -f "$RELEASE_DIR/$EXE" ]; then
    echo "Executable not found: $RELEASE_DIR/$EXE"
    echo "Run ./build.sh first."
    exit 1
fi

cd "$RELEASE_DIR"
WINEDEBUG=-all exec wine "$EXE"
