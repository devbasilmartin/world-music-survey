#!/usr/bin/env python3
"""Build deduplicated master import lists for the World Music Survey.

Two dedup rules are in play, and the difference is deliberate (see surveylib):

  Region masters use TITLE+ARTIST, merging credit variants. The runbook's
  title-only rule is the right *gate* when writing a new installment (it catches
  near-miss restatements before they land), but it is the wrong rule for
  assembling a master: applied there it deletes genuinely different songs that
  happen to share a title, and the US survey deliberately carries several pairs
  ("We Shall Overcome" by Pete Seeger AND by Mahalia Jackson; "Gloria" by The
  Shadows of Knight AND by Patti Smith).

  The world master uses the same rule across all regions, so Gershwin's
  "Summertime" and Vybz Kartel's "Summer Time" both survive, while a track
  legitimately claimed by two neighbouring regions (the Caribbean and Latin
  America both claim "Gasolina") is kept once, at its first appearance in build
  order.

Navigational section headers ("Toward Jamaica & the wider Caribbean (roads
ahead)") are excluded from the world master: they are prose, not music, and
searching for them in a music service returns nothing.

Usage:
    tools/build_masters.py --region american_music --out MASTER_USA_FULL_SURVEY_IMPORT.txt
    tools/build_masters.py --world
"""

import argparse
import glob
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from surveylib import NAVIGATIONAL_RE, enter_survey_dir, norm_pair, norm_title, read_entries, same_recording  # noqa: E402

# Regions in build order. The world master resolves cross-region duplicates in
# favour of whichever region appears first here.
BUILD_ORDER = [
    ("United States", "american_music"),
    ("Europe", "european_music"),
    ("Latin America", "latam_music"),
    ("Sub-Saharan Africa: West", "ssa_west_music"),
    ("Sub-Saharan Africa: Southern", "ssa_south_music"),
    ("Sub-Saharan Africa: Central", "ssa_central_music"),
    ("Sub-Saharan Africa: East", "ssa_east_music"),
    ("Sub-Saharan Africa: Sahel", "ssa_sahel_music"),
    ("South Asia", "south_asia_music"),
    ("East Asia: China", "china_music"),
    ("East Asia: Japan", "japan_music"),
    ("East Asia: Korea", "korea_music"),
    ("MENA", "mena_music"),
    ("Southeast Asia", "sea_music"),
    ("Caribbean", "carib_music"),
    ("Central Asia & the Caucasus", "casia_music"),
    ("Oceania / the Pacific", "pacific_music"),
    ("Jewish diaspora", "jewish_music"),
    ("Capstone: Global Fusion", "capstone_music"),
]

# The US installments predate the numbered-filename convention, so their
# chronological order has to be declared.
US_ORDER = [
    "american_music_INDIGENOUS",
    "american_music_EARLY_expanded",
    "american_music_MINSTRELSY_restored",
    "american_music_survey_PART1",
    "american_music_1890-1960_DEEP",
    "american_music_1960s_DEEP",
    "american_music_1970s_DEEP",
    "american_music_1980s_DEEP",
    "american_music_1990s_DEEP",
    "american_music_2000s_DEEP",
    "american_music_2010s_DEEP",
    "american_music_2020s_DEEP",
]


def region_files(stem):
    """A region's installment import files, in chronological order."""
    if stem == "american_music":
        return [f"{s}_IMPORT.txt" for s in US_ORDER if os.path.exists(f"{s}_IMPORT.txt")]
    files = [f for f in glob.glob(f"{stem}_*_IMPORT.txt") if not f.startswith("MASTER_")]

    def key(path):
        m = re.search(rf"^{stem}_(\d+)_", path)
        return (int(m.group(1)) if m else 0, path)

    return sorted(files, key=key)


def dedup(entries):
    """Collapse duplicates by title+artist, merging credit variants.

    entries: list of (source, text). Returns (kept, dropped) where dropped is a
    list of (text, source, reason, kept_text, kept_source).
    """
    kept, dropped = [], []
    by_title = {}
    for source, text in entries:
        tkey = norm_title(text)
        match = None
        for prev_text, prev_source in by_title.get(tkey, []):
            if same_recording(text, prev_text):
                match = (prev_text, prev_source)
                break
        if match:
            reason = "exact" if norm_pair(text) == norm_pair(match[0]) else "credit variant"
            dropped.append((text, source, reason, match[0], match[1]))
            continue
        by_title.setdefault(tkey, []).append((text, source))
        kept.append((source, text))
    return kept, dropped


