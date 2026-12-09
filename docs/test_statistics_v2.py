"""Compile the real shared V2 source, outside ModSources."""
from pathlib import Path
import shutil
import subprocess
import tempfile
root = Path(__file__).resolve().parents[1]
with tempfile.TemporaryDirectory(prefix="qol-statistics-v2-") as temp:
    p = Path(temp)
    (p / "Tests.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup></Project>', encoding="utf-8")
    shutil.copyfile(root / "Common/UI/StatisticsRows.cs", p / "StatisticsRows.cs")
    shutil.copyfile(root / "docs/statistics_v2_tests.cs.txt", p / "Program.cs")
    subprocess.run(["dotnet", "run", "--project", str(p / "Tests.csproj"), "-c", "Release"], check=True)
