import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthState } from '../state/auth.state';
import { NotificacionState } from '../state/notificacion.state';
import { normalizarErrorProblemDetails } from './http/http-response.handler';

/**
 * Interceptor HTTP funcional:
 * 1. Adjunta automáticamente el header 'Authorization: Bearer <token>' en cada petición saliente.
 * 2. Gestiona automáticamente sesiones expiradas (HTTP 401) limpiando estado y redirigiendo a /login.
 * 3. Publica errores globales controlados (RFC 7807 ProblemDetails) en NotificacionState.
 */
export const authHttpInterceptor: HttpInterceptorFn = (req, next) => {
  const authState = inject(AuthState);
  const notificacionState = inject(NotificacionState);
  const router = inject(Router);

  const token = authState.token();
  const esLogin = req.url.toLowerCase().includes('/auth/login');

  const reqConAuth =
    token && !esLogin && !req.headers.has('Authorization')
      ? req.clone({
          setHeaders: {
            Authorization: `Bearer ${token}`,
          },
        })
      : req;

  return next(reqConAuth).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        const normalizado = normalizarErrorProblemDetails(error.status, error.error, error);

        if (error.status === 401 && !esLogin) {
          authState.cerrarSesion();
          notificacionState.mostrarError(
            'Sesión expirada',
            'Su sesión ha caducado o el token JWT no es válido. Inicie sesión nuevamente.',
          );
          void router.navigate(['/login']);
        } else if (error.status === 0 || error.status >= 500) {
          notificacionState.mostrarError(
            normalizado.title ?? 'Error del servidor',
            normalizado.message,
          );
        } else if (error.status === 422) {
          notificacionState.mostrarError(
            normalizado.title ?? 'Regla de negocio incumplida',
            normalizado.message,
          );
        }
      }

      return throwError(() => error);
    }),
  );
};
