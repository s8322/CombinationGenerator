import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { CombinationStateService } from '../services/combination-state.service';

export const sessionIdInterceptor: HttpInterceptorFn = (req, next) => {
  if (req.url.endsWith('/api/combinations/start')) {
    return next(req);
  }

  const state = inject(CombinationStateService);
  const sessionId = state.getSessionId();

  if (!sessionId) {
    return next(req);
  }

  return next(
    req.clone({
      setHeaders: { 'X-Session-Id': sessionId },
    }),
  );
};
