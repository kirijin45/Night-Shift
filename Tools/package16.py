"""Package Night Shift 0.16 from a tested Windows export and its Unity player log."""
import argparse
import hashlib
import json
import shutil
import tempfile
import zipfile
from pathlib import Path


ROOT = Path(__file__).resolve().parents[1]
STAGES = ("LINE PACE VISUAL AUDIO CAMPAIGN HORROR OFFICE POS CHECKOUT DELIVERY "
          "CLEANING SHELTER PURSUIT SIGNAL").split()


def md5(path):
    digest = hashlib.md5(usedforsecurity=False)
    with path.open("rb") as file:
        for chunk in iter(lambda: file.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.digest()


def check_log(log):
    lines = log.read_text(encoding="utf-8-sig", errors="replace").splitlines()
    for line in lines:
        if any(s in line for s in ("CHECK FAILED", "Exception:", "Shader error",
                                  "Assertion failed", "Route failed")):
            raise SystemExit(f"Test failed: {line}")
    missing = [stage for stage in STAGES if stage + " TEST FINISHED" not in lines]
    if missing:
        raise SystemExit("Missing test stages: " + ", ".join(missing))
    result = [s for s in lines if s.startswith("CHECK PASS") or s.endswith(" TEST FINISHED")]
    print(len(result) - len(STAGES), "passed checks", flush=True)
    return result


def check_sources(project):
    files = [*ROOT.glob("Assets/Scripts/**/*.cs"), *ROOT.glob("Assets/Resources/**/*.fbx"),
             *ROOT.glob("Assets/Resources/Surfaces/*.png"), *ROOT.glob("Assets/Resources/*.shader"),
             ROOT / "ProjectSettings/ProjectSettings.asset"]
    for file in files:
        other = project / file.relative_to(ROOT)
        if file.suffix == ".asset" and other.is_file() and other.read_text(encoding="utf-8-sig")==file.read_text(encoding="utf-8-sig"):
            continue
        if not other.is_file() or md5(file) != md5(other):
            raise SystemExit(f"Build source mismatch: {file}")


def screenshots(build):
    gallery = ROOT / "Screenshots"
    html = (gallery / "index.html").read_text(encoding="utf-8-sig")
    groups, _ = json.JSONDecoder().raw_decode(html.split("const groups=", 1)[1].lstrip())
    for image in (build / "Night Shift_Data").glob("*.png"):
        shutil.copy2(image, gallery / image.name)
    for group in groups.values():
        for name, _ in group:
            if not (gallery / (name + ".png")).is_file():
                raise SystemExit(f"Missing gallery image: {name}")


def copy_windows(build):
    # List only files from this export, even if a previous release left extras.
    for file in build.rglob("*"):
        rel = file.relative_to(build)
        if not file.is_file() or file.suffix.lower() in (".png", ".log") or "BackUpThis" in str(rel):
            continue
        out = ROOT / "Windows" / rel
        out.parent.mkdir(parents=True, exist_ok=True)
        if file != out:
            shutil.copy2(file, out)
            if md5(file) != md5(out):
                raise SystemExit(f"Copy mismatch: {rel}")
        yield out


def files_in(*folders):
    for folder in folders:
        for path in (ROOT / folder).rglob("*"):
            if path.is_file() and "__pycache__" not in path.parts:
                yield path


def archive(path, files):
    with zipfile.ZipFile(path, "w", zipfile.ZIP_DEFLATED, compresslevel=3) as z:
        for file in files:
            z.write(file, file.relative_to(ROOT))
    with zipfile.ZipFile(path) as z:
        corrupt = z.testzip()
        if corrupt is not None:
            raise SystemExit(f"Corrupt archive entry: {corrupt}")
        print(path.name, len(z.namelist()), "files", path.stat().st_size, "bytes", flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("windows", type=Path)
    parser.add_argument("player_log", type=Path)
    args = parser.parse_args()
    build = args.windows.resolve()
    if not (build / "Night Shift.exe").is_file() or not (build / "Night Shift_Data").is_dir():
        parser.error("Expected the directory containing Night Shift.exe and Night Shift_Data")
    report = check_log(args.player_log)
    check_sources(build.parent)
    screenshots(build)
    (ROOT / "Tools/BlueHourTest.txt").write_text("\n".join(report) + "\n", encoding="utf-8-sig")
    shared = [*files_in("Audio"), ROOT / "README.md"]
    windows = [*copy_windows(build), *shared, ROOT / "Tools/Anomalies.md",
               ROOT / "Tools/Campaign.md", ROOT / "Tools/Playthrough.md",ROOT / "Tools/BlueHourTest.txt"]
    unity = [*files_in("Assets", "ProjectSettings", "Packages", "Tools", "Screenshots"), *shared]
    with tempfile.TemporaryDirectory(dir=ROOT) as temp:
        win_zip = Path(temp) / "NightShift-Win64.zip"
        unity_zip = Path(temp) / "NightShift-Unity.zip"
        archive(win_zip, windows)
        archive(unity_zip, unity)
        for path in (win_zip, unity_zip):
            path.replace(ROOT / path.name)


if __name__ == "__main__":
    main()
