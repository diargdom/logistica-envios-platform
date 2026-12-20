import { HttpClient } from '@angular/common/http';
import { DestroyRef, inject, signal, type Signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, forkJoin, type Subscription } from 'rxjs';
import type {
  HttpErrorCallback,
  HttpGetMultipleRequest,
  HttpHookBaseOptions,
  HttpMultipleSuccessCallback,
} from '../http-hook.types';
import { crearMetaRespuesta, resolverErrorHttp } from '../http-response.handler';

export interface UseGetMultipleHook {
  getMultiple: <T extends readonly unknown[]>(
    requests: readonly HttpGetMultipleRequest[],
    onSuccess?: HttpMultipleSuccessCallback<T>,
    onError?: HttpErrorCallback,
    options?: HttpHookBaseOptions,
  ) => void;
  getting: Signal<boolean>;
}

/**
 * Hook funcional para ejecutar múltiples peticiones GET en paralelo (ej. ciudades + tarifas).
 */
export function useGetMultiple(): UseGetMultipleHook {
  const http = inject(HttpClient);
  const destroyRef = inject(DestroyRef);
  const getting = signal(false);

  let activeRequests = 0;
  let lastSubscription: Subscription | null = null;

  const getMultiple = <T extends readonly unknown[]>(
    requests: readonly HttpGetMultipleRequest[],
    onSuccess?: HttpMultipleSuccessCallback<T>,
    onError?: HttpErrorCallback,
    options: HttpHookBaseOptions = {},
  ): void => {
    const { headers, withCredentials = false, cancelPrevious = false } = options;

    if (cancelPrevious && lastSubscription) {
      lastSubscription.unsubscribe();
      lastSubscription = null;
    }

    activeRequests += 1;
    getting.set(true);

    const observables = requests.map((req) => {
      if (typeof req === 'string') {
        return http.get(req, { headers, withCredentials, observe: 'response' });
      }
      return http.get(req.url, {
        params: req.params,
        headers: req.headers ?? headers,
        withCredentials: req.withCredentials ?? withCredentials,
        observe: 'response',
      });
    });

    const subscription = forkJoin(observables)
      .pipe(
        takeUntilDestroyed(destroyRef),
        finalize(() => {
          activeRequests = Math.max(0, activeRequests - 1);
          if (activeRequests === 0) {
            getting.set(false);
          }
          if (lastSubscription === subscription) {
            lastSubscription = null;
          }
        }),
      )
      .subscribe({
        next: (responses) => {
          const data = responses.map((r) => r.body) as unknown as T;
          const metas = responses.map((r) => crearMetaRespuesta(r.status, r.body));
          onSuccess?.(data, metas);
        },
        error: (error) => resolverErrorHttp(error, onError),
      });

    lastSubscription = subscription;
  };

  return {
    getMultiple,
    getting: getting.asReadonly(),
  };
}
