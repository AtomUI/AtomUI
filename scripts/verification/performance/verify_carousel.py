#!/usr/bin/env python3
"""Verify Carousel navigation and measure page, indicator and transition workloads."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("carousel")
