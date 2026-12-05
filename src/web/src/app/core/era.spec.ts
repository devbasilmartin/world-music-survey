import { eraName, yearLabel } from './era';

describe('eraName', () => {
  it.each([
    ['BAROQUE', 'Baroque'],
    ['RECORDING_GOLDEN_AGE', 'Recording Golden Age'],
    ['ROMANTIC_pt1', 'Romantic Part 1'],
    ['1960s_DEEP', 'The 1960s'],
    ['1890-1960_DEEP', 'The Deep Middle'],
    ['KPOP_BIRTH_HALLYU', 'K-Pop Birth Hallyu'],
    ['survey_PART1', 'Survey, Part 1'],
    ['POP_80s_NOW', 'Pop, 1980s to Now'],
  ])('turns %s into %s', (code, name) => expect(eraName(code)).toBe(name));
});

describe('yearLabel', () => {
  it.each([
    [1600, 1750, '1600–1750'],
    [1980, null, '1980–present'],
    [null, 1890, 'before 1890'],
    [null, null, ''],
  ])('labels %s to %s', (startYear, endYear, label) =>
    expect(yearLabel({ startYear, endYear })).toBe(label),
  );
});
