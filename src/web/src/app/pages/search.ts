import { DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, linkedSignal, numberAttribute } from '@angular/core';
import { rxResource, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { Subject, debounceTime } from 'rxjs';
import { SurveyApi } from '../core/survey-api';
import { LoadError } from '../shared/load-error';
import { TrackList } from '../shared/track-list';

export const MIN_SEARCH_LENGTH = 2;
export const SEARCH_DELAY_MS = 350;
const PAGE_SIZE = 50;

/** The search term and page live in the URL, so results can be bookmarked and shared. */
@Component({
  selector: 'app-search',
  imports: [DecimalPipe, RouterLink, LoadError, TrackList],
  template: `
    <h1>Search</h1>
    <form role="search" (submit)="submit($event)">
      <label class="field">
        <span>Title, artist, section or section introduction</span>
        <input
          type="search"
          maxlength="100"
          placeholder="Try “tango” or “throat singing”"
          [value]="text()"
          (input)="type($any($event.target).value)"
        />
      </label>
    </form>

    @if (!term()) {
      <p class="notice">Type at least {{ minLength }} characters.</p>
    } @else if (results.error()) {
      <app-load-error (retry)="results.reload()" />
    } @else if (results.hasValue()) {
      <p class="muted" role="status">
        {{ results.value().totalCount | number }} tracks match “{{ term() }}”.
      </p>
      <app-track-list [tracks]="results.value().items" [showSource]="true" />
      @if (pageCount() > 1) {
        <nav class="pager" aria-label="Result pages">
          @if (pageNumber() > 1) {
            <a
              class="button"
              routerLink="/search"
              [queryParams]="{ q: term(), page: pageNumber() - 1 }"
              >Previous</a
            >
          }
          <span>Page {{ pageNumber() }} of {{ pageCount() }}</span>
          @if (pageNumber() < pageCount()) {
            <a
              class="button"
              routerLink="/search"
              [queryParams]="{ q: term(), page: pageNumber() + 1 }"
              >Next</a
            >
          }
        </nav>
      }
    } @else {
      <p class="notice" role="status">Searching…</p>
    }
  `,
})
export class Search {
  /** Bound from the query string. */
  readonly q = input<string | undefined>('');
  readonly page = input(1, {
    transform: (v: unknown) => Math.max(1, Math.floor(numberAttribute(v, 1))),
  });

  private readonly api = inject(SurveyApi);
  private readonly router = inject(Router);
  private readonly typed = new Subject<string>();

  protected readonly minLength = MIN_SEARCH_LENGTH;
  protected readonly term = computed(() => {
    const q = (this.q() ?? '').trim();
    return q.length >= MIN_SEARCH_LENGTH ? q : '';
  });
  /** What the box shows: follows the URL, without trimming away a space mid-typing. */
  protected readonly text = linkedSignal<string, string>({
    source: () => this.q() ?? '',
    computation: (q, previous) => (previous && previous.value.trim() === q ? previous.value : q),
  });
  protected readonly pageNumber = computed(() => this.page());

  protected readonly results = rxResource({
    params: () => (this.term() ? { q: this.term(), page: this.pageNumber() } : undefined),
    stream: ({ params }) => this.api.search(params.q, params.page, PAGE_SIZE),
  });
  protected readonly pageCount = computed(() =>
    this.results.hasValue() ? Math.ceil(this.results.value().totalCount / PAGE_SIZE) : 0,
  );

  constructor() {
    this.typed
      .pipe(debounceTime(SEARCH_DELAY_MS), takeUntilDestroyed())
      .subscribe((value) => this.go(value));
  }

  protected type(value: string): void {
    this.text.set(value);
    this.typed.next(value);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    this.go(this.text());
  }

  private go(value: string): void {
    const q = value.trim();
    if (q === (this.q() ?? '').trim()) return;
    void this.router.navigate(['/search'], { queryParams: { q: q || null }, replaceUrl: true });
  }
}
