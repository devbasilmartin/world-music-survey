#!/usr/bin/env python3
"""Validation gate for the World Music Survey corpus.

Until now this lived only as a code block pasted inside CLAUDE_CODE_CONTINUE_SURVEY.md
and copied out by hand each loop iteration. It is a real script now, so it can be run
over the whole repo and wired into CI.

Usage:
    tools/validate.py --all                 check every file in the repo
    tools/validate.py --gate <STEM>         the per-installment gate the build loop runs
    tools/validate.py --region <stem>       check one region's installments
    tools/validate.py --file <path>         check one import file

Exit status is 1 if any ERROR was found, 0 otherwise. Warnings never fail the build.
"""

import argparse
import glob
import os
import re
import sys
from collections import defaultdict

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from surveylib import (  # noqa: E402
    SURVEY_DIR,
    enter_survey_dir,
    KNOWN_MULTI_SEP_TITLES,
    NAVIGATIONAL_RE,
    norm_pair,
    norm_title,
    read_entries,
    same_recording,
    split_entry,
)

REGION_STEMS = [
    "american_music", "european_music", "latam_music", "ssa_west_music",
    "ssa_south_music", "ssa_central_music", "ssa_east_music", "ssa_sahel_music",
    "south_asia_music", "china_music", "japan_music", "korea_music", "mena_music",
    "sea_music", "carib_music", "casia_music", "pacific_music", "jewish_music",
    "capstone_music",
]

errors = []
warnings = []


def err(msg):
    errors.append(msg)


def warn(msg):
    warnings.append(msg)


def check_file_hygiene(path):
    """Line-level checks on a single import file."""
    with open(path, encoding="utf-8") as fh:
        raw = fh.readlines()
    for i, line in enumerate(raw, 1):
        text = line.rstrip("\n")
        if not text.strip():
            err(f"{path}:{i} blank line")
            continue
        if text != text.strip():
            err(f"{path}:{i} leading/trailing whitespace: {text!r}")
        title, _ = split_entry(text)
        if text.count(" - ") >= 2 and title not in KNOWN_MULTI_SEP_TITLES:
            err(f"{path}:{i} two separators (two songs on one line?): {text}")
        if NAVIGATIONAL_RE.match(text):
            warn(f"{path}:{i} navigational header, not a track: {text}")
        nonascii = {c for c in text if ord(c) > 127}
        if nonascii:
            warn(f"{path}:{i} non-ASCII {sorted(nonascii)!r}: {text}")


# Two dedup rules, and which file gets which is a real distinction, not a fudge.
#
# TITLE-ONLY is the gate the build loop applies when writing a new installment.
# Within one region a repeated title is almost always the same song, so collapsing
# on title alone catches near-miss restatements before they land.
#
# TITLE+ARTIST applies wherever a file deliberately carries two different songs
# that share a title. That is true of the world master by design (Gershwin's
# "Summertime" and Vybz Kartel's "Summer Time"), and it is true of the United
# States and Europe surveys, which were built BEFORE the title-only rule existed
# and which intentionally include, among others, "We Shall Overcome" by both Pete
# Seeger and Mahalia Jackson, and "Gloria" by both Patti Smith and The Shadows of
# Knight. Enforcing title-only on them retroactively would demand deleting one of
# each pair, which would be vandalism, so they are checked on title+artist instead.
# New regions built by the loop are held to the stricter rule.
PAIR_DEDUPED = {
    "MASTER_WORLD_FULL_SURVEY_IMPORT.txt",
    "MASTER_USA_FULL_SURVEY_IMPORT.txt",
    "MASTER_combined_pre1970_IMPORT.txt",
}

# Regions built before the title-only rule was adopted.
LEGACY_REGIONS = {"american_music", "european_music"}


