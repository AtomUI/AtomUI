#!/usr/bin/env python3
"""Compare the Message card and manager workloads using the registered baseline."""
import sys

sys.dont_write_bytecode = True
from paired import run


def adapt_baseline(temp):
    # The message comparison uses today's shared queue on both sides. Adapt only
    # its internal hooks in the linked historical sources, keeping the old public API.
    directory = temp / "inputs/src/AtomUI.Desktop.Controls/Message"
    for name, replacements in {
        "MessageCard.cs": [
            ("bool IFeedbackStackItem.IsProgressVisible",
             "object? IFeedbackStackItem.Request { get; set; }\n\n    bool IFeedbackStackItem.IsProgressVisible")
        ],
        "WindowMessageManager.cs": [
            ("_stack.SetPauseOnHover(change.GetNewValue<bool>());",
             "_stack.SetHoverPauseMode(change.GetNewValue<bool>() ? FeedbackHoverPauseMode.Auto : FeedbackHoverPauseMode.None);"),
            ("_stack.Add(card, message.Expiration,", "_stack.Add(card, message, message.Expiration,")
        ]
    }.items():
        path = directory / name
        source = path.read_text()
        for old, new in replacements:
            if source.count(old) != 1:
                raise ValueError(f"Review the historical queue hook in {name}: {old}")
            source = source.replace(old, new)
        path.write_text(source)


if __name__ == "__main__":
    run("message")
