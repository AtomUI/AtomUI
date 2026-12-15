#!/usr/bin/env python3
"""Compare the same ButtonSpinner and NumericUpDown workloads across the handle refactor."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("buttonspinner")
