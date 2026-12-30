#!/usr/bin/env python3
"""Generate Gemora platform icon copies from the approved original.

The original Assets/Art/AppIcon/app_icon.png is never modified.
"""

from pathlib import Path
import hashlib
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "Assets/Art/AppIcon/app_icon.png"
OUT = ROOT / "Assets/Art/AppIcon/Generated"
EXPECTED_SHA = "56ea0c1781bef64f1f286443fa37c349b622eb1493dd53f53d04977d8ca034c4"


def flood_corner_mask(arr: np.ndarray, thresh: int = 18) -> np.ndarray:
    h, w = arr.shape[:2]
    near_black = np.all(arr <= thresh, axis=2)
    visited = np.zeros((h, w), dtype=bool)
    stack = [(0, 0), (0, w - 1), (h - 1, 0), (h - 1, w - 1)]
    while stack:
        y, x = stack.pop()
        if y < 0 or y >= h or x < 0 or x >= w or visited[y, x] or not near_black[y, x]:
            continue
        visited[y, x] = True
        stack.extend(((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)))
    return visited


def fill_corners(arr: np.ndarray, corner_mask: np.ndarray) -> np.ndarray:
    filled = arr.copy()
    mask = corner_mask.copy()
    h, w = mask.shape
    for _ in range(max(h, w)):
        if not mask.any():
            break
        up = np.roll(filled, 1, axis=0)
        down = np.roll(filled, -1, axis=0)
        left = np.roll(filled, 1, axis=1)
        right = np.roll(filled, -1, axis=1)
        up_ok = ~np.roll(mask, 1, axis=0)
        down_ok = ~np.roll(mask, -1, axis=0)
        left_ok = ~np.roll(mask, 1, axis=1)
        right_ok = ~np.roll(mask, -1, axis=1)
        up_ok[0, :] = False
        down_ok[-1, :] = False
        left_ok[:, 0] = False
        right_ok[:, -1] = False
        acc = np.zeros_like(filled, dtype=np.int32)
        cnt = np.zeros((h, w), dtype=np.int32)
        for neigh, ok in ((up, up_ok), (down, down_ok), (left, left_ok), (right, right_ok)):
            sel = mask & ok
            acc[sel] += neigh[sel]
            cnt[sel] += 1
        fillable = mask & (cnt > 0)
        filled[fillable] = (acc[fillable] // cnt[fillable, None]).astype(np.uint8)
        mask[fillable] = False
    if mask.any():
        raise RuntimeError("Could not fill all corner pixels.")
    return filled


def main() -> None:
    digest = hashlib.sha256(SRC.read_bytes()).hexdigest()
    if digest != EXPECTED_SHA:
        raise SystemExit(f"Original app icon SHA256 changed: {digest}")

    OUT.mkdir(parents=True, exist_ok=True)
    src = Image.open(SRC).convert("RGB")
    arr = np.asarray(src).astype(np.uint8)
    corner_mask = flood_corner_mask(arr)
    filled = fill_corners(arr, corner_mask)
    full_bleed = Image.fromarray(filled, mode="RGB")

    full_bleed.resize((1024, 1024), Image.Resampling.LANCZOS).save(OUT / "app_icon_ios_1024.png")
    full_bleed.resize((1024, 1024), Image.Resampling.LANCZOS).save(OUT / "app_icon_default_1024.png")
    full_bleed.resize((432, 432), Image.Resampling.LANCZOS).save(OUT / "app_icon_android_adaptive_bg_432.png")

    legacy = np.dstack([arr, np.where(corner_mask, 0, 255).astype(np.uint8)])
    Image.fromarray(legacy, mode="RGBA").resize((512, 512), Image.Resampling.LANCZOS).save(
        OUT / "app_icon_android_legacy_512.png"
    )

    fg_size = 432
    safe = int(round(fg_size * 0.66))
    icon_safe = Image.fromarray(legacy, mode="RGBA").resize((safe, safe), Image.Resampling.LANCZOS)
    foreground = Image.new("RGBA", (fg_size, fg_size), (0, 0, 0, 0))
    offset = (fg_size - safe) // 2
    foreground.paste(icon_safe, (offset, offset), icon_safe)
    foreground.save(OUT / "app_icon_android_adaptive_fg_432.png")
    print("Generated Gemora app icon copies.")


if __name__ == "__main__":
    main()
