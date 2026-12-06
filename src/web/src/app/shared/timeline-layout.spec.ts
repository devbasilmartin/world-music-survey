import { layoutTimeline } from './timeline-layout';

const years = (startYear: number | null, endYear: number | null) => ({ startYear, endYear });

describe('layoutTimeline', () => {
  it('places bars to scale', () => {
    const { dated } = layoutTimeline([years(1600, 1700), years(1700, 2000)], 2026);

    expect(dated.map((d) => [d.span.left, d.span.width])).toEqual([
      [0, 25],
      [25, 75],
    ]);
  });

  it('runs an ongoing bar to the current year', () => {
    const { dated } = layoutTimeline([years(1900, 1950), years(1950, null)], 2000);

    expect(dated[1].span).toEqual({ left: 50, width: 50, openStart: false, ongoing: true });
  });

  it('gives a "before X" bar room to the left of X', () => {
    const { dated } = layoutTimeline([years(null, 1800), years(1800, 1900)], 2026);

    expect(dated[0].span.openStart).toBe(true);
    expect(dated[0].span.left).toBe(0);
    expect(dated[0].span.width).toBeGreaterThan(0);
    expect(dated[1].span.left).toBe(dated[0].span.width);
  });

  it('keeps undated items off the axis', () => {
    const undated = years(null, null);

    const layout = layoutTimeline([undated, years(1900, 2000)], 2026);

    expect(layout.undated).toEqual([undated]);
    expect(layout.dated).toHaveLength(1);
  });

  it('has no axis when nothing is dated', () => {
    expect(layoutTimeline([years(null, null)], 2026).ticks).toEqual([]);
  });

  it('keeps the axis to a handful of round-numbered ticks', () => {
    const { ticks } = layoutTimeline([years(800, 1600), years(1980, null)], 2026);

    expect(ticks.length).toBeLessThanOrEqual(6);
    expect(ticks.every((t) => t.year % 250 === 0)).toBe(true);
  });
});
