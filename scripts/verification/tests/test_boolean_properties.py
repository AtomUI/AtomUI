"""The naming gate compares declarations by owner, including staged source independently of disk."""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from affected.boolean_properties import audit_boolean_names, violations, changes
from test_planner import RepositoryCase


class BooleanPropertiesTests(unittest.TestCase):
    def test_controls_interfaces_data_models_and_registrations(self):
        source = """
            interface ICard { bool ShowProgress { get; } }
            public sealed class Card {
                public static readonly StyledProperty<bool> ShowProgressProperty =
                    AvaloniaProperty.Register<Card, bool>(nameof(ShowProgress));
                public System.Boolean? ShowProgress { get; init; }
                internal Nullable<bool> CanShow => true;
                public static readonly DirectProperty<Card, bool> EnabledProperty = null!;
                public static readonly AttachedProperty<bool?> HasSelectionProperty = null!;
            }
        """
        names = {name for name, _ in violations(source)}
        self.assertEqual({"ICard.ShowProgress", "Card.ShowProgress", "Card.ShowProgressProperty",
                          "Card.CanShow", "Card.EnabledProperty", "Card.HasSelectionProperty"}, names)

    def test_fields_methods_strings_and_bound_external_contracts(self):
        source = """
            class Card : Control {
                public bool IsShowProgress { get; set; }
                public bool? IsBusy => false;
                // public bool Bad { get; }
                const string Code = "bool Fake { get; }";
                public override bool BypassFlowDirectionPolicies => true;
                bool IExternal.CanScroll => false;
                private bool pending;
                public bool CanShow(bool enabled) => enabled;
                public static readonly StyledProperty<string> TitleProperty = null!;
                public static readonly DirectProperty<Card, bool> IsOpenProperty = null!;
            }
        """
        self.assertEqual([], list(violations(source)))

    def test_a_legacy_property_does_not_allow_a_new_property_on_another_owner(self):
        old = "class A { public bool Legacy { get; } }"
        new = "class B { public bool Legacy { get; } }"
        self.assertEqual([], changes("A.cs", old, "\n" + old))
        self.assertIn("B.Legacy", changes("A.cs", old, new)[0])


class BooleanIndexTests(RepositoryCase):
    def test_commit_gate_uses_index_and_module_gate_uses_disk(self):
        path = "src/AtomUI.Controls/Panel/Card.cs"
        self.write(path, "public class Card { public bool ShowProgress { get; set; } }")
        self.git("add", path)
        self.write(path, "public class Card { public bool IsShowProgress { get; set; } }")
        self.assertIn("Card.ShowProgress", audit_boolean_names(self.root)[0])
        self.assertEqual([], audit_boolean_names(self.root, [path]))
        self.git("add", path)
        self.assertEqual([], audit_boolean_names(self.root))
