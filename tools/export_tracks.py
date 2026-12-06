#!/usr/bin/env python3
"""Export every installment in the survey as structured track rows.

Reads each installment's narrative .md (the only place section titles and intros
live), turns every "- Title — Artist" line into a row, and writes:

    survey/tracks.json   list of row objects
    survey/tracks.csv    same rows, one per line (is_traditional as 1/0)

These are the data source for the SQL seed loader.

start_year and end_year come from the years in the narrative's "# " title, e.g.
"(c. 1600-1750)". Both are empty for an undated installment; a start alone means
it runs to the present; an end alone means "before that year". To date or correct
an installment, add it to survey/installment_years.json, which wins over the title:

    {"survey/<file>.md": {"start_year": 1600, "end_year": 1750}}

Each narrative row is cross-checked against the matching _IMPORT.txt. A
traditional entry should appear there as the bare title, anything else as
"Title - Artist". Differences are printed, never silently fixed: the narrative
is exported as written.

Usage:
    tools/export_tracks.py            write the exports and print any mismatches
    tools/export_tracks.py --check    exit 1 if the exports are out of date
"""

import argparse
import csv
import difflib
import io
import json
import os
import re
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from build_masters import BUILD_ORDER, region_files  # noqa: E402
from surveylib import enter_survey_dir, read_entries, split_entry  # noqa: E402

JSON_OUT = "tracks.json"
CSV_OUT = "tracks.csv"
YEARS_FILE = "installment_years.json"
TRADITIONAL = "(Traditional)"
SEP = " — "  # em dash between title and artist in the narrative

FIELDS = [
    "region_stem", "region_label", "installment_number", "era", "start_year", "end_year",
    "section_title", "section_intro", "title", "artist", "is_traditional",
    "source_file", "line_number",
]


def installment_info(stem, import_path, position):
    """(installment number, era) from an import file name.

    Numbered files ("latam_music_3_RECORDING_GOLDEN_AGE_IMPORT.txt") carry their
    number. The US and capstone files have none, so they use their 1-based
    position in build order. The era is the rest of the name, as written.
    """
    name = os.path.basename(import_path)[: -len("_IMPORT.txt")]
    rest = name[len(stem) + 1:]
    m = re.match(r"^(\d+)_(.+)$", rest)
    if m:
        return int(m.group(1)), m.group(2)
    return position, rest


_RANGE = re.compile(
    r"(pre-)?\b(\d{3,4})s?\s*(?:-|–|\bto\b)\s*(?:c\.\s*)?(?:(\d{4})(s)?|present\b|now\b)",
    re.IGNORECASE)
_BEFORE = re.compile(r"\bpre-(\d{4})\b", re.IGNORECASE)
_DECADE = re.compile(r"\b(\d{3}0)s\b")


def parse_years(title):
    """(start year, end year) stated in an installment title; None where unstated."""
    m = _RANGE.search(title)
    if m:
        before, start, end, end_is_decade = m.groups()
        if end:
            end = int(end) + (9 if end_is_decade else 0)
        return (None if before else int(start)), end
    m = _BEFORE.search(title)
    if m:
        return None, int(m.group(1))
    m = _DECADE.search(title)
    if m:
        return int(m.group(1)), int(m.group(1)) + 9
    return None, None


def document_title(path):
    with open(path, encoding="utf-8") as fh:
        return next((l[2:].strip() for l in fh if l.startswith("# ")), "")


def load_year_overrides(path=YEARS_FILE):
    """{source file: (start, end)} from the hand-maintained corrections file."""
    if not os.path.exists(path):
        return {}
    with open(path, encoding="utf-8") as fh:
        data = json.load(fh)
    return {k: (v.get("start_year"), v.get("end_year")) for k, v in data.items()}


def _paragraphs(lines):
    """Join wrapped prose lines into paragraphs separated by a blank line."""
    paras, current = [], []
    for line in lines:
        if line.strip():
            current.append(line.strip())
        elif current:
            paras.append(" ".join(current))
            current = []
    if current:
        paras.append(" ".join(current))
    return "\n\n".join(paras)


def parse_markdown(path):
    """Rows (without region fields) for every '- Title — Artist' line in a narrative."""
    with open(path, encoding="utf-8") as fh:
        lines = [l.rstrip("\n") for l in fh]

    # Bullets above the first "##" are prose (e.g. the "authenticity anchors"
    # list in american_music_EARLY_expanded.md), unless the file has no
    # sections at all, as in american_music_INDIGENOUS.md.
    has_sections = any(l.startswith("## ") for l in lines)

    rows = []
    doc_title, doc_intro = "", []
    section, intro, in_intro = None, [], False

    for i, line in enumerate(lines, 1):
        if line.startswith("## "):
            section, intro, in_intro = line[3:].strip(), [], True
        elif line.startswith("# "):
            doc_title = line[2:].strip()
        elif line.startswith("- ") and (section is not None or not has_sections):
            in_intro = False
            body = line[2:].strip()
            if SEP in body:
                title, artist = body.rsplit(SEP, 1)
            else:
                title, artist = body, ""
            traditional = artist.strip() == TRADITIONAL
            rows.append({
                "section_title": section if section is not None else doc_title,
                "section_intro": _paragraphs(intro if section is not None else doc_intro),
                "title": title.strip(),
                "artist": "" if traditional else artist.strip(),
                "is_traditional": traditional,
                "line_number": i,
            })
        elif section is None:
            doc_intro.append(line)
        elif in_intro:
            intro.append(line)
    return rows


