#!/usr/bin/env python3
"""Run the registered LineEdit performance verifier with the input suite."""
import sys

sys.dont_write_bytecode = True
from input_baselines import run


if __name__ == "__main__":
    run("lineedit")
