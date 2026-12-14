#!/usr/bin/env python3
"""Run the policy-registered comparison for the generic performance obligation."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    if len(sys.argv) == 1:
        run()
    elif sys.argv[1:] in (["icon"], ["gallery"]):
        run(sys.argv[1])
    else:
        sys.exit("Expected no arguments, icon or gallery")
