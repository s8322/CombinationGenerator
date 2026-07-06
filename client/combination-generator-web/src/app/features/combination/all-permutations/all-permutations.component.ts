import { Component, input, output } from '@angular/core';
import { PagedCombinationsResponse } from '../../../core/models/combination.models';
import { formatIntegerString } from '../../../core/utils/format-integer-string';
import { formatPermutationArray } from '../permutation-display';

@Component({
  selector: 'app-all-permutations',
  templateUrl: './all-permutations.component.html',
  styleUrl: './all-permutations.component.scss',
})
export class AllPermutationsComponent {
  readonly page = input<PagedCombinationsResponse | null>(null);
  readonly totalCount = input<string | null>(null);
  readonly loading = input(false);
  readonly returnClick = output<void>();

  readonly formatArray = formatPermutationArray;
  readonly formatInteger = formatIntegerString;

  onReturn(): void {
    this.returnClick.emit();
  }
}
