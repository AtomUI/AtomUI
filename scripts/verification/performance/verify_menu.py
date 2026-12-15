#!/usr/bin/env python3
"""Compare the menu bar, context menu, flyout and item workloads."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("menu")
