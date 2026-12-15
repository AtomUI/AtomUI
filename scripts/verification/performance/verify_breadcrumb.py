#!/usr/bin/env python3
"""Compare the registered Breadcrumb workloads and check the current container contract."""
import sys

sys.dont_write_bytecode = True
from paired import run


if __name__ == "__main__":
    run("breadcrumb")
