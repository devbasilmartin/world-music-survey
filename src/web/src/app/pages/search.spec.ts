import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { API, configure, track } from '../testing/fake-api';
import { SEARCH_DELAY_MS, Search } from './search';

function setup(q = '') {
  const http = configure();
  const fixture = TestBed.createComponent(Search);
  fixture.componentRef.setInput('q', q);
  TestBed.tick();
  const el = fixture.nativeElement as HTMLElement;
  const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
  const type = (value: string) => {
    const input = el.querySelector('input')!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  };
  return { http, fixture, el, navigate, type };
}

describe('Search', () => {
  afterEach(() => vi.useRealTimers());

  it('does not search for fewer than two characters', () => {
    const { http, el } = setup('a');

    expect(el.textContent).toContain('Type at least 2 characters.');
    http.verify();
  });

  it('shows the results for the term in the URL', async () => {
    const { http, fixture, el } = setup('toccata');
    http
      .expectOne((r) => r.url === `${API}/search` && r.params.get('q') === 'toccata')
      .flush({ items: [track()], page: 1, pageSize: 50, totalCount: 120 });
    await fixture.whenStable();

    expect(el.textContent).toContain('120 tracks match “toccata”.');
    expect(el.querySelector('.tracks')?.textContent).toContain('Claudio Monteverdi');
    expect(el.querySelector('.pager')?.textContent).toContain('Page 1 of 3');
  });

  it('puts the term in the URL once typing pauses', () => {
    vi.useFakeTimers();
    const { navigate, type } = setup();

    type('tan');
    vi.advanceTimersByTime(SEARCH_DELAY_MS - 1);
    type('tango ');
    vi.advanceTimersByTime(SEARCH_DELAY_MS);

    expect(navigate).toHaveBeenCalledTimes(1);
    expect(navigate).toHaveBeenCalledWith(['/search'], {
      queryParams: { q: 'tango' },
      replaceUrl: true,
    });
  });
});
