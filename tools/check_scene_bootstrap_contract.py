#!/usr/bin/env python3
"""Check that generated scene/player builders reference real GLIMP TAG components.

This is a repository-level source contract only. It does not compile Unity C#
or execute scene generation.
"""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "Assets"
BUILDER = ASSETS / "Editor" / "GlimpTagNetworkPrefabBuilder.cs"
BOOTSTRAP = ASSETS / "GLIMP_TAG" / "Scripts" / "GlimpTagRuntimeBootstrap.cs"

def main() -> int:
    errors = []
    cs_files = list(ASSETS.rglob("*.cs"))
    source = "\n".join(p.read_text(encoding="utf-8") for p in cs_files)
    declarations = set(re.findall(r"\bclass\s+(\w+)", source))

    if not BUILDER.is_file():
        errors.append("Missing network prefab builder: " + str(BUILDER.relative_to(ROOT)))
        builder = ""
    else:
        builder = BUILDER.read_text(encoding="utf-8")

    referenced = set(re.findall(r"AddComponent\s*<\s*(GlimpTag\w+)\s*>", builder))
    missing = sorted(name for name in referenced if name not in declarations)
    if missing:
        errors.append("Builder references undeclared GLIMP TAG components: " + ", ".join(missing))

    if not BOOTSTRAP.is_file():
        errors.append("Missing runtime arena bootstrap.")
        arena = ""
    else:
        arena = BOOTSTRAP.read_text(encoding="utf-8")

    required_arena_contract = [
        "BuildCentralTreehouse",
        "BuildCircularCanopyRoute",
        "BuildTrees",
        "BuildStumpGazebo",
        "BuildCaveTunnel",
        "BuildRockPerimeter",
        "BuildSpawnPoints",
        "public const int SpawnPointCount = 8;",
        "Application.targetFrameRate = 72;",
    ]
    for token in required_arena_contract:
        if token not in arena:
            errors.append("Runtime arena contract missing: " + token)

    print("GLIMP TAG scene/bootstrap source contract")
    print("C# files scanned:", len(cs_files))
    print("Builder AddComponent references:", len(referenced))
    print("Declared component classes:", len(declarations))
    print("Arena landmark/spawn checks:", len(required_arena_contract))
    if errors:
        for error in errors:
            print("ERROR:", error)
        return 2
    print("PASS: builder component references and arena contract are present.")
    print("LIMIT: source inspection only; Unity import, compilation, and headset behavior remain untested.")
    return 0

if __name__ == "__main__":
    raise SystemExit(main())
