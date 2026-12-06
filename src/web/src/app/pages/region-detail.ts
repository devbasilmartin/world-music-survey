import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Title } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { tap } from 'rxjs';
import { SurveyApi } from '../core/survey-api';
import { EraTimeline } from '../shared/era-timeline';
import { LoadError } from '../shared/load-error';
import { InstallmentCard } from './installment-card';

@Component({
  selector: 'app-region-detail',
  imports: [RouterLink, EraTimeline, InstallmentCard, LoadError],
  template: `
    <a routerLink="/">← All regions</a>

    @if (notFound()) {
      <p class="notice error" role="alert">There is no region called “{{ stem() }}”.</p>
    } @else if (region.error()) {
      <app-load-error (retry)="region.reload()" />
    } @else if (region.hasValue()) {
      <div class="page-head">
        <h1>{{ region.value().label }}</h1>
        <a class="button" [routerLink]="['/playlist', stem()]">Export playlist</a>
      </div>

      <section class="panel flush" aria-labelledby="timeline-title">
        <h2 id="timeline-title">Era timeline</h2>
        <app-era-timeline [installments]="region.value().installments" />
      </section>

      @for (i of region.value().installments; track i.id) {
        <app-installment-card [id]="'installment-' + i.id" [installment]="i" />
      }
    } @else {
      <p class="notice" role="status">Loading region…</p>
    }
  `,
})
export class RegionDetail {
  /** Bound from the route. */
  readonly stem = input.required<string>();

  private readonly api = inject(SurveyApi);
  private readonly title = inject(Title);

  protected readonly region = rxResource({
    params: () => this.stem(),
    stream: ({ params }) =>
      this.api
        .region(params)
        .pipe(tap((r) => this.title.setTitle(`${r.label} · World Music Survey`))),
  });

  protected readonly notFound = computed(() => {
    const error: unknown = this.region.error();
    const cause = error instanceof HttpErrorResponse ? error : (error as Error | undefined)?.cause;
    return cause instanceof HttpErrorResponse && cause.status === 404;
  });
}
