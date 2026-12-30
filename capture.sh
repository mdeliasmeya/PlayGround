#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="${PROJECT_DIR:-$(cd "$(dirname "$0")" && pwd -P)}"
cd "$PROJECT_DIR"
: "${CAPTURE_URL:?Set CAPTURE_URL to the exact preview URL to capture.}"
: "${CAPTURE_DIR:?Set CAPTURE_DIR to the evidence output directory.}"
: "${RUNTIME_DIR:?Runtime capture tooling is unavailable.}"
export CAPTURE_STRICT="${CAPTURE_STRICT:-1}"

# The runtime capture owns and closes its browser, waits for rendered content,
# and writes final-desktop.png / final-mobile.png only into CAPTURE_DIR.
exec /usr/bin/time -p node "${RUNTIME_DIR}/scripts/default-capture.mjs"
