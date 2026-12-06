import { DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, linkedSignal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { BrowserExport } from '../core/browser-export';
import { SurveyApi } from '../core/survey-api';
import { LoadError } from '../shared/load-error';

@Component({
  selector: 'app-playlist',
  imports: [DecimalPipe, LoadError],
  template: `
    <h1>Export a playlist</h1>
    <p class="muted">Plain “Title - Artist” lines, ready to paste into a playlist importer.</p>

    @if (regions.error()) {
      <app-load-error (retry)="regions.reload()" />
    } @else if (regions.hasValue()) {
      <label class="field">
        <span>Region</span>
        <select (change)="choose($any($event.target).value)">
          <option value="" [selected]="!stem()">Choose a region…</option>
          @for (r of regions.value(); track r.stem) {
            <option [value]="r.stem" [selected]="r.stem === stem()">{{ r.label }}</option>
          }
        </select>
      </label>
    }

    @if (stem()) {
      @if (playlist.error()) {
        <app-load-error message="Could not load that playlist." (retry)="playlist.reload()" />
      } @else if (playlist.hasValue()) {
        <div class="actions">
          <button type="button" class="primary" (click)="copy()">Copy to clipboard</button>
          <button type="button" (click)="download()">Download .txt</button>
          <span class="muted">{{ lineCount() | number }} tracks</span>
        </div>
        <p class="status" role="status">{{ status() }}</p>
        <textarea readonly rows="18" aria-label="Playlist text" [value]="text()"></textarea>
      } @else {
        <p class="notice" role="status">Loading playlist…</p>
      }
    }
  `,
})
export class Playlist {
  /** Bound from the route; absent on /playlist. */
  readonly stem = input<string>();

  private readonly api = inject(SurveyApi);
  private readonly router = inject(Router);
  private readonly browser = inject(BrowserExport);

  protected readonly regions = rxResource({ stream: () => this.api.regions() });
  protected readonly playlist = rxResource({
    params: () => this.stem() || undefined,
    stream: ({ params }) => this.api.playlist(params),
  });
  protected readonly text = computed(() =>
    this.playlist.hasValue() ? this.playlist.value() : '',
  );
  protected readonly lineCount = computed(() => this.text().split('\n').filter(Boolean).length);
  /** Feedback for the last action; cleared when the region changes. */
  protected readonly status = linkedSignal({ source: this.stem, computation: () => '' });

  protected choose(stem: string): void {
    void this.router.navigate(stem ? ['/playlist', stem] : ['/playlist']);
  }

  protected async copy(): Promise<void> {
    try {
      await this.browser.copy(this.text());
      this.status.set('Copied.');
    } catch {
      this.status.set('Copying was blocked. Select the text below and copy it, or download it.');
    }
  }

  protected download(): void {
    this.browser.download(`${this.stem()}-playlist.txt`, this.text());
    this.status.set('Download started.');
  }
}
