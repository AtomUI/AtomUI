#!/usr/bin/env python3
"""Compare Button workloads across the shared state and template changes."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("button")
