import { TestBed } from '@angular/core/testing';
import { configure, installment } from '../testing/fake-api';
import { EraTimeline } from './era-timeline';

describe('EraTimeline', () => {
  it('draws dated installments and lists the rest apart', async () => {
    configure();
    const fixture = TestBed.createComponent(EraTimeline);
    fixture.componentRef.setInput('installments', [
      installment(),
      installment({ id: 2, era: 'POLYNESIA', startYear: null, endYear: null }),
    ]);
    await fixture.whenStable();
    const el = fixture.nativeElement as HTMLElement;

    expect(el.querySelectorAll('.bar')).toHaveLength(1);
    expect(el.querySelector('.rows')?.textContent).toContain('1600–1750');
    expect(el.querySelector('.undated')?.textContent).toContain('Polynesia');
    expect(el.querySelector('.rows a')?.getAttribute('href')).toContain('#installment-1');
  });
});
