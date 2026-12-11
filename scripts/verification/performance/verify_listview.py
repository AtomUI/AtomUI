#!/usr/bin/env python3
"""Run the registered ListView performance verifier."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("listview")
