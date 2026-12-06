import { TestBed } from '@angular/core/testing';
import { API, configure, installment, track } from '../testing/fake-api';
import { RegionDetail } from './region-detail';

function setup(stem: string) {
  const http = configure();
  const fixture = TestBed.createComponent(RegionDetail);
  fixture.componentRef.setInput('stem', stem);
  TestBed.tick();
  return { http, fixture, el: fixture.nativeElement as HTMLElement };
}

describe('RegionDetail', () => {
  it('shows the timeline and sections, and fetches tracks only when asked', async () => {
    const { http, fixture, el } = setup('european_music');
    http.expectOne(`${API}/regions/european_music`).flush({
      stem: 'european_music',
      label: 'Europe',
      sortOrder: 1,
      installments: [installment()],
    });
    await fixture.whenStable();

    expect(el.querySelector('h1')?.textContent).toBe('Europe');
    expect(el.querySelector('app-era-timeline')?.textContent).toContain('1600–1750');
    expect(el.querySelector('.survey-section h3')?.textContent).toBe('Opera');
    http.verify();

    el.querySelector<HTMLButtonElement>('app-installment-card button')!.click();
    TestBed.tick();
    http
      .expectOne((r) => r.url === `${API}/tracks`)
      .flush({ items: [track()], page: 1, pageSize: 200, totalCount: 1 });
    await fixture.whenStable();

    expect(el.querySelector('.survey-section .tracks')?.textContent).toContain('Toccata');
  });

  it('says so when the region does not exist', async () => {
    const { http, fixture, el } = setup('nowhere');
    http
      .expectOne(`${API}/regions/nowhere`)
      .flush('', { status: 404, statusText: 'Not Found' });
    await fixture.whenStable();

    expect(el.querySelector('[role=alert]')?.textContent).toContain('no region called “nowhere”');
  });
});
