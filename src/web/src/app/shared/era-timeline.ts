import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { eraName, yearLabel } from '../core/era';
import { Installment } from '../core/models';
import { layoutTimeline } from './timeline-layout';

@Component({
  selector: 'app-era-timeline',
  imports: [RouterLink],
  templateUrl: './era-timeline.html',
  styleUrl: './era-timeline.scss',
})
export class EraTimeline {
  readonly installments = input.required<readonly Installment[]>();
  readonly currentYear = input(new Date().getUTCFullYear());

  protected readonly layout = computed(() =>
    layoutTimeline(this.installments(), this.currentYear()),
  );
  protected readonly eraName = eraName;
  protected readonly yearLabel = yearLabel;
}
