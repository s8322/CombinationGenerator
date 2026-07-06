import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CombinationResponse,
  PagedCombinationsResponse,
  ReturnFromAllRequest,
  StartRequest,
  StartResponse,
} from '../models/combination.models';

@Injectable({ providedIn: 'root' })
export class CombinationApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiBaseUrl}/api/combinations`;

  start(n: number): Observable<StartResponse> {
    const body: StartRequest = { n };
    return this.http.post<StartResponse>(`${this.baseUrl}/start`, body);
  }

  next(): Observable<CombinationResponse> {
    return this.http.get<CombinationResponse>(`${this.baseUrl}/next`);
  }

  getAll(page: string, pageSize = environment.defaultPageSize): Observable<PagedCombinationsResponse> {
    return this.http.get<PagedCombinationsResponse>(`${this.baseUrl}/all`, {
      params: { page, pageSize: pageSize.toString() },
    });
  }

  returnFromAll(lastDisplayedIndex: string): Observable<CombinationResponse> {
    const body: ReturnFromAllRequest = { lastDisplayedIndex };
    return this.http.post<CombinationResponse>(`${this.baseUrl}/return-from-all`, body);
  }

  reset(): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/reset`, null);
  }
}
