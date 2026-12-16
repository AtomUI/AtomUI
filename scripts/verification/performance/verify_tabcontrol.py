#!/usr/bin/env python3
"""Verify tab item and overflow state and compare the TabControl and TabStrip workloads."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("tabcontrol")
