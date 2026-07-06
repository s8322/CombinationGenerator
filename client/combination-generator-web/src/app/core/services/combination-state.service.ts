import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CombinationResponse,
  PagedCombinationsResponse,
  ProblemDetails,
  Screen,
} from '../models/combination.models';
import { CombinationApiService } from './combination-api.service';

@Injectable({ providedIn: 'root' })
export class CombinationStateService {
  private static readonly SESSION_KEY = 'combinationSessionId';

  private readonly api = inject(CombinationApiService);

  readonly screen = signal<Screen>('start');
  readonly totalCount = signal<string | null>(null);
  readonly currentCombination = signal<CombinationResponse | null>(null);
  readonly hasNext = signal(true);
  readonly latestAllPage = signal<PagedCombinationsResponse | null>(null);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  private readonly sessionId = signal<string | null>(this.readSessionFromStorage());

  getSessionId(): string | null {
    return this.sessionId() ?? this.readSessionFromStorage();
  }

  async start(n: number): Promise<void> {
    await this.run(async () => {
      const response = await firstValueFrom(this.api.start(n));
      this.writeSessionToStorage(response.sessionId);
      this.totalCount.set(response.totalCount);
      this.currentCombination.set(null);
      this.hasNext.set(BigInt(response.totalCount) > BigInt(0));
      this.latestAllPage.set(null);
      this.screen.set('main');
    });
  }

  async next(): Promise<void> {
    await this.run(async () => {
      const response = await firstValueFrom(this.api.next());
      this.currentCombination.set(response);
      this.hasNext.set(response.hasNext);
    });
  }

  async openAll(): Promise<void> {
    await this.loadAllPage('1');
  }

  async loadAllPage(page: string): Promise<void> {
    await this.run(async () => {
      const response = await firstValueFrom(
        this.api.getAll(page, environment.defaultPageSize),
      );
      this.latestAllPage.set(response);
      this.screen.set('all');
    });
  }

  async returnFromAll(): Promise<void> {
    const latestPage = this.latestAllPage();
    if (!latestPage) {
      return;
    }

    await this.run(async () => {
      const response = await firstValueFrom(
        this.api.returnFromAll(latestPage.endIndex),
      );
      this.currentCombination.set(response);
      this.hasNext.set(response.hasNext);
      this.screen.set('main');
    });
  }

  async reset(): Promise<void> {
    const sessionId = this.getSessionId();
    this.loading.set(true);
    this.error.set(null);

    try {
      if (sessionId) {
        await firstValueFrom(this.api.reset());
      }
    } catch (err) {
      this.error.set(this.extractErrorMessage(err));
    } finally {
      this.clearSessionFromStorage();
      this.sessionId.set(null);
      this.screen.set('start');
      this.totalCount.set(null);
      this.currentCombination.set(null);
      this.hasNext.set(true);
      this.latestAllPage.set(null);
      this.loading.set(false);
    }
  }

  private async run(action: () => Promise<void>): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      await action();
    } catch (err) {
      if (err instanceof HttpErrorResponse && err.status === 409) {
        this.hasNext.set(false);
      }
      this.error.set(this.extractErrorMessage(err));
    } finally {
      this.loading.set(false);
    }
  }

  private extractErrorMessage(err: unknown): string {
    if (err instanceof HttpErrorResponse) {
      const problem = err.error as ProblemDetails | null;
      if (problem?.detail) {
        return problem.detail;
      }
      if (err.status === 0) {
        return 'שגיאת תקשורת — ודא שהשרת פעיל';
      }
      if (err.status === 404) {
        return 'הפעלה לא נמצאה';
      }
      return 'בקשה לא תקינה';
    }

    return 'אירעה שגיאה לא צפויה';
  }

  private readSessionFromStorage(): string | null {
    return sessionStorage.getItem(CombinationStateService.SESSION_KEY);
  }

  private writeSessionToStorage(sessionId: string): void {
    sessionStorage.setItem(CombinationStateService.SESSION_KEY, sessionId);
    this.sessionId.set(sessionId);
  }

  private clearSessionFromStorage(): void {
    sessionStorage.removeItem(CombinationStateService.SESSION_KEY);
  }
}
