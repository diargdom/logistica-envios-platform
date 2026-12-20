import { inject } from '@angular/core';
import { type CanActivateFn, Router } from '@angular/router';
import { AuthState } from '../state/auth.state';

export const authGuard: CanActivateFn = () => {
  const authState = inject(AuthState);
  const router = inject(Router);

  if (authState.estaAutenticado()) {
    return true;
  }

  authState.cerrarSesion();
  return router.createUrlTree(['/login']);
};

export const guestGuard: CanActivateFn = () => {
  const authState = inject(AuthState);
  const router = inject(Router);

  if (authState.estaAutenticado()) {
    return router.createUrlTree(['/envios']);
  }

  return true;
};
