#!/usr/bin/env bash
# Writes an attempt's scorecard.md again from the body files already in its folder, and its
# scorecard-delta.md against a baseline, without tracing or cutting anything. For when the report
# has changed (a new column, a new threshold) and the measurements have not: seconds, not minutes.
#
# Run from the root of a Fabolus worktree (Git Bash), with the Core tests already built:
#
#   docs/split-mould/tools/rewrite-summary.sh <name> [--baseline <dir>]
#
#   --baseline <dir>  folder to compare against. Default: none, and scorecard-delta.md is left alone.
#
# Takes the scorecard lock like every other run of the tests.
set -u

name="${1:?usage: rewrite-summary.sh <name> [--baseline dir]}"
shift
baseline=""
while [ $# -gt 0 ]; do
  case "$1" in
    --baseline) baseline="$2"; shift 2 ;;
    *) echo "unknown option $1" >&2; exit 2 ;;
  esac
done

root="$(pwd -W 2>/dev/null || pwd)"
project="tests/Fabolus.Core.Tests/Fabolus.Core.Tests.csproj"
[ -f "$project" ] || { echo "run this from the root of a Fabolus worktree" >&2; exit 2; }
out="$root/docs/split-mould/attempts/$name"
[ -d "$out" ] || { echo "no attempt at $out" >&2; exit 2; }

tools="$(dirname "$0")"
FABOLUS_DIAGNOSTICS=1 FABOLUS_SCORECARD_DIR="$out" \
  bash "$tools/with-lock.sh" dotnet test "$project" -c Release --no-build --filter "FullyQualifiedName~PartingScorecard.RewriteSummary" 2>&1 | tail -2

if [ -n "$baseline" ]; then
  [ -d "$baseline" ] || { echo "no baseline at $baseline" >&2; exit 2; }
  FABOLUS_DIAGNOSTICS=1 FABOLUS_SCORECARD_DIR="$out" FABOLUS_SCORECARD_BASELINE="$root/$baseline" \
    bash "$tools/with-lock.sh" dotnet test "$project" -c Release --no-build --filter "FullyQualifiedName~PartingScorecard.CompareWithBaseline" 2>&1 | tail -2
fi
