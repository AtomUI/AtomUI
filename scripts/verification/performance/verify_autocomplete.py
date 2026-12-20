#!/usr/bin/env python3
"""Compare the same AutoComplete host and data against the pre-refactor control."""
import sys

sys.dont_write_bytecode = True
from input_baselines import run


if __name__ == "__main__":
    run("autocomplete")
