"""Normalize BSM text formatting only, preserving localization content."""
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parents[1]
standard = root / "docs/development_standard.md"
paths = sorted((root / "Localization").rglob("*.hjson")) + [standard]


def normalized(raw):
    # Validate UTF-8; never re-encode or run a generic HJSON formatter.
    raw.decode("utf-8-sig")
    if raw.startswith(b"\xef\xbb\xbf"):
        raw = raw[3:]
    raw = raw.replace(b"\r\n", b"\n")
    if b"\r" in raw:
        raise ValueError("Unexpected isolated CR; review the file manually.")
    if not raw.endswith(b"\n"):
        raw += b"\n"
    return raw


try:
    changes = []
    for path in paths:
        old = path.read_bytes()
        new = normalized(old)
        if path == standard:
            committed = subprocess.check_output(
                ["git", "-C", str(root), "show", "HEAD:docs/development_standard.md"]
            )
            if new != committed:
                raise ValueError("Shared standard differs from HEAD beyond formatting. Check branch and local diff; no files changed.")
        if old != new:
            changes.append((path, new))
except (OSError, UnicodeError, ValueError, subprocess.CalledProcessError) as exc:
    raise SystemExit(str(exc)) from exc

for path, data in changes:
    path.write_bytes(data)
    print("Normalized:", path.relative_to(root))
print(f"Normalized {len(changes)} file(s). Run docs/check_release.py next.")
