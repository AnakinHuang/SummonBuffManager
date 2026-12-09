"""Exercise the real shared native integer range policy outside ModSources."""
from pathlib import Path
import shutil
import subprocess
import tempfile
root = Path(__file__).resolve().parents[1]
with tempfile.TemporaryDirectory(prefix="qol-precision-") as temp:
    p = Path(temp)
    (p / "Tests.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>', encoding="utf-8")
    shutil.copyfile(root / "Common/UI/IntegerPrecisionPolicy.cs", p / "IntegerPrecisionPolicy.cs")
    shutil.copyfile(root / "docs/integer_precision_tests.cs.txt", p / "Program.cs")
    subprocess.run(["dotnet", "run", "--project", str(p / "Tests.csproj"), "-c", "Release"], check=True)
