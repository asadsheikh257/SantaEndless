"""Restore only shared-run differences in the disposable QA copy.

The owner repository and all local renderer/private-asset edits stay intact.
"""
import hashlib
import json
import subprocess
import sys
from pathlib import Path

REPO = Path("D:/Projects/SheruKiAseiTesi").resolve()
CLONE = Path("C:/Users/Free Soul/.codex/visualizations/2026/12/04/01a23fd6-f788-7ec2-9d50-70e96fb54142/SantaFootContactQA").resolve()
DISTANCE = "6cd7cc8"
SHARED = "f558976c3b35c7a418f19a53549b71d45b688cd1"


def git(*args):
    return subprocess.check_output(["git", *args], cwd=REPO)


def main():
    mode = sys.argv[1]
    if mode not in ("historical", "published", "candidate"):
        raise SystemExit("Choose historical, published or candidate")
    if not (CLONE / "AgentQA" / "IsolatedProfile.active").is_file():
        raise SystemExit("The disposable QA marker is missing")
    if (CLONE / "Temp" / "UnityLockfile").exists():
        raise SystemExit("Close the QA Editor before changing its imported revision")
    revision = DISTANCE if mode == "historical" else SHARED
    paths = git("diff", "--name-only", "--no-renames", "-z", DISTANCE, SHARED, "--", "Assets").decode().split("\0")
    paths = [path for path in paths if path]
    optimizations = [
        "Assets/3D Runner Engine/Scripts/Gameplay/D3Item.cs",
        "Assets/3D Runner Engine/Scripts/Gameplay/D3CoinRotation.cs",
    ]
    paths.extend(path for path in optimizations if path not in paths)
    records = []
    for relative in paths:
        destination = (CLONE / relative).resolve()
        if not destination.is_relative_to(CLONE / "Assets"):
            raise SystemExit("Private asset destination escaped the checked clone")
        exists = subprocess.run(["git", "cat-file", "-e", f"{revision}:{relative}"], cwd=REPO, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL).returncode == 0
        if not exists:
            if destination.is_file():
                destination.unlink()
            records.append({"path": relative, "present": False})
            continue
        source = git("show", f"{revision}:{relative}")
        if mode == "candidate" and relative in [*optimizations, "Assets/Runner/Scripts/SharedRunningContact.cs"]:
            source = (REPO / relative).read_bytes()
        destination.parent.mkdir(parents=True, exist_ok=True)
        if not destination.is_file() or destination.read_bytes() != source:
            destination.write_bytes(source)
        records.append({"path": relative, "present": True, "sha256": hashlib.sha256(source).hexdigest()})
    if mode == "historical":
        shared_folder = CLONE / "Assets/Runner/Characters/SharedMotion"
        if shared_folder.is_dir() and not any(shared_folder.iterdir()):
            shared_folder.rmdir()
    output = CLONE / "AgentQA" / "Revision.json"
    output.write_text(json.dumps({"mode": mode, "reference": git("rev-parse", revision).decode().strip(), "assets": records}, indent=2) + "\n")
    print(f"{len(records)} exact historical/current asset paths {mode} in the private copy")


if __name__ == "__main__":
    main()
