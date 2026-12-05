// Shared set-up for specs: the real SurveyApi over Angular's fake HTTP backend.
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Provider, EnvironmentProviders } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../core/api-base-url';
import { Installment, Track } from '../core/models';

export const API = 'http://api.test/api';

export function configure(...extra: (Provider | EnvironmentProviders)[]): HttpTestingController {
  TestBed.configureTestingModule({
    providers: [
      provideRouter([]),
      provideHttpClient(),
      provideHttpClientTesting(),
      { provide: API_BASE_URL, useValue: 'http://api.test' },
      ...extra,
    ],
  });
  return TestBed.inject(HttpTestingController);
}

export function installment(over: Partial<Installment> = {}): Installment {
  return {
    id: 1,
    number: 1,
    era: 'BAROQUE',
    startYear: 1600,
    endYear: 1750,
    sections: [{ id: 10, title: 'Opera', intro: 'Florence.', sortOrder: 1, trackCount: 1 }],
    ...over,
  };
}

export function track(over: Partial<Track> = {}): Track {
  return {
    id: 100,
    title: 'Toccata',
    artist: 'Claudio Monteverdi',
    isTraditional: false,
    regionStem: 'european_music',
    regionLabel: 'Europe',
    installmentId: 1,
    installmentNumber: 1,
    era: 'BAROQUE',
    sectionId: 10,
    sectionTitle: 'Opera',
    ...over,
  };
}
