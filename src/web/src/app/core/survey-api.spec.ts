import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { API, configure, track } from '../testing/fake-api';
import { SurveyApi } from './survey-api';

describe('SurveyApi', () => {
  it('reads regions and a single region from the configured base URL', () => {
    const http = configure();
    const api = TestBed.inject(SurveyApi);

    api.regions().subscribe();
    api.region('latam_music').subscribe();

    http.expectOne(`${API}/regions`);
    http.expectOne(`${API}/regions/latam_music`);
    http.verify();
  });

  it('asks for the playlist as plain text', async () => {
    const http = configure();
    const result = firstValueFrom(TestBed.inject(SurveyApi).playlist('latam_music'));

    const request = http.expectOne(`${API}/regions/latam_music/playlist`);
    expect(request.request.responseType).toBe('text');
    request.flush('Chan Chan - Compay Segundo\n');

    expect(await result).toBe('Chan Chan - Compay Segundo\n');
  });

  it('sends the search term and paging as encoded query parameters', () => {
    const http = configure();

    TestBed.inject(SurveyApi).search('rock & roll', 2).subscribe();

    const { params } = http.expectOne((r) => r.url === `${API}/search`).request;
    expect(params.get('q')).toBe('rock & roll');
    expect(params.get('page')).toBe('2');
    expect(params.get('pageSize')).toBe('50');
  });

  it('follows paging until it has every track of an installment', async () => {
    const http = configure();
    const result = firstValueFrom(TestBed.inject(SurveyApi).installmentTracks(7));
    const answer = (page: number, id: number) =>
      http
        .expectOne((r) => r.params.get('page') === `${page}`)
        .flush({ items: [track({ id })], page, pageSize: 200, totalCount: 201 });

    answer(1, 1);
    answer(2, 2);

    expect((await result).map((t) => t.id)).toEqual([1, 2]);
    http.verify();
  });
});
