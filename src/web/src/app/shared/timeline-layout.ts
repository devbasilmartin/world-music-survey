import { Years } from '../core/era';

export interface Span {
  /** Percent from the left edge of the axis. */
  left: number;
  /** Percent of the axis. */
  width: number;
  /** "Before year X": the bar has no real left end. */
  openStart: boolean;
  ongoing: boolean;
}

export interface Tick {
  year: number;
  left: number;
}

export interface TimelineLayout<T> {
  ticks: Tick[];
  dated: { item: T; span: Span }[];
  undated: T[];
}

const STEPS = [10, 20, 25, 50, 100, 200, 250, 500, 1000];
const MAX_TICKS = 5;

/** Places dated items on one to-scale axis; items with no years are returned separately. */
export function layoutTimeline<T extends Years>(
  items: readonly T[],
  currentYear: number,
): TimelineLayout<T> {
  const isDated = (i: Years) => i.startYear !== null || i.endYear !== null;
  const dated = items.filter(isDated);
  const undated = items.filter((i) => !isDated(i));
  if (dated.length === 0) return { ticks: [], dated: [], undated };

  const starts = dated.flatMap((i) => (i.startYear !== null ? [i.startYear] : []));
  const ends = dated.map((i) => i.endYear ?? currentYear);
  const openEnds = dated.flatMap((i) => (i.startYear === null ? [i.endYear!] : []));

  let min = Math.min(...starts, ...ends);
  const max = Math.max(...ends, ...starts);
  // Leave room to the left of a "before X" bar that would otherwise have no length.
  if (openEnds.length > 0 && Math.min(...openEnds) <= min) {
    min -= Math.max(20, Math.round((max - min) * 0.15));
  }
  const total = Math.max(1, max - min);
  const percent = (year: number) => ((year - min) / total) * 100;

  const step = STEPS.find((s) => total / s <= MAX_TICKS) ?? STEPS[STEPS.length - 1];
  const ticks: Tick[] = [];
  for (let year = Math.ceil(min / step) * step; year <= max; year += step) {
    ticks.push({ year, left: percent(year) });
  }

  return {
    ticks,
    undated,
    dated: dated.map((item) => {
      const left = percent(item.startYear ?? min);
      return {
        item,
        span: {
          left,
          width: percent(item.endYear ?? currentYear) - left,
          openStart: item.startYear === null,
          ongoing: item.endYear === null,
        },
      };
    }),
  };
}
