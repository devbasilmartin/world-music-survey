import { TestBed } from '@angular/core/testing';
import { API, configure } from '../testing/fake-api';
import { RegionList } from './region-list';

const REGIONS = [
  { stem: 'european_music', label: 'Europe', sortOrder: 1, trackCount: 400 },
  { stem: 'latam_music', label: 'Latin America', sortOrder: 2, trackCount: 600 },
];

async function setup() {
  const http = configure();
  const fixture = TestBed.createComponent(RegionList);
  TestBed.tick();
  const el = fixture.nativeElement as HTMLElement;
  const cards = () => [...el.querySelectorAll('.card h2')].map((h) => h.textContent);
  return { http, fixture, el, cards };
}

describe('RegionList', () => {
  it('lists regions with totals and filters them by name', async () => {
    const { http, fixture, el, cards } = await setup();
    http.expectOne(`${API}/regions`).flush(REGIONS);
    await fixture.whenStable();

    expect(cards()).toEqual(['Europe', 'Latin America']);
    expect(el.querySelector('.stats')?.textContent).toContain('1,000');

    const input = el.querySelector('input')!;
    input.value = 'latin';
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    expect(cards()).toEqual(['Latin America']);
  });

  it('offers a retry when the API is unreachable', async () => {
    const { http, fixture, el } = await setup();
    http.expectOne(`${API}/regions`).error(new ProgressEvent('error'));
    await fixture.whenStable();

    el.querySelector<HTMLButtonElement>('app-load-error button')!.click();
    TestBed.tick();

    http.expectOne(`${API}/regions`);
  });
});
