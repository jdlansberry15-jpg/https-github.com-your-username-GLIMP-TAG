#!/usr/bin/env python3
"""Parse every project C# source file with the C# grammar.

This catches malformed C# syntax only. It is not a Unity API/type check and
must never be described as a Unity compilation or APK build.
"""
from pathlib import Path
import sys

try:
    from tree_sitter import Language, Parser
    import tree_sitter_c_sharp
except ImportError as exc:
    print("Missing parser dependency. Install tree-sitter and tree-sitter-c-sharp.", file=sys.stderr)
    raise SystemExit(2) from exc

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "Assets"
parser = Parser(Language(tree_sitter_c_sharp.language()))


def walk_errors(node):
    if node.type == "ERROR" or node.is_missing:
        yield node
    for child in node.children:
        yield from walk_errors(child)


def main():
    files = sorted(ASSETS.rglob("*.cs"))
    if not files:
        print("ERROR: no C# files found under Assets/")
        return 1

    failures = 0
    for path in files:
        source = path.read_bytes()
        tree = parser.parse(source)
        errors = list(walk_errors(tree.root_node))
        if errors:
            failures += 1
            for node in errors:
                start = node.start_point
                end = node.end_point
                print(
                    f"ERROR: {path.relative_to(ROOT)}:"
                    f"{start.row + 1}:{start.column + 1}-"
                    f"{end.row + 1}:{end.column + 1}: "
                    f"{node.type} {source[node.start_byte:node.end_byte][:120]!r}"
                )
        else:
            print(f"PASS: {path.relative_to(ROOT)}")

    if failures:
        print(f"FAILED: {failures} C# file(s) contain syntax parse errors.")
        return 1

    print(f"PASS: parsed {len(files)} C# file(s) with no grammar errors.")
    print("LIMIT: this is syntax parsing, not Unity compilation or API compatibility testing.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
