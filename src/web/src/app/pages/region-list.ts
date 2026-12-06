import { DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { SurveyApi } from '../core/survey-api';
import { LoadError } from '../shared/load-error';

@Component({
  selector: 'app-region-list',
  imports: [DecimalPipe, RouterLink, LoadError],
  template: `
    <section class="hero">
      <h1>A survey of the world's music</h1>
      <p>Region by region and era by era, with every listening list ready to export.</p>
      @if (regions.hasValue()) {
        <p class="stats">
          <strong>{{ regions.value().length }}</strong> regions ·
          <strong>{{ totalTracks() | number }}</strong> tracks
        </p>
      }
    </section>

    @if (regions.error()) {
      <app-load-error (retry)="regions.reload()" />
    } @else if (regions.hasValue()) {
      <label class="field">
        <span>Filter regions</span>
        <input type="search" [value]="filter()" (input)="filter.set($any($event.target).value)" />
      </label>
      <ul class="cards">
        @for (r of visible(); track r.stem) {
          <li>
            <a class="card" [routerLink]="['/regions', r.stem]">
              <h2>{{ r.label }}</h2>
              <p>{{ r.trackCount | number }} tracks</p>
            </a>
          </li>
        } @empty {
          <li class="notice">No region matches “{{ filter() }}”.</li>
        }
      </ul>
    } @else {
      <p class="notice" role="status">Loading regions…</p>
    }
  `,
})
export class RegionList {
  private readonly api = inject(SurveyApi);
  protected readonly regions = rxResource({ stream: () => this.api.regions() });
  protected readonly filter = signal('');
  private readonly all = computed(() => (this.regions.hasValue() ? this.regions.value() : []));
  protected readonly visible = computed(() => {
    const term = this.filter().trim().toLowerCase();
    return this.all().filter((r) => r.label.toLowerCase().includes(term));
  });
  protected readonly totalTracks = computed(() =>
    this.all().reduce((sum, r) => sum + r.trackCount, 0),
  );
}
