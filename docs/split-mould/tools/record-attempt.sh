#!/usr/bin/env bash
# Records one attempt at the split-mould optimisation: builds the Core tests against a GeometryEngine
# checkout, runs the parting scorecard into docs/split-mould/attempts/<name>/, lays it against the
# baseline, and shrinks the contact sheets to JPEG so the attempt can be committed.
#
# Run from the root of a Fabolus worktree (Git Bash):
#
#   GE_ROOT=C:/path/to/GeometryEngine docs/split-mould/tools/record-attempt.sh <name> [options]
#
#   --bodies <text>   only the bodies whose file name contains <text> (e.g. larynx, chin). Default: all 8.
#   --sweep <sweep>   only one sweep (MouldLoft, SurfaceSweep, SkinBisector, or one this branch adds), or
#                     several separated by commas (e.g. MouldLoft,HeightField: the two the app would use).
#   --no-build        skip the build (the binaries are already current).
#   --baseline <dir>  folder to compare against. Default: docs/split-mould/attempts/00-baseline.
#   --wall <wall>     build every body's mould again at another wall instead of using the mould saved in
#                     the fixture, which has 2 mm. A share of the longest side of the body, such as
#                     --wall 5% (wall, base and top each that share, never under 2.5 mm); a share and
#                     millimetres more, such as --wall 1.5%+15; or millimetres as <wall>,<base> such as
#                     --wall 5,5 (the base is used for the top too). At offsets other than the
#                     saved ones the fixture's air channels are carried up to end 2 mm above the new
#                     top, as the app's mould view does when the wall is changed.
#                     The same as setting FABOLUS_SCORECARD_WALL, which is passed through if set.
#
# Scorecard runs take most of the machine's free memory, so they are taken one at a time across every
# worktree through a lock folder. A run waits its turn; a lock older than 25 minutes is taken over.
set -u

name="${1:?usage: record-attempt.sh <name> [--bodies text] [--sweep sweep] [--no-build] [--baseline dir] [--wall 5%|1.5%+15|wall,base]}"
shift
bodies=""; sweep=""; build=1; baseline="docs/split-mould/attempts/00-baseline"; wall="${FABOLUS_SCORECARD_WALL:-}"
while [ $# -gt 0 ]; do
  case "$1" in
    --bodies) bodies="$2"; shift 2 ;;
    --sweep) sweep="$2"; shift 2 ;;
    --no-build) build=0; shift ;;
    --baseline) baseline="$2"; shift 2 ;;
    --wall) wall="$2"; shift 2 ;;
    *) echo "unknown option $1" >&2; exit 2 ;;
  esac
done

: "${GE_ROOT:?set GE_ROOT to the GeometryEngine checkout this worktree builds against}"
root="$(pwd -W 2>/dev/null || pwd)"
project="tests/Fabolus.Core.Tests/Fabolus.Core.Tests.csproj"
[ -f "$project" ] || { echo "run this from the root of a Fabolus worktree" >&2; exit 2; }

out="$root/docs/split-mould/attempts/$name"
mkdir -p "$out"

lock="${SPLIT_MOULD_LOCK:-$(git rev-parse --path-format=absolute --git-common-dir)/split-mould-scorecard.lock}"
waited=0
until mkdir "$lock" 2>/dev/null; do
  if [ -n "$(find "$lock" -maxdepth 0 -mmin +25 2>/dev/null)" ]; then
    echo "taking over a stale lock at $lock" >&2
    rm -rf "$lock"
    continue
  fi
  [ $((waited % 60)) -eq 0 ] && echo "waiting for another scorecard run to finish (${waited}s)..." >&2
  sleep 10; waited=$((waited + 10))
done
echo "$root $name $(date)" > "$lock/owner"
trap 'rm -rf "$lock"' EXIT

if [ "$build" = 1 ]; then
  dotnet build "$project" -c Release "-p:GeometryEngineRoot=${GE_ROOT%/}/" 2>&1 | grep -E "error|Build succeeded|Time Elapsed" | head -30
  [ "${PIPESTATUS[0]}" = 0 ] || { echo "BUILD FAILED" >&2; exit 1; }
fi

filter="FullyQualifiedName~PartingScorecard.Score"
[ -n "$bodies" ] && filter="$filter&DisplayName~$bodies"

if [ -n "$wall" ]; then echo "moulds rebuilt at wall $wall"; else echo "moulds as saved in the fixtures"; fi
FABOLUS_DIAGNOSTICS=1 FABOLUS_SCORECARD_DIR="$out" FABOLUS_SCORECARD_SWEEP="$sweep" FABOLUS_SCORECARD_WALL="$wall" \
  dotnet test "$project" -c Release --no-build --filter "$filter" 2>&1 | tail -6

if [ -d "$baseline" ]; then
  FABOLUS_DIAGNOSTICS=1 FABOLUS_SCORECARD_DIR="$out" FABOLUS_SCORECARD_BASELINE="$root/$baseline" \
    dotnet test "$project" -c Release --no-build --filter "FullyQualifiedName~PartingScorecard.CompareWithBaseline" 2>&1 | tail -3
fi

python "$root/docs/split-mould/tools/shrink-screens.py" "$out"

echo
echo "attempt recorded in docs/split-mould/attempts/$name"
[ -f "$out/scorecard.md" ] && sed -n 1,60p "$out/scorecard.md"
