import { Component, inject } from '@angular/core';
import { CombinationStateService } from '../../core/services/combination-state.service';
import { formatIntegerString } from '../../core/utils/format-integer-string';
import { AllPermutationsComponent } from './all-permutations/all-permutations.component';
import { CurrentPermutationComponent } from './current-permutation/current-permutation.component';
import { PaginationComponent } from './pagination/pagination.component';
import { StartFormComponent } from './start-form/start-form.component';

@Component({
  selector: 'app-combination-page',
  imports: [
    StartFormComponent,
    CurrentPermutationComponent,
    AllPermutationsComponent,
    PaginationComponent,
  ],
  templateUrl: './combination.page.html',
  styleUrl: './combination.page.scss',
})
export class CombinationPage {
  protected readonly state = inject(CombinationStateService);
  protected readonly formatInteger = formatIntegerString;

  onStart(n: number): void {
    void this.state.start(n);
  }

  onNext(): void {
    void this.state.next();
  }

  onOpenAll(): void {
    void this.state.openAll();
  }

  onReset(): void {
    void this.state.reset();
  }

  onReturnFromAll(): void {
    void this.state.returnFromAll();
  }

  onPageChange(page: string): void {
    void this.state.loadAllPage(page);
  }
}