def expected_import_line(row):
    return row["title"] if row["is_traditional"] or not row["artist"] else f"{row['title']} - {row['artist']}"


def cross_check(rows, import_path):
    """Differences between the narrative rows and the import file, as readable lines."""
    md_name = os.path.basename(import_path)[: -len("_IMPORT.txt")] + ".md"
    want = [expected_import_line(r) for r in rows]
    have_entries = list(read_entries(import_path))
    have = [t.strip() for _, t in have_entries]
    problems = []
    sm = difflib.SequenceMatcher(a=want, b=have, autojunk=False)
    for op, a1, a2, b1, b2 in sm.get_opcodes():
        if op == "equal":
            continue
        for k in range(max(a2 - a1, b2 - b1)):
            a, b = a1 + k, b1 + k
            md_part = f"{md_name}:{rows[a]['line_number']} '{want[a]}'" if a < a2 else None
            imp_part = f"{os.path.basename(import_path)}:{have_entries[b][0]} '{have[b]}'" if b < b2 else None
            if md_part and imp_part:
                problems.append(f"differs: {md_part} vs {imp_part}")
            elif md_part:
                problems.append(f"only in narrative: {md_part}")
            else:
                problems.append(f"only in import: {imp_part}")
    return problems


def export_all():
    """All rows for every installment in build order, plus cross-check problems."""
    enter_survey_dir()
    rows, problems = [], []
    overrides = load_year_overrides()
    unused = set(overrides)
    for label, stem in BUILD_ORDER:
        for pos, import_path in enumerate(region_files(stem), 1):
            number, era = installment_info(stem, import_path, pos)
            md = import_path[: -len("_IMPORT.txt")] + ".md"
            if not os.path.exists(md):
                problems.append(f"narrative missing: {md}")
                continue
            source = f"survey/{md}".replace("\\", "/")
            unused.discard(source)
            start, end = overrides.get(source) or parse_years(document_title(md))
            file_rows = parse_markdown(md)
            problems += cross_check(file_rows, import_path)
            for r in file_rows:
                rows.append({
                    "region_stem": stem,
                    "region_label": label,
                    "installment_number": number,
                    "era": era,
                    "start_year": start,
                    "end_year": end,
                    **{k: r[k] for k in ("section_title", "section_intro", "title", "artist", "is_traditional")},
                    "source_file": source,
                    "line_number": r["line_number"],
                })
    problems += [f"{YEARS_FILE}: no installment named {k}" for k in sorted(unused)]
    return rows, problems


def render(rows):
    """(json text, csv text), both with LF line endings."""
    js = json.dumps([{k: r[k] for k in FIELDS} for r in rows], ensure_ascii=False, indent=2) + "\n"
    buf = io.StringIO()
    w = csv.writer(buf, lineterminator="\n")
    w.writerow(FIELDS)
    for r in rows:
        w.writerow([int(r[k]) if k == "is_traditional" else r[k] for k in FIELDS])
    return js, buf.getvalue()


def _read(path):
    # Text mode folds CRLF to LF, so a Windows checkout compares equal.
    if not os.path.exists(path):
        return ""
    with open(path, encoding="utf-8") as fh:
        return fh.read()


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--check", action="store_true", help="exit 1 if the exports are stale")
    args = ap.parse_args()

    rows, problems = export_all()
    js, csv_text = render(rows)
    installments = len({r["source_file"] for r in rows})

    if args.check:
        stale = [p for p, text in ((JSON_OUT, js), (CSV_OUT, csv_text)) if _read(p) != text]
        if stale:
            print(f"{', '.join(stale)} out of date — run tools/export_tracks.py")
            return 1
        print(f"{JSON_OUT} and {CSV_OUT} are up to date ({len(rows)} rows)")
        return 0

    for path, text in ((JSON_OUT, js), (CSV_OUT, csv_text)):
        with open(path, "w", encoding="utf-8", newline="") as fh:
            fh.write(text)
    print(f"{len(rows)} rows from {installments} installments -> {JSON_OUT}, {CSV_OUT}")
    print(f"{len(problems)} narrative/import mismatches")
    for p in problems:
        print(f"  {p}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
