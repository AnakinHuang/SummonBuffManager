"""Run the actual pure C# planner without Terraria or external NuGet packages."""
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

root = Path(__file__).resolve().parents[1]
dotnet = shutil.which("dotnet")
if not dotnet:
    raise SystemExit("Install .NET SDK 8 or later to run the C# planner tests.")
sdks = subprocess.check_output([dotnet, "--list-sdks"], text=True)
majors = [int(m.group(1)) for m in re.finditer(r"^(\d+)\.", sdks, re.M)]
if not majors or max(majors) < 8:
    raise SystemExit(".NET SDK 8 or later is required.")
with tempfile.TemporaryDirectory(prefix="sbm_native_hud_layout_tests_") as directory:
    p = Path(directory)
    (p / "PlannerTests.csproj").write_text(
        '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>'
        '<OutputType>Exe</OutputType>'
        f'<TargetFramework>net{max(majors)}.0</TargetFramework>'
        '<RestoreIgnoreFailedSources>true</RestoreIgnoreFailedSources>'
        '</PropertyGroup></Project>\n', encoding="utf-8")
    shutil.copyfile(root / "Common/Hud/BuffGrouping.cs", p / "BuffGrouping.cs")
    shutil.copyfile(root / "Common/CleanupPolicy.cs", p / "CleanupPolicy.cs")
    shutil.copyfile(root / "Common/Hud/NativeHudLayoutPlanner.cs", p / "NativeHudLayoutPlanner.cs")
    shutil.copyfile(root / "Common/Hud/NativeVisibilityPlanner.cs", p / "NativeVisibilityPlanner.cs")
    shutil.copyfile(root / "Common/Hud/NativeCompactPolicy.cs", p / "NativeCompactPolicy.cs")
    shutil.copyfile(root / "Common/Hud/ReviewedHudCopies.cs", p / "ReviewedHudCopies.cs")
    shutil.copyfile(root / "Common/Hud/GroupTooltipLayout.cs", p / "GroupTooltipLayout.cs")
    shutil.copyfile(root / "Common/Hud/GroupManagementLayout.cs", p / "GroupManagementLayout.cs")
    shutil.copyfile(root / "Common/Hud/StatusBuffPolicy.cs", p / "StatusBuffPolicy.cs")
    shutil.copyfile(root / "Common/Hud/OwnStatusPolicy.cs", p / "OwnStatusPolicy.cs")
    shutil.copyfile(root / "Common/UI/StatisticsRows.cs", p / "StatisticsRows.cs")
    shutil.copyfile(root / "Common/Hud/SummonCountPolicy.cs", p / "SummonCountPolicy.cs")
    shutil.copyfile(root / "Common/Hud/PublicApiPolicy.cs", p / "PublicApiPolicy.cs")
    shutil.copyfile(root / "Common/Hud/StatisticsWindowPolicy.cs", p / "StatisticsWindowPolicy.cs")
    shutil.copyfile(root / "Common/Hud/SummonAccountingPolicy.cs", p / "SummonAccountingPolicy.cs")
    shutil.copyfile(root / "Common/Hud/SummonEntryTracePolicy.cs", p / "SummonEntryTracePolicy.cs")
    shutil.copyfile(root / "Common/Hud/GroupIconPolicy.cs", p / "GroupIconPolicy.cs")
    shutil.copyfile(root / "Common/UI/TooltipCatalogPage.cs", p / "TooltipCatalogPage.cs")
    shutil.copyfile(root / "Common/Hud/HudRuntimeProfilePolicy.cs", p / "HudRuntimeProfilePolicy.cs")
    shutil.copyfile(root / "Common/Hud/NativeCustomEditorLayout.cs", p / "NativeCustomEditorLayout.cs")
    shutil.copyfile(root / "docs/native_hud_layout_tests.cs.txt", p / "Program.cs")
    subprocess.run([dotnet, "run", "--project", str(p / "PlannerTests.csproj"),
                    "--configuration", "Release"], check=True, cwd=p)
