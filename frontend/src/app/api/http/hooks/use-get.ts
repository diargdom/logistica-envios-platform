import { HttpClient } from '@angular/common/http';
import { DestroyRef, inject, signal, type Signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, type Subscription } from 'rxjs';
import type {
  HttpErrorCallback,
  HttpGetHookOptions,
  HttpSuccessCallback,
} from '../http-hook.types';
import { resolverErrorHttp, resolverRespuestaHttp } from '../http-response.handler';

export interface UseGetHook {
  getInfo: <T = unknown>(
    url: string,
    onSuccess?: HttpSuccessCallback<T>,
    onError?: HttpErrorCallback,
    options?: HttpGetHookOptions,
  ) => void;
  getting: Signal<boolean>;
}

/**
 * Hook funcional de Angular 22 para centralizar peticiones GET con estado reactivo via Signals.
 */
export function useGet(): UseGetHook {
  const http = inject(HttpClient);
  const destroyRef = inject(DestroyRef);
  const getting = signal(false);

  let activeRequests = 0;
  let lastSubscription: Subscription | null = null;

  const getInfo = <T = unknown>(
    url: string,
    onSuccess?: HttpSuccessCallback<T>,
    onError?: HttpErrorCallback,
    options: HttpGetHookOptions = {},
  ): void => {
    const { params, headers, withCredentials = false, cancelPrevious = false } = options;

    if (cancelPrevious && lastSubscription) {
      lastSubscription.unsubscribe();
      lastSubscription = null;
    }

    activeRequests += 1;
    getting.set(true);

    const subscription = http
      .get<T>(url, {
        params,
        headers,
        withCredentials,
        observe: 'response',
      })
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
        next: (response) => resolverRespuestaHttp(response, onSuccess, onError),
        error: (error) => resolverErrorHttp(error, onError),
      });

    lastSubscription = subscription;
  };

  return {
    getInfo,
    getting: getting.asReadonly(),
  };
}
