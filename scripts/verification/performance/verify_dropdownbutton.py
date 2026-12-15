#!/usr/bin/env python3
"""Compare the seven DropdownButton workloads against the original menu and trigger templates."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("dropdownbutton")