def build_region(stem, out_path, verbose=True):
    entries = [(f, t) for f in region_files(stem) for _, t in read_entries(f)]
    kept, dropped = dedup(entries)
    with open(out_path, "w", encoding="utf-8") as fh:
        fh.write("\n".join(t for _, t in kept) + "\n")
    if verbose:
        print(f"{stem}: {len(entries)} raw -> {len(kept)} deduped ({len(dropped)} dropped) -> {out_path}")
    return kept, dropped


def build_world(out_path="MASTER_WORLD_FULL_SURVEY_IMPORT.txt",
                report_path="MASTER_WORLD_DEDUP_REPORT.md"):
    entries, nav = [], []
    per_region = []
    for label, stem in BUILD_ORDER:
        n = 0
        for f in region_files(stem):
            for _, text in read_entries(f):
                if NAVIGATIONAL_RE.match(text):
                    nav.append((text, f))
                    continue
                entries.append((label, text))
                n += 1
        per_region.append((label, n))

    kept, dropped = dedup(entries)
    with open(out_path, "w", encoding="utf-8") as fh:
        fh.write("\n".join(t for _, t in kept) + "\n")

    cross = [d for d in dropped if d[1] != d[4]]
    within = [d for d in dropped if d[1] == d[4]]

    lines = [
        "# World Master — Dedup Report",
        "",
        f"How `{out_path}` was assembled, and what it left out. Regenerate with "
        f"`tools/build_masters.py --world`.",
        "",
        "## Result",
        "",
        f"- **{len(kept)} tracks** in the world master",
        f"- {len(entries) + len(nav)} raw entries across all 107 installments",
        f"- {len(nav)} navigational headers excluded (prose, not music)",
        f"- {len(dropped)} duplicates collapsed "
        f"({len(cross)} across regions, {len(within)} within a region)",
        "",
        "## The rule",
        "",
        "Dedup key is **title + artist**, not title alone. Across the whole planet a shared",
        "title is usually two different songs — Gershwin's \"Summertime\" and Vybz Kartel's",
        "\"Summer Time\", The Crows' \"Gee\" and Girls' Generation's \"Gee\" — and all of those",
        "survive here. What does collapse: the same recording credited two ways (\"Pedro Navaja",
        "- Ruben Blades\" and \"Pedro Navaja - Ruben Blades and Willie Colon\"), and a track two",
        "neighbouring regions both legitimately claim. Those are kept once, at their **first",
        "appearance in build order**, so the Caribbean's and Latin America's shared Cuban",
        "repertoire lands under Latin America, which is built first.",
        "",
        "Each region master remains complete and standalone — nothing was removed from those.",
        "",
        "## Tracks per region contributed",
        "",
        "| Region | Entries |",
        "|---|---|",
    ]
    for label, n in per_region:
        lines.append(f"| {label} | {n} |")
    lines += ["", "## Cross-region duplicates collapsed", "",
              "| Kept | Region | Dropped | Region | Reason |", "|---|---|---|---|---|"]
    for text, source, reason, kept_text, kept_source in sorted(cross, key=lambda d: d[4]):
        lines.append(f"| {kept_text} | {kept_source} | {text} | {source} | {reason} |")
    if within:
        lines += ["", "## Within-region duplicates collapsed", "",
                  "| Kept | Dropped | Region | Reason |", "|---|---|---|---|"]
        for text, source, reason, kept_text, _ in sorted(within, key=lambda d: d[1]):
            lines.append(f"| {kept_text} | {text} | {source} | {reason} |")
    lines += ["", "## Navigational headers excluded", "",
              "These are section-transition prose that leaked into the import files as if they",
              "were tracks. They are still present in the installment and region master files;",
              "they are only excluded here.", "",
              "| Entry | Source |", "|---|---|"]
    for text, f in nav:
        lines.append(f"| {text} | `{f}` |")

    with open(report_path, "w", encoding="utf-8") as fh:
        fh.write("\n".join(lines) + "\n")

    print(f"world master: {len(entries) + len(nav)} raw -> {len(kept)} tracks -> {out_path}")
    print(f"  {len(nav)} navigational headers excluded")
    print(f"  {len(dropped)} duplicates collapsed ({len(cross)} cross-region, {len(within)} within-region)")
    print(f"  report -> {report_path}")
    return kept


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--region", metavar="STEM")
    ap.add_argument("--out", metavar="PATH")
    ap.add_argument("--world", action="store_true")
    args = ap.parse_args()
    if args.out:
        args.out = os.path.abspath(args.out)
    enter_survey_dir()
    if args.region:
        if not args.out:
            ap.error("--region requires --out")
        build_region(args.region, args.out)
    elif args.world:
        build_world()
    else:
        ap.error("pass --region or --world")


if __name__ == "__main__":
    main()
