"""Turns the scorecard's PNG contact sheets in a folder into JPEGs a fraction of the size.

The sheets are the picture record of an attempt and are committed with it; as PNG a full run is
about 12 MB, which a dozen attempts would turn into a repository nobody wants to clone.

    python shrink-screens.py <folder> [quality] [longest side in px]
"""
import sys
from pathlib import Path

from PIL import Image


def main() -> None:
    folder = Path(sys.argv[1])
    quality = int(sys.argv[2]) if len(sys.argv) > 2 else 72
    longest = int(sys.argv[3]) if len(sys.argv) > 3 else 1800
    before = after = 0
    for png in sorted(folder.glob("*.png")):
        jpg = png.with_suffix(".jpg")
        with Image.open(png) as image:
            image = image.convert("RGB")
            image.thumbnail((longest, longest), Image.LANCZOS)
            image.save(jpg, "JPEG", quality=quality, optimize=True)
        before += png.stat().st_size
        after += jpg.stat().st_size
        png.unlink()
    if before:
        print(f"contact sheets: {before / 1e6:.1f} MB of PNG -> {after / 1e6:.1f} MB of JPEG")


if __name__ == "__main__":
    main()
