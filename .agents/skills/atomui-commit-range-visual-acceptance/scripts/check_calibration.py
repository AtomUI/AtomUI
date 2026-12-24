#!/usr/bin/env python3
"""Check native PNG sampling with stable, nudged, and restored window frames."""

import argparse
import json
from pathlib import Path

from PIL import Image, ImageChops


def read_png(path):
    with Image.open(path) as frame:
        if frame.format != "PNG":
            raise ValueError(f"Expected a PNG frame: {path}")
        return frame.convert("RGBA")


def difference_mask(first, second):
    channels = ImageChops.difference(first, second).split()
    mask = channels[0]
    for channel in channels[1:]:
        mask = ImageChops.lighter(mask, channel)
    return mask


def different_pixels(mask):
    return mask.width * mask.height - mask.histogram()[0]


def check_calibration(first, repeat, shift, restored, marker_rect):
    if any(frame.size != first.size for frame in (repeat, shift, restored)):
        raise ValueError("Calibration frames must have identical dimensions.")
    x, y, width, height = marker_rect
    if x < 0 or y < 0 or width <= 0 or height <= 0 or x + width > first.width or y + height > first.height:
        raise ValueError("The marker rectangle must lie inside the native frame.")
    box = (x, y, x + width, y + height)

    repeat_count = different_pixels(difference_mask(first, repeat))
    shift_mask = difference_mask(first, shift)
    shift_count = different_pixels(shift_mask)
    outside_marker = shift_count - different_pixels(shift_mask.crop(box))
    restored_count = different_pixels(difference_mask(first, restored))
    return {
        "frame_size": list(first.size),
        "marker_rect": list(marker_rect),
        "same_state_pixels": repeat_count,
        "perturbation_pixels": shift_count,
        "outside_marker_pixels": outside_marker,
        "restored_pixels": restored_count,
        "passed": repeat_count == 0 and shift_count > 0 and outside_marker == 0 and restored_count == 0,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("first", type=Path)
    parser.add_argument("repeat", type=Path)
    parser.add_argument("shift", type=Path)
    parser.add_argument("restored", type=Path)
    parser.add_argument("--marker-rect", type=int, nargs=4, metavar=("X", "Y", "WIDTH", "HEIGHT"), required=True)
    args = parser.parse_args()

    try:
        frames = [read_png(path) for path in (args.first, args.repeat, args.shift, args.restored)]
        report = check_calibration(*frames, args.marker_rect)
    except (OSError, ValueError) as error:
        parser.exit(2, f"check_calibration: {error}\n")
    print(json.dumps(report, indent=2))
    return 0 if report["passed"] else 1


if __name__ == "__main__":
    raise SystemExit(main())
