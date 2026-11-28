"""Shared helpers for the World Music Survey corpus.

Two normalizers matter, and they are deliberately different:

  norm_title()  TITLE ONLY, artist discarded. This is the region-level dedup key
                locked in by CLAUDE_CODE_CONTINUE_SURVEY.md. Within one region a
                repeated title is almost always the same song, so collapsing on
                title alone is right and catches near-miss restatements.

  norm_pair()   TITLE + ARTIST. The global key. Across regions a shared title is
                often two different songs (Gershwin's "Summertime" vs. Vybz
                Kartel's "Summer Time"; The Crows' "Gee" vs. Girls' Generation's
                "Gee"), so the planet-wide master must keep both.
"""

import os
import re
import unicodedata

# The corpus (installments, masters, guides, build scripts) lives in survey/.
# Every tool works with paths relative to that folder, so call
# enter_survey_dir() once at the start of main().
REPO_ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SURVEY_DIR = os.path.join(REPO_ROOT, "survey")


def enter_survey_dir():
    """Make survey/ the working directory, whatever folder the tool was run from."""
    os.chdir(SURVEY_DIR)

# Real song titles that legitimately contain " - ". Without this the
# two-separator check (which exists to catch two songs crammed onto one line)
# fires on correct data.
KNOWN_MULTI_SEP_TITLES = {
    "River Deep - Mountain High",
    "Say It Loud - I'm Black and I'm Proud",
}

# Section-transition headers that leaked into import files as if they were
# tracks. They are navigational prose, not music, and they pollute a playlist
# import. Matched case-insensitively against the whole line.
NAVIGATIONAL_RE = re.compile(
    r"^(toward|onward|coda|epilogue|looking ahead|the road ahead|what comes next)\b",
    re.I,
)


def _fold(s: str) -> str:
    """Strip accents to ASCII."""
    return unicodedata.normalize("NFKD", s).encode("ascii", "ignore").decode()


def split_entry(line: str):
    """Split an import line into (title, artist). Artist is '' for bare titles.

    Splits on the LAST ' - ' when the line is a known multi-separator title, so
    'River Deep - Mountain High - Ike & Tina Turner' parses correctly.
    """
    line = line.strip()
    for known in KNOWN_MULTI_SEP_TITLES:
        if line.startswith(known + " - "):
            return known, line[len(known) + 3:]
    if " - " in line:
        title, artist = line.split(" - ", 1)
        return title, artist
    return line, ""


def norm_title(line: str) -> str:
    """Region-level dedup key: title only, parentheticals dropped, ASCII-folded."""
    title, _ = split_entry(line)
    title = re.sub(r"\([^)]*\)", "", title)
    return re.sub(r"[^a-z0-9]", "", _fold(title).lower())


def norm_artist(artist: str) -> str:
    """Normalize an artist credit for comparison."""
    artist = re.sub(r"\([^)]*\)", "", artist)
    artist = re.sub(r"\b(feat|ft|featuring|with)\b.*", "", artist, flags=re.I)
    artist = _fold(artist).lower()
    artist = re.sub(r"^\s*the\b", "", artist)
    return re.sub(r"[^a-z0-9]", "", artist)


def norm_pair(line: str) -> tuple:
    """Global dedup key: (title, artist). Keeps same-title/different-artist songs."""
    title, artist = split_entry(line)
    return norm_title(line), norm_artist(artist)


def same_recording(line_a: str, line_b: str) -> bool:
    """True when two entries with the same title are the same recording credited
    differently, e.g. 'Pedro Navaja - Ruben Blades' vs
    'Pedro Navaja - Ruben Blades and Willie Colon'. One credit containing the
    other means a collaborator was named in one place and not the other.
    """
    ta, aa = norm_pair(line_a)
    tb, ab = norm_pair(line_b)
    if ta != tb:
        return False
    if aa == ab:
        return True
    if not aa or not ab:          # one is a bare title, the other credited
        return True
    return aa.startswith(ab) or ab.startswith(aa)


def read_entries(path):
    """Yield (lineno, text) for non-empty lines of an import file."""
    with open(path, encoding="utf-8") as fh:
        for i, line in enumerate(fh, 1):
            text = line.rstrip("\n")
            if text.strip():
                yield i, text
