#!/usr/bin/env bash
# Draws the wall ladder: one sheet a body with its mould built at several walls, split with the height
# field and the halves pulled apart, for choosing a wall by eye. The walls are shares of the body's
# longest side (a wall is thin or thick for the size of the mould it is on); each is labelled with the
# millimetres it comes to.
#
# Run from the root of a Fabolus worktree (Git Bash), with the Core tests already built:
#
#   docs/split-mould/tools/wall-ladder.sh <name> [--bodies "larynx_large;nose"] [--steps "saved;3%;5%;8%"] [--suffix text]
#
#   --bodies <list>  bodies by file name without the extension, separated by semicolons.
#   --steps <list>   walls, separated by semicolons: saved, a share such as 5%, a share and millimetres
#                    more such as 1.5%+15, or millimetres as wall,base.
#   --suffix <text>  added to the file names, so a second ladder of a body can sit beside the first.
#
# Writes <body>-wall-ladder<suffix>.jpg and <body>-wall-ladder<suffix>.json into docs/split-mould/attempts/<name>/.
# Takes the scorecard lock like every other run of the tests.
set -u

name="${1:?usage: wall-ladder.sh <name> [--bodies list] [--steps list] [--suffix text]}"
shift
bodies=""; steps=""; suffix=""
while [ $# -gt 0 ]; do
  case "$1" in
    --bodies) bodies="$2"; shift 2 ;;
    --steps) steps="$2"; shift 2 ;;
    --suffix) suffix="$2"; shift 2 ;;
    *) echo "unknown option $1" >&2; exit 2 ;;
  esac
done

root="$(pwd -W 2>/dev/null || pwd)"
project="tests/Fabolus.Core.Tests/Fabolus.Core.Tests.csproj"
[ -f "$project" ] || { echo "run this from the root of a Fabolus worktree" >&2; exit 2; }
out="$root/docs/split-mould/attempts/$name"
mkdir -p "$out"

tools="$(dirname "$0")"
FABOLUS_DIAGNOSTICS=1 FABOLUS_SCORECARD_DIR="$out" FABOLUS_LADDER_BODIES="$bodies" FABOLUS_LADDER_STEPS="$steps" FABOLUS_LADDER_SUFFIX="$suffix" \
  bash "$tools/with-lock.sh" dotnet test "$project" -c Release --no-build \
    --filter "FullyQualifiedName~PartingScorecard.WallLadder" --logger "console;verbosity=detailed" 2>&1 \
  | grep -E "^ +[A-Za-z_]+ at |Passed!|Failed!|Passed |Failed |rror" | cut -c1-260

# The ladder is looked at for how thick a half is, so it is kept larger than the other sheets.
python "$root/docs/split-mould/tools/shrink-screens.py" "$out" 82 2700
ls "$out" | grep wall-ladder
