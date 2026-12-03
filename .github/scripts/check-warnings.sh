#!/usr/bin/env bash
# Usage: check-warnings.sh <log-file> <package-name>
set -euo pipefail
log="$1"
pkg="${2//./\\.}"   # escape dots for the regex

if [ ! -f "$log" ]; then
  echo "::error::Log file not found: $log"
  exit 1
fi

grep -E "${pkg}/.*warning" "$log" | grep -v '/Tests/' | sort -u > warnings.txt || true
if [ -s warnings.txt ]; then
  while IFS= read -r line; do echo "::warning::$line"; done < warnings.txt
  echo "::error::$2 produced $(wc -l < warnings.txt) warning(s)"
  exit 1
fi