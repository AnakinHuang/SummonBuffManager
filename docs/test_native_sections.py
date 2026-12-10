"""Regression fixtures for the native header contract (not game UI tests)."""
from pathlib import Path
import unittest
from native_section_contract import PAGES, parse_headers, header_errors, audit_native_sections, precision_errors

ROOT = Path(__file__).resolve().parents[1]

def nested(first, second):
    return "Configs: {\n\tExample: {\n\t\tHeaders: {\n\t\t\t" + first + "\n\t\t\t" + second + "\n\t\t}\n\t}\n}\n"

class NativeSectionTests(unittest.TestCase):
    def test_registry(self):
        self.assertEqual(sum(len(pages) for pages in PAGES.values()), 10)
        self.assertEqual(sum(len(rows) for pages in PAGES.values() for _, rows in pages), 54)
        for pages in PAGES.values():
            for _, rows in pages:
                self.assertEqual(len(rows), len({icon for _, icon in rows}))

    def test_nested(self):
        rows = parse_headers(nested('ServerSettings: "[i:327] Server settings"', 'General: "[i:509] General"'), "Example")
        self.assertEqual(header_errors(rows, [["ServerSettings",327],["General",509]], "en-US"), [])

    def test_dotted(self):
        rows = parse_headers('Configs: {\n\tExample: {\n\t\tHeaders.Capacity: "[i:289] Buff Capacity"\n\t}\n}\n', "Example")
        self.assertEqual(rows, [("Capacity",289,"Buff Capacity")])

    def test_missing_item_tag(self):
        with self.assertRaises(ValueError):
            parse_headers(nested("General: General", 'Diagnostics: "[i:3123] Diagnostics"'), "Example")

    def test_duplicate_item(self):
        rows = parse_headers(nested('General: "[i:509] General"', 'Diagnostics: "[i:509] Diagnostics"'), "Example")
        self.assertIn("Duplicate icon on one native config page", header_errors(rows, [["General",509],["Diagnostics",3123]], "en-US"))

    def test_order_and_caption(self):
        rows = parse_headers(nested('Diagnostics: "[i:3123] 调试诊断"', 'General: "[i:509] Wrong"'), "Example")
        errors = header_errors(rows, [["General",509],["Diagnostics",3123]], "zh-Hans")
        self.assertIn("Header order/key/icon contract differs", errors)
        self.assertIn("Shared title differs: General", errors)

    def test_actual_sbm(self):
        self.assertEqual(audit_native_sections(ROOT, "SummonBuffManager"), [])

    def test_focus_regression(self):
        source = (ROOT / "Common/UI/NativeIntegerPrecision.cs").read_text(encoding="utf-8")
        self.assertEqual(precision_errors(source, "SBM"), [])
        self.assertTrue(precision_errors(source + "\nMain.CurrentInputTextTakerOverride = this;", "SBM"))
        self.assertTrue(precision_errors(source.replace("input.Width.Set(0f, 1f)", "input.Width.Set(-10f, 1f)"), "SBM"))

if __name__ == "__main__":
    unittest.main(verbosity=2)
