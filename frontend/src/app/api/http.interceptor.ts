import { HttpErrorResponse, type HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthState } from '../state/auth.state';
import { CatalogosState } from '../state/catalogos.state';
import { NotificacionState } from '../state/notificacion.state';
import { normalizarErrorProblemDetails } from './http/http-response.handler';

const RETRASO_REDIRECCION_401_MS = 3000;

/**
 * Interceptor HTTP funcional:
 * 1. Adjunta automáticamente el header 'Authorization: Bearer <token>' en cada petición saliente.
 * 2. Gestiona sesiones expiradas (HTTP 401) matando sesión, mostrando modal con loader y redirigiendo al Login.
 * 3. Publica errores globales controlados (RFC 7807 ProblemDetails) en NotificacionState.
 */
export const authHttpInterceptor: HttpInterceptorFn = (req, next) => {
  const authState = inject(AuthState);
  const catalogosState = inject(CatalogosState);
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
          if (authState.iniciarCierrePorExpiracion()) {
            catalogosState.limpiar();
            notificacionState.limpiar();

            setTimeout(() => {
              void router.navigate(['/']).finally(() => {
                authState.finalizarCierrePorExpiracion();
              });
            }, RETRASO_REDIRECCION_401_MS);
          }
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
