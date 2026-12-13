import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthModalService } from './auth-modal.service';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AuthService);
  const authModal = inject(AuthModalService);
  const router = inject(Router);

  if (authService.isAuthenticated()) return true;

  authModal.open('login', state.url);
  return router.navigated ? false : router.createUrlTree(['/movies']);
};
