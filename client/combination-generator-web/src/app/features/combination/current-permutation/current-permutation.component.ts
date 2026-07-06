import { Component, input } from '@angular/core';
import { CombinationResponse } from '../../../core/models/combination.models';
import { formatIntegerString } from '../../../core/utils/format-integer-string';
import { formatPermutationArray } from '../permutation-display';

@Component({
  selector: 'app-current-permutation',
  templateUrl: './current-permutation.component.html',
  styleUrl: './current-permutation.component.scss',
})
export class CurrentPermutationComponent {
  readonly combination = input<CombinationResponse | null>(null);

  readonly formatArray = formatPermutationArray;
  readonly formatInteger = formatIntegerString;
}
