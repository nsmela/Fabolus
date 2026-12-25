#!/usr/bin/env bash
# Runs a heavy command (a test run, a diagnostic) under the same lock record-attempt.sh takes, so only
# one of them is using the machine's memory at a time across every worktree.
#
#   docs/split-mould/tools/with-lock.sh dotnet test tests/Fabolus.Core.Tests/Fabolus.Core.Tests.csproj ...
#
# Do not wrap record-attempt.sh in this: it takes the lock itself and would wait on its own caller.
set -u
lock="${SPLIT_MOULD_LOCK:-$(git rev-parse --path-format=absolute --git-common-dir)/split-mould-scorecard.lock}"
waited=0
until mkdir "$lock" 2>/dev/null; do
  if [ -n "$(find "$lock" -maxdepth 0 -mmin +25 2>/dev/null)" ]; then
    echo "taking over a stale lock at $lock" >&2
    rm -rf "$lock"
    continue
  fi
  [ $((waited % 60)) -eq 0 ] && echo "waiting for another heavy run to finish (${waited}s)..." >&2
  sleep 10; waited=$((waited + 10))
done
echo "$(pwd) $* $(date)" > "$lock/owner"
trap 'rm -rf "$lock"' EXIT
"$@"
