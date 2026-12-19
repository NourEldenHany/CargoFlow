
import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import { inject } from '@angular/core';

import {
  catchError,
  finalize,
  map,
  Observable,
  shareReplay,
  switchMap,
  throwError
} from 'rxjs';

import { AuthStateService } from '../auth/auth-state.service';
import { AuthService } from '../auth/auth.service';
import { AuthResponse } from '../auth/models/auth-response';

// Shared refresh request across concurrent HTTP requests.
let refreshRequest$: Observable<string> | null = null;

function refreshAccessToken(
  authService: AuthService,
  authState: AuthStateService
): Observable<string> {

  if (!refreshRequest$) {
    refreshRequest$ = authService.refresh().pipe(
      map((response: AuthResponse) => {
        authState.setSession(response);
        return response.accessToken;
      }),

      catchError(error => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          authState.clearSession();
        }

        return throwError(() => error);
      }),

      finalize(() => {
        refreshRequest$ = null;
      }),

      shareReplay({
        bufferSize: 1,
        refCount: false
      })
    );
  }

  return refreshRequest$;
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authState = inject(AuthStateService);
  const authService = inject(AuthService);

  const isAuthEndpoint = [
    '/api/auth/login',
    '/api/auth/refresh',
    '/api/auth/logout'
  ].some(endpoint => req.url.startsWith(endpoint));

  if (isAuthEndpoint) {
    return next(req);
  }

  const accessToken = authState.getAccessToken();

  if (!accessToken) {
    return next(req);
  }

  const authReq = req.clone({
    setHeaders: {
      Authorization: `Bearer ${accessToken}`
    }
  });

  return next(authReq).pipe(
    catchError(error => {
      if (
        !(error instanceof HttpErrorResponse) ||
        error.status !== 401
      ) {
        return throwError(() => error);
      }

      return refreshAccessToken(authService, authState).pipe(
        switchMap(newAccessToken => {
          const retryReq = req.clone({
            setHeaders: {
              Authorization: `Bearer ${newAccessToken}`
            }
          });

          return next(retryReq);
        })
      );
    })
  );
};
