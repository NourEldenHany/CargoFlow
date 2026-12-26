
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthStateService } from '../auth-state.service';

// Protect routes that require authentication.
export const authGuard: CanActivateFn = () => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  if (authState.isAuthenticated()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};

// Prevent authenticated users from accessing guest-only routes.
export const guestGuard: CanActivateFn = () => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  if (!authState.isAuthenticated()) {
    return true;
  }
  if(authState.isPlatformAdmin()){
    return router.createUrlTree(['/platform']);
  }
  return router.createUrlTree(['/']);
};

export const platformAdminGuard: CanActivateFn = () => {
  const authState = inject(AuthStateService);
  const router = inject(Router);

  if (!authState.isAuthenticated()) {
    return router.createUrlTree(['/login']);
  }

  if (authState.isPlatformAdmin()) {
    return true;
  }

  return router.createUrlTree(['/not-found']);
};