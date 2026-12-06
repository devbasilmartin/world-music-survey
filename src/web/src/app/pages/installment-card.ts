import { Component, computed, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { eraName, yearLabel } from '../core/era';
import { Installment, Track } from '../core/models';
import { SurveyApi } from '../core/survey-api';
import { LoadError } from '../shared/load-error';
import { TrackList } from '../shared/track-list';

/** One installment and its sections. Tracks are fetched the first time they are asked for. */
@Component({
  selector: 'app-installment-card',
  imports: [LoadError, TrackList],
  template: `
    <article class="panel">
      <header>
        <p class="eyebrow">Installment {{ installment().number }} {{ years() }}</p>
        <h2>{{ name() }}</h2>
        <p class="muted">{{ installment().sections.length }} sections · {{ trackCount() }} tracks</p>
        <button type="button" [attr.aria-expanded]="open()" (click)="toggle()">
          {{ open() ? 'Hide tracks' : 'Show tracks' }}
        </button>
      </header>

      @if (open() && tracks.error()) {
        <app-load-error message="Could not load these tracks." (retry)="tracks.reload()" />
      } @else if (open() && !tracks.hasValue()) {
        <p class="notice" role="status">Loading tracks…</p>
      }

      @for (s of installment().sections; track s.id) {
        <section class="survey-section">
          <h3>{{ s.title }}</h3>
          @if (s.intro) {
            <p class="intro">{{ s.intro }}</p>
          }
          @if (open() && tracks.hasValue()) {
            <app-track-list [tracks]="bySection().get(s.id) ?? []" />
          }
        </section>
      }
    </article>
  `,
})
export class InstallmentCard {
  readonly installment = input.required<Installment>();

  private readonly api = inject(SurveyApi);
  protected readonly open = signal(false);
  private readonly requested = signal(false);

  protected readonly tracks = rxResource({
    params: () => (this.requested() ? this.installment().id : undefined),
    stream: ({ params }) => this.api.installmentTracks(params),
  });

  protected readonly name = computed(() => eraName(this.installment().era));
  protected readonly years = computed(() => {
    const label = yearLabel(this.installment());
    return label ? `· ${label}` : '';
  });
  protected readonly trackCount = computed(() =>
    this.installment().sections.reduce((sum, s) => sum + s.trackCount, 0),
  );
  protected readonly bySection = computed(() => {
    const groups = new Map<number, Track[]>();
    for (const t of this.tracks.hasValue() ? this.tracks.value() : []) {
      const list = groups.get(t.sectionId);
      if (list) list.push(t);
      else groups.set(t.sectionId, [t]);
    }
    return groups;
  });

  protected toggle(): void {
    this.open.update((v) => !v);
    this.requested.set(true);
  }
}
