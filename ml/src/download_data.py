"""Download or locate the Coffee Sales dataset (ihelon/coffee-sales)."""
from __future__ import annotations

import hashlib
import shutil
import sys
from pathlib import Path

DATASET_SLUG = "ihelon/coffee-sales"
REQUIRED_FILES = ("index_1.csv", "index_2.csv")

EXPECTED_SHA256 = {
    "index_1.csv": "2A600445A1836DA436A3E890E1E1CCE0ECF279D369D3A9E280DB3EA0D06B594E",
    "index_2.csv": "793D2EAFF83354112C274C6C8AB53AF0198196B782892A213773B62283813149",
}


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(65536), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def has_all_files(directory: Path) -> bool:
    return all((directory / name).is_file() for name in REQUIRED_FILES)


def main() -> int:
    ml_root = Path(__file__).resolve().parents[1]
    repo_root = ml_root.parent
    target_dir = ml_root / "data" / "raw" / "coffee_sales"
    target_dir.mkdir(parents=True, exist_ok=True)

    # 1. Check local locations first
    local_candidates = [
        target_dir,
        repo_root / "tools" / "data" / "raw",
    ]
    for candidate in local_candidates:
        if has_all_files(candidate):
            if candidate.resolve() != target_dir.resolve():
                for name in REQUIRED_FILES:
                    shutil.copy2(candidate / name, target_dir / name)
            print(f"Found local Coffee Sales files in: {candidate}")
            break
    else:
        # 2. Download via kagglehub
        try:
            import kagglehub
        except ImportError:
            print("Missing dependency 'kagglehub'. Run pip install -r ml/requirements.txt.", file=sys.stderr)
            return 1

        print(f"Downloading dataset '{DATASET_SLUG}' via kagglehub...")
        try:
            downloaded_path = Path(kagglehub.dataset_download(DATASET_SLUG))
        except Exception as exc:
            print(
                f"Failed to download '{DATASET_SLUG}': {exc}\n"
                "If Kaggle requires authentication, please configure Kaggle credentials "
                "(e.g., KAGGLE_USERNAME/KAGGLE_KEY or ~/.kaggle/kaggle.json) and re-run.",
                file=sys.stderr,
            )
            return 2

        copied = 0
        for name in REQUIRED_FILES:
            matches = list(downloaded_path.rglob(name))
            if not matches:
                print(f"Missing expected file '{name}' in {downloaded_path}", file=sys.stderr)
                return 1
            shutil.copy2(matches[0], target_dir / name)
            copied += 1
        print(f"Copied {copied} files to {target_dir}")

    # 3. Verify hashes
    for name in REQUIRED_FILES:
        file_path = target_dir / name
        digest = sha256_file(file_path)
        expected = EXPECTED_SHA256[name]
        status = "MATCH" if digest == expected else f"DIFFERENT (expected {expected})"
        print(f"{name}: size={file_path.stat().st_size} bytes, SHA-256={digest} [{status}]")

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
