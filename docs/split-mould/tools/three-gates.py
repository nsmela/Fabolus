#!/usr/bin/env python3
"""The gates of several recorded runs side by side, one row for each body and sweep.

    python docs/split-mould/tools/three-gates.py <as saved> <rebuilt at 2,2> <rebuilt at the wall> [more...]

Each argument is an attempt folder holding a scorecard.md. The usual three are the moulds as the
fixtures hold them, the same moulds built again from the fixtures' own histories at the saved 2 mm
(wall "2,2"), and built again at the wall being judged. The middle one is what tells a change the
wall made from a change the rebuild made: a gate that fails at 2,2 as well did not fail because of
the wall.

Reads only the Gates table of each scorecard.md and the wall asked for in the folder's json, and
prints a markdown table. A row a run does not have (a sweep it was not asked for) reads "not run".
"""
import glob
import io
import json
import os
import sys


def gates(folder):
    """The Gates table of a folder's scorecard.md as {(body, sweep): {column: cell}}."""
    path = os.path.join(folder, "scorecard.md")
    rows, header, inside = {}, None, False
    with io.open(path, encoding="utf-8") as text:
        for line in text:
            line = line.rstrip("\r\n")
            if line.startswith("## "):
                inside = line.strip() == "## Gates"
                header = None
                continue
            if not inside or not line.startswith("|"):
                continue
            cells = [cell.strip() for cell in line.strip().strip("|").split("|")]
            if header is None:
                header = cells
                continue
            if set(cells[0]) <= set("-: "):
                continue
            row = dict(zip(header, cells))
            rows[(row["body"], row["sweep"])] = row
    return rows


def label(folder):
    """What the run's moulds are: as saved, or rebuilt at the wall its json says was asked for."""
    for path in sorted(glob.glob(os.path.join(folder, "*.json"))):
        with io.open(path, encoding="utf-8") as text:
            mould = json.load(text).get("mould")
        if not mould:
            continue
        if not mould.get("rebuilt"):
            return "as saved"
        return "rebuilt at " + str(mould.get("asked"))
    return os.path.basename(os.path.normpath(folder))


def cell(row):
    if row is None:
        return "not run", "", ""
    verdict = row.get("verdict", "")
    why = row.get("Apply returns", "")
    said = verdict if verdict == "PASS" or not why.startswith("refused") else verdict + " (" + why.replace("refused: ", "") + ")"
    return said, row.get("pieces, % of mould", ""), row.get("specks first cut → cleared", "")


def main(folders):
    runs = [(label(folder), gates(folder)) for folder in folders]
    order = []
    for _, rows in runs:
        for key in rows:
            if key not in order:
                order.append(key)

    out = io.TextIOWrapper(sys.stdout.buffer, encoding="utf-8", newline="\n")
    head = ["body", "sweep"]
    for name, _ in runs:
        head += [name + ": verdict", "pieces, % of mould", "specks first cut → cleared"]
    out.write("| " + " | ".join(head) + " |\n")
    out.write("|" + "---|" * len(head) + "\n")
    for key in order:
        line = [key[0], key[1]]
        for _, rows in runs:
            line += cell(rows.get(key))
        out.write("| " + " | ".join(line) + " |\n")

    out.write("\n")
    for name, rows in runs:
        passed = sum(1 for row in rows.values() if row.get("verdict") == "PASS")
        fields = [row for (_, sweep), row in rows.items() if sweep == "Field"]
        lofts = [row for (_, sweep), row in rows.items() if sweep == "Loft"]
        out.write("%s: %d of %d rows pass; height field %d of %d, loft %d of %d.\n" % (
            name, passed, len(rows),
            sum(1 for row in fields if row.get("verdict") == "PASS"), len(fields),
            sum(1 for row in lofts if row.get("verdict") == "PASS"), len(lofts)))
    out.flush()


if __name__ == "__main__":
    if len(sys.argv) < 3:
        sys.stderr.write(__doc__)
        sys.exit(2)
    main(sys.argv[1:])
