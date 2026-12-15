#!/usr/bin/env python3
"""Compare GroupBox header and layout workloads against the pre-refactor template."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("groupbox")
