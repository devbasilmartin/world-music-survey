import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { eraName } from '../core/era';
import { Track } from '../core/models';

@Component({
  selector: 'app-track-list',
  imports: [RouterLink],
  template: `
    <ul class="tracks">
      @for (t of tracks(); track t.id) {
        <li>
          <span class="title">{{ t.title }}</span>
          <span class="artist">{{ t.isTraditional || !t.artist ? 'Traditional' : t.artist }}</span>
          @if (showSource()) {
            <span class="source">
              <a [routerLink]="['/regions', t.regionStem]">{{ t.regionLabel }}</a>
              · {{ eraName(t.era) }} · {{ t.sectionTitle }}
            </span>
          }
        </li>
      }
    </ul>
  `,
})
export class TrackList {
  readonly tracks = input.required<readonly Track[]>();
  readonly showSource = input(false);
  protected readonly eraName = eraName;
}
