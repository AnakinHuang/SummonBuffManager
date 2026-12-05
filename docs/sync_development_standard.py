"""Copy the exact shared standard from the adjacent MSL Git repository."""
import hashlib
from pathlib import Path
import subprocess

root = Path(__file__).resolve().parents[1]
source = root.parent / "MovementSpeedLimiter"
commit = "99ba8578a256409ebd22cc930e4d9f53b73b8243"
expected = "af9b3f7a596b8b0cdf99c6236d202f2452450181"
try:
    data = subprocess.check_output(["git", "-C", str(source), "show", f"{commit}:docs/development_standard.md"])
except (subprocess.CalledProcessError, FileNotFoundError) as exc:
    raise SystemExit("Fetch dev/v3.0.1 in the adjacent MovementSpeedLimiter checkout first.") from exc
actual = hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
if actual != expected:
    raise SystemExit(f"Shared standard mismatch: {actual}; expected {expected}")
(root / "docs/development_standard.md").write_bytes(data)
print("Shared development standard verified:", actual)
