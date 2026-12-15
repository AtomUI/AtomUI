#!/usr/bin/env python3
"""Run the registered ImagePreviewer comparison with the shared paired verifier."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("imagepreviewer")
