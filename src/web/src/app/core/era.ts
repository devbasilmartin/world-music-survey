/** Words in the database's era codes that plain title-casing gets wrong. */
const WORDS: Record<string, string> = {
  CPOP: 'C-Pop',
  JPOP: 'J-Pop',
  KPOP: 'K-Pop',
  GS: 'Group Sounds',
  NEWMUSIC: 'New Music',
  CITYPOP: 'City Pop',
  PALMWINE: 'Palm-Wine',
  LATE20C: 'Late 20th-Century',
  PANARAB: 'Pan-Arab',
  GUITARPOP: 'Guitar Pop',
  AFROFUNK: 'Afro-Funk',
  WORLDMUSIC: 'World Music',
  MIDCENTURY: 'Mid-Century',
  PT1: 'Part 1',
  PT2: 'Part 2',
  '50S70S': '1950s–70s',
  '80S': '1980s',
};

/** Codes that don't read well word by word. */
const WHOLE: Record<string, string> = {
  survey_PART1: 'Survey, Part 1',
  EARLY_expanded: 'Early Era',
  MINSTRELSY_restored: 'Minstrelsy',
  '1890-1960_DEEP': 'The Deep Middle',
  MEDIEVAL_RENAISSANCE: 'Medieval & Renaissance',
  MODERNISM_POP: 'Modernism & Pop',
  POSTWAR_ARTMUSIC: 'Postwar Art Music',
  POP_ROCK_50s70s: 'Pop & Rock, 1950s–70s',
  POP_80s_NOW: 'Pop, 1980s to Now',
};

/** "RECORDING_GOLDEN_AGE" → "Recording Golden Age". */
export function eraName(code: string): string {
  if (WHOLE[code]) return WHOLE[code];
  const decade = /^(\d{4}s)_DEEP$/.exec(code);
  if (decade) return `The ${decade[1]}`;
  return code
    .split('_')
    .map((w) => WORDS[w.toUpperCase()] ?? w.charAt(0).toUpperCase() + w.slice(1).toLowerCase())
    .join(' ');
}

export interface Years {
  startYear: number | null;
  endYear: number | null;
}

/** Empty when the installment has no dates yet. */
export function yearLabel({ startYear, endYear }: Years): string {
  if (startYear !== null) return `${startYear}–${endYear ?? 'present'}`;
  return endYear !== null ? `before ${endYear}` : '';
}
