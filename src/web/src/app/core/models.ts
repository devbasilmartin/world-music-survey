// Mirrors src/WorldMusicSurvey.Api/Dtos.cs.

export interface RegionSummary {
  stem: string;
  label: string;
  sortOrder: number;
  trackCount: number;
}

export interface Section {
  id: number;
  title: string;
  intro: string;
  sortOrder: number;
  trackCount: number;
}

export interface Installment {
  id: number;
  number: number;
  era: string;
  /** A start year alone means "up to the present". */
  startYear: number | null;
  /** An end year alone means "before that year". */
  endYear: number | null;
  sections: Section[];
}

export interface RegionDetail {
  stem: string;
  label: string;
  sortOrder: number;
  installments: Installment[];
}

export interface Track {
  id: number;
  title: string;
  artist: string;
  isTraditional: boolean;
  regionStem: string;
  regionLabel: string;
  installmentId: number;
  installmentNumber: number;
  era: string;
  sectionId: number;
  sectionTitle: string;
}

export interface Paged<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}
