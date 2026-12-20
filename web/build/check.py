"""Verify model packs and quiz data before building or publishing."""
import csv
import hashlib
import re
from pathlib import Path

root = Path(__file__).resolve().parents[2]
resources = root / "Assets/Resources"
packs = root / "web/models"


def rows(name):
    return (resources / name).read_text(encoding="utf-8-sig").splitlines()


def require(ok, message):
    if not ok:
        raise SystemExit(message)


files = set()
for line in rows("Anatomy/packs.txt"):
    key, name, size = line.split("|")
    data = (packs / name).read_bytes()
    digest = hashlib.sha256(data).hexdigest()[:16]
    require(name == f"{key}-{digest}.bin" and len(data) == int(size), f"Invalid pack {name}")
    require(name not in files, f"Duplicate pack {name}")
    files.add(name)
require(files and files == {p.name for p in packs.glob("*.bin")}, "Pack manifest mismatch")

catalog = dict(line.split("|")[:2] for line in rows("Anatomy/catalog.txt"))
terms = set(catalog.values()) | {r.split("|")[1] for r in rows("Landmarks.txt")}
aliases = set()
for line in rows("AnswerNames.txt"):
    name, *variants = line.split("|")
    require(name in terms and name not in aliases, f"Unknown or repeated term {name}")
    require(variants and all(v.strip() for v in variants), f"Empty alias for {name}")
    aliases.add(name)

with (root / "docs/audits/PinEvidence85.csv").open(encoding="utf-8-sig") as stream:
    audit = list(csv.DictReader(stream))
require(len({r["ID"] for r in audit}) == len(audit) == 85, "Incomplete audit snapshot")
for row in audit:
    require(catalog.get(row["ID"]) == row["Answer"], f"Review {row['ID']}")
print(f"Verified {len(files)} packs, {len(aliases)} alias groups and {len(audit)} audit entries.")

# Keep links valid when the project is reorganized.

for page in [root / "README.md", *sorted((root / "docs").glob("*.md"))]:
    for link in re.findall(r"\]\(([^)]+)\)", page.read_text(encoding="utf-8")):
        if link.startswith(("https://", "http://", "#")):
            continue
        path = page.parent / link.split("#")[0]
        require(path.exists(), f"Broken link in {page.name} to {link}")

holds = {row["ID"] for row in audit if row["New mixed tests"] == "Hold"}
source = (root / "Assets/Scripts/Learning/AnswerNames.cs").read_text()
blocked = source.split("PendingIdentification =", 1)[1].split(";", 1)[0]
require(holds == set(re.findall(r'"([^"]+)"', blocked)), "Quiz holds differ from source review")
print("Documentation paths and mixed exam exclusions verified.")
