"""Copy the exact shared standard from the adjacent MSL Git repository."""
import hashlib
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parents[1]
source = root.parent / "MovementSpeedLimiter"
commit = "38f09164023159b64adaa0fc0a16a0c523b281a9"
expected = "0f3afb208a44f1c907c9da4a76859da6d12941f3"
try:
    data = subprocess.check_output(["git", "-C", str(source), "show", f"{commit}:docs/development_standard.md"])
except (subprocess.CalledProcessError, FileNotFoundError) as exc:
    raise SystemExit("Fetch dev/v3.0.1 in the adjacent MovementSpeedLimiter checkout first.") from exc
actual = hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
if actual != expected:
    raise SystemExit(f"Shared standard mismatch: {actual}; expected {expected}")
(root / "docs/development_standard.md").write_bytes(data)
print("Shared development standard verified:", actual)