def check_internal_dups(path):
    """No two entries inside one file may collide on that file's dedup key."""
    pair = os.path.basename(path) in PAIR_DEDUPED or any(
        os.path.basename(path).startswith(r) for r in LEGACY_REGIONS
    )
    seen = {}
    for i, text in read_entries(path):
        key = norm_pair(text) if pair else norm_title(text)
        if key in seen:
            report = warn if any(
                os.path.basename(path).startswith(r) for r in LEGACY_REGIONS
            ) else err
            report(f"{path}:{i} internal dup: '{text}' vs line {seen[key][0]} '{seen[key][1]}'")
        else:
            seen[key] = (i, text)


def region_files(stem):
    return sorted(f for f in glob.glob(f"{stem}_*_IMPORT.txt") if not f.startswith("MASTER_"))


def check_region_cross_dups(stem):
    """Every entry must be unique across a region.

    In legacy regions this is a warning rather than an error. The US survey's
    `american_music_survey_PART1` is an early omnibus covering colonial-to-present
    that the later per-decade `_DEEP` installments then re-covered in depth, so the
    overlap is how that survey was built, not a defect in it. The invariant that
    actually matters there — the region master contains everything, deduplicated —
    is enforced separately by check_master_coverage().
    """
    legacy = stem in LEGACY_REGIONS
    report = warn if legacy else err
    seen = {}
    for path in region_files(stem):
        for i, text in read_entries(path):
            key = norm_pair(text) if legacy else norm_title(text)
            if key in seen and seen[key][0] != path:
                report(f"{path}:{i} CROSS dup in region '{stem}': '{text}' already in {seen[key][0]}")
            seen.setdefault(key, (path, text))


def check_pairing():
    """Every installment .md needs its _IMPORT.txt and vice versa."""
    for path in glob.glob("*_IMPORT.txt"):
        if path.startswith("MASTER_"):
            continue
        md = path[: -len("_IMPORT.txt")] + ".md"
        if not os.path.exists(md):
            err(f"{path} has no matching narrative {md}")
    for md in glob.glob("*_music_*.md"):
        if md.startswith("MASTER_"):
            continue
        txt = md[:-3] + "_IMPORT.txt"
        if not os.path.exists(txt):
            err(f"{md} has no matching import file {txt}")


def check_master_coverage():
    """Each region master must be a deduplicated superset of its installments."""
    masters = {
        "american_music": "MASTER_USA_FULL_SURVEY_IMPORT.txt",
        "european_music": "MASTER_EUROPE_FULL_SURVEY_IMPORT.txt",
        "latam_music": "MASTER_LATAM_FULL_SURVEY_IMPORT.txt",
        "ssa_west_music": "MASTER_SSA_WEST_FULL_SURVEY_IMPORT.txt",
        "ssa_south_music": "MASTER_SSA_SOUTH_FULL_SURVEY_IMPORT.txt",
        "ssa_central_music": "MASTER_SSA_CENTRAL_FULL_SURVEY_IMPORT.txt",
        "ssa_east_music": "MASTER_SSA_EAST_FULL_SURVEY_IMPORT.txt",
        "ssa_sahel_music": "MASTER_SSA_SAHEL_FULL_SURVEY_IMPORT.txt",
        "south_asia_music": "MASTER_SOUTH_ASIA_FULL_SURVEY_IMPORT.txt",
        "china_music": "MASTER_CHINA_FULL_SURVEY_IMPORT.txt",
        "japan_music": "MASTER_JAPAN_FULL_SURVEY_IMPORT.txt",
        "korea_music": "MASTER_KOREA_FULL_SURVEY_IMPORT.txt",
        "mena_music": "MASTER_MENA_FULL_SURVEY_IMPORT.txt",
        "sea_music": "MASTER_SEA_FULL_SURVEY_IMPORT.txt",
        "carib_music": "MASTER_CARIB_FULL_SURVEY_IMPORT.txt",
        "casia_music": "MASTER_CASIA_FULL_SURVEY_IMPORT.txt",
        "pacific_music": "MASTER_PACIFIC_FULL_SURVEY_IMPORT.txt",
        "jewish_music": "MASTER_JEWISH_FULL_SURVEY_IMPORT.txt",
    }
    for stem, master in masters.items():
        if not os.path.exists(master):
            err(f"region '{stem}' has no master import file ({master} missing)")
            continue
        # Bucket the master by title, then match within a bucket using the same
        # credit-variant merge the master builder used, so "West End Blues - Louis
        # Armstrong" is recognised as covering "... - Louis Armstrong and His Hot
        # Five". Comparing exact strings would flag every credit variant as a loss.
        buckets = {}
        for _, t in read_entries(master):
            buckets.setdefault(norm_title(t), []).append(t)
        for path in region_files(stem):
            for i, text in read_entries(path):
                candidates = buckets.get(norm_title(text), [])
                if not any(same_recording(text, c) for c in candidates):
                    err(f"{path}:{i} missing from {master}: {text}")


