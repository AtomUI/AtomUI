#!/usr/bin/env python3
"""Verify Mentions state and compare the eight candidate workloads with the registered baseline."""
import sys

sys.dont_write_bytecode = True
from input_baselines import run


if __name__ == "__main__":
    run("mentions")
