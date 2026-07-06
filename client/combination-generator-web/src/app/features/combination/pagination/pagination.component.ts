import { Component, computed, input, output } from '@angular/core';
import { formatIntegerString } from '../../../core/utils/format-integer-string';

@Component({
  selector: 'app-pagination',
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.scss',
})
export class PaginationComponent {
  readonly page = input('1');
  readonly totalPages = input('0');
  readonly hasNextPage = input(false);
  readonly hasPreviousPage = input(false);
  readonly loading = input(false);

  readonly pageChange = output<string>();

  readonly formatInteger = formatIntegerString;

  readonly pageNumbers = computed(() => {
    const current = BigInt(this.page());
    const total = BigInt(this.totalPages() || '0');
    if (total < 1n) {
      return [this.page()];
    }

    const windowSize = 2n;
    let start = current > windowSize ? current - windowSize : 1n;
    let end = current + windowSize;
    if (end > total) {
      end = total;
    }
    if (start > end) {
      start = end;
    }

    const pages: string[] = [];
    for (let i = start; i <= end; i++) {
      pages.push(i.toString());
    }

    return pages;
  });

  goTo(page: string): void {
    if (!this.loading()) {
      this.pageChange.emit(page);
    }
  }

  goToFirst(): void {
    this.goTo('1');
  }

  goToPrevious(): void {
    this.goTo((BigInt(this.page()) - 1n).toString());
  }

  goToNext(): void {
    this.goTo((BigInt(this.page()) + 1n).toString());
  }

  goToLast(): void {
    this.goTo(this.totalPages());
  }
}