def run_gate(stem):
    """The per-installment gate: what the build loop runs before committing."""
    imp = f"{stem}_IMPORT.txt"
    if not os.path.exists(imp):
        err(f"{imp} does not exist")
        return
    region = next((r for r in REGION_STEMS if stem.startswith(r)), None)
    if region is None:
        err(f"cannot infer region stem from '{stem}'")
        return
    check_file_hygiene(imp)
    check_internal_dups(imp)
    prior = {}
    for path in region_files(region):
        if path == imp:
            continue
        for _, text in read_entries(path):
            prior.setdefault(norm_title(text), path)
    for i, text in read_entries(imp):
        if norm_title(text) in prior:
            err(f"{imp}:{i} CROSS dup: '{text}' already in {prior[norm_title(text)]}")
    lines = list(read_entries(imp))
    named = sum(1 for _, t in lines if " - " in t)
    print(f"{imp}: {len(lines)} lines | named: {named} | bare: {len(lines) - named}")


def run_all():
    imports = sorted(glob.glob("*_IMPORT.txt"))
    for path in imports:
        check_file_hygiene(path)
        check_internal_dups(path)
    for stem in REGION_STEMS:
        check_region_cross_dups(stem)
    check_pairing()
    check_master_coverage()

    installments = [f for f in imports if not f.startswith("MASTER_")]
    total = sum(1 for f in installments for _ in read_entries(f))
    print(f"{len(installments)} installment import files | {total} track lines")
    print(f"{len(glob.glob('MASTER_*_IMPORT.txt'))} master import files")


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    g = ap.add_mutually_exclusive_group(required=True)
    g.add_argument("--all", action="store_true", help="check the whole repo")
    g.add_argument("--gate", metavar="STEM", help="per-installment gate")
    g.add_argument("--region", metavar="STEM", help="check one region")
    g.add_argument("--file", metavar="PATH", help="check one import file")
    ap.add_argument("--strict", action="store_true", help="treat warnings as errors")
    args = ap.parse_args()
    if args.file:
        args.file = os.path.relpath(os.path.abspath(args.file), SURVEY_DIR)
    enter_survey_dir()

    if args.all:
        run_all()
    elif args.gate:
        run_gate(args.gate)
    elif args.region:
        for path in region_files(args.region):
            check_file_hygiene(path)
            check_internal_dups(path)
        check_region_cross_dups(args.region)
    elif args.file:
        check_file_hygiene(args.file)
        check_internal_dups(args.file)

    if warnings:
        print(f"\n{len(warnings)} WARNING(S):")
        for w in warnings[:40]:
            print("  " + w)
        if len(warnings) > 40:
            print(f"  ... and {len(warnings) - 40} more")
    if errors:
        print(f"\n{len(errors)} ERROR(S):")
        for e in errors[:40]:
            print("  " + e)
        if len(errors) > 40:
            print(f"  ... and {len(errors) - 40} more")
        print("\nVALIDATION FAILED")
        return 1
    if warnings and args.strict:
        print("\nVALIDATION FAILED (--strict: warnings are errors)")
        return 1
    print("\nVALIDATION PASSED" + (f" ({len(warnings)} warnings)" if warnings else ""))
    return 0


if __name__ == "__main__":
    sys.exit(main())
