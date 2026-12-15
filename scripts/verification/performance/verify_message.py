#!/usr/bin/env python3
"""Compare the Message card and manager workloads using the registered baseline."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("message")
