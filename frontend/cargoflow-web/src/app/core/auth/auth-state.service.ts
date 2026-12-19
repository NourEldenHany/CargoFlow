
import { Injectable, computed, inject, signal } from '@angular/core';
import { AuthResponse } from './models/auth-response';
import { AuthService } from './auth.service';
import { catchError, map, of, tap, Observable, finalize } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthStateService {
  private readonly authService = inject(AuthService);

  private readonly session = signal<AuthResponse | null>(null);

  readonly isAuthenticated = computed(
    () => this.session() !== null
  );

  getAccessToken(): string | null {
    return this.session()?.accessToken ?? null;
  }

  setSession(response: AuthResponse): void {
    this.session.set(response);
  }

  clearSession(): void {
    this.session.set(null);
  }

  initialize(): Observable<void> {
    return this.authService.refresh().pipe(
      tap(response => this.setSession(response)),
      map(() => undefined),
      catchError(() => of(undefined))
    );
  }

    logout(): Observable<void> {
        return this.authService.logout().pipe(
            finalize(() => this.clearSession())
        );
    }

}
