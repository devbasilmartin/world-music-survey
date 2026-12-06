import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { EMPTY, Observable, expand, map, reduce } from 'rxjs';
import { API_BASE_URL } from './api-base-url';
import { Paged, RegionDetail, RegionSummary, Track } from './models';

/** The API's largest allowed page. */
export const MAX_PAGE_SIZE = 200;

@Injectable({ providedIn: 'root' })
export class SurveyApi {
  private readonly http = inject(HttpClient);
  private readonly base = `${inject(API_BASE_URL)}/api`;

  regions(): Observable<RegionSummary[]> {
    return this.http.get<RegionSummary[]>(`${this.base}/regions`);
  }

  region(stem: string): Observable<RegionDetail> {
    return this.http.get<RegionDetail>(`${this.base}/regions/${encodeURIComponent(stem)}`);
  }

  playlist(stem: string): Observable<string> {
    return this.http.get(`${this.base}/regions/${encodeURIComponent(stem)}/playlist`, {
      responseType: 'text',
    });
  }

  search(q: string, page: number, pageSize = 50): Observable<Paged<Track>> {
    const params = new HttpParams({ fromObject: { q, page, pageSize } });
    return this.http.get<Paged<Track>>(`${this.base}/search`, { params });
  }

  /** Every track of one installment, following the API's paging. */
  installmentTracks(installmentId: number): Observable<Track[]> {
    const fetch = (page: number) =>
      this.http.get<Paged<Track>>(`${this.base}/tracks`, {
        params: new HttpParams({ fromObject: { installmentId, page, pageSize: MAX_PAGE_SIZE } }),
      });
    return fetch(1).pipe(
      expand((p) => (p.page * p.pageSize < p.totalCount ? fetch(p.page + 1) : EMPTY)),
      map((p) => p.items),
      reduce((all, items) => all.concat(items), [] as Track[]),
    );
  }
}
