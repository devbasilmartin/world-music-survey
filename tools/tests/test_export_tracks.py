import json
import os

import pytest

import export_tracks as ex

SAMPLE_MD = """\
# A Survey of Something — Installment 3: Things (c. 1950-1969)

Document intro that belongs to no section.

## FIRST SECTION (Somewhere, c. 1950)

First intro line,
continued on a second line.

Second intro paragraph.

- Song One — Artist A
- Village Song — (Traditional)

## SECOND SECTION

- River Deep - Mountain High — Ike & Tina Turner
- Shakti (fusion — McLaughlin, Zakir) — (Traditional)
"""

SAMPLE_IMPORT = """\
Song One - Artist A
Village Song
River Deep - Mountain High - Ike & Tina Turner
Shakti (fusion — McLaughlin, Zakir)
"""


def write(tmp_path, name, text):
    p = tmp_path / name
    p.write_text(text, encoding="utf-8")
    return str(p)


def test_parse_markdown_sections_intros_and_entries(tmp_path):
    rows = ex.parse_markdown(write(tmp_path, "x.md", SAMPLE_MD))
    assert [r["title"] for r in rows] == [
        "Song One", "Village Song", "River Deep - Mountain High", "Shakti (fusion — McLaughlin, Zakir)",
    ]
    assert rows[0]["section_title"] == "FIRST SECTION (Somewhere, c. 1950)"
    assert rows[0]["section_intro"] == (
        "First intro line, continued on a second line.\n\nSecond intro paragraph."
    )
    assert rows[2]["section_title"] == "SECOND SECTION"
    assert rows[2]["section_intro"] == ""
    assert rows[0]["line_number"] == 12


def test_traditional_entries_have_empty_artist(tmp_path):
    rows = ex.parse_markdown(write(tmp_path, "x.md", SAMPLE_MD))
    assert rows[0]["artist"] == "Artist A" and rows[0]["is_traditional"] is False
    assert rows[1]["artist"] == "" and rows[1]["is_traditional"] is True
    # Split on the LAST em dash, so a dash inside the title survives.
    assert rows[3]["is_traditional"] is True


def test_entries_before_any_section_use_the_document_heading(tmp_path):
    md = "# Indigenous Traditions\n\nIntro text.\n\n- Song — (Traditional)\n"
    rows = ex.parse_markdown(write(tmp_path, "x.md", md))
    assert rows[0]["section_title"] == "Indigenous Traditions"
    assert rows[0]["section_intro"] == "Intro text."


def test_prose_bullets_above_the_first_section_are_not_tracks(tmp_path):
    md = "# Early Era\n\nAnchors:\n- Fisk Jubilee Singers — the spiritual tradition\n\n## ERA 1\n\n- Song — Artist\n"
    rows = ex.parse_markdown(write(tmp_path, "x.md", md))
    assert [r["title"] for r in rows] == ["Song"]


def test_cross_check_passes_when_import_matches(tmp_path):
    rows = ex.parse_markdown(write(tmp_path, "x.md", SAMPLE_MD))
    imp = write(tmp_path, "x_IMPORT.txt", SAMPLE_IMPORT)
    assert ex.cross_check(rows, imp) == []


def test_cross_check_reports_differences(tmp_path):
    rows = ex.parse_markdown(write(tmp_path, "x.md", SAMPLE_MD))
    imp = write(tmp_path, "x_IMPORT.txt", SAMPLE_IMPORT.replace("Artist A", "Artist B") + "Extra Song\n")
    problems = ex.cross_check(rows, imp)
    assert any("Song One - Artist A" in p and "Song One - Artist B" in p for p in problems)
    assert any("Extra Song" in p for p in problems)


@pytest.mark.parametrize("stem, path, number, era", [
    ("latam_music", "latam_music_3_RECORDING_GOLDEN_AGE_IMPORT.txt", 3, "RECORDING_GOLDEN_AGE"),
    ("european_music", "european_music_4_ROMANTIC_pt1_IMPORT.txt", 4, "ROMANTIC_pt1"),
    ("american_music", "american_music_1960s_DEEP_IMPORT.txt", 7, "1960s_DEEP"),
    ("capstone_music", "capstone_music_GLOBAL_FUSION_IMPORT.txt", 1, "GLOBAL_FUSION"),
])
def test_installment_number_and_era(stem, path, number, era):
    assert ex.installment_info(stem, path, position=number) == (number, era)


def test_render_uses_forward_slashes_and_lf():
    row = {f: "" for f in ex.FIELDS}
    row.update(region_stem="x_music", installment_number=1, is_traditional=True,
               line_number=5, source_file="survey/x_music_1_A.md", title="Café")
    js, csv_text = ex.render([row])
    assert "\r" not in js and "\r" not in csv_text
    assert "\\" not in js and "\\" not in csv_text
    assert json.loads(js)[0]["title"] == "Café"
    assert csv_text.splitlines()[0] == ",".join(ex.FIELDS)
    assert csv_text.splitlines()[1].split(",")[ex.FIELDS.index("is_traditional")] == "1"


def test_whole_corpus_exports_every_installment():
    cwd = os.getcwd()
    try:
        rows, problems = ex.export_all()
    finally:
        os.chdir(cwd)
    assert len({r["source_file"] for r in rows}) == 107
    assert len(rows) > 5000
    assert all(r["source_file"].startswith("survey/") for r in rows)
    assert all(r["title"] for r in rows)
