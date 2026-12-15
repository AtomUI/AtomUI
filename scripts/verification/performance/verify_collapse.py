#!/usr/bin/env python3
"""Compare Collapse workloads with the same appearances on both sides of the API change."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("collapse")
