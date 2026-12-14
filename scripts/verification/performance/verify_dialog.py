#!/usr/bin/env python3
"""Verify the combined Dialog and MessageBox scenarios."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("dialog")
