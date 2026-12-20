import { HttpClient, HttpHeaders } from '@angular/common/http';
import { DestroyRef, inject, signal, type Signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, type Subscription } from 'rxjs';
import type {
  HttpErrorCallback,
  HttpHeadersInput,
  HttpMutationHookOptions,
  HttpMutationMethod,
  HttpSuccessCallback,
} from '../http-hook.types';
import { resolverErrorHttp, resolverRespuestaHttp } from '../http-response.handler';

export interface UseHttpMutationHook {
  sendRequest: <T = unknown>(
    url: string,
    method: HttpMutationMethod,
    onSuccess?: HttpSuccessCallback<T>,
    onError?: HttpErrorCallback,
    body?: unknown,
    options?: HttpMutationHookOptions,
  ) => void;
  sending: Signal<boolean>;
}

function prepararHeaders(
  headers: HttpHeadersInput | undefined,
  body: unknown,
): HttpHeadersInput | undefined {
  if (!(body instanceof FormData) || !headers) {
    return headers;
  }

  if (headers instanceof HttpHeaders) {
    return headers.delete('Content-Type');
  }

  const sinContentType: Record<string, string | string[]> = {};
  for (const [key, value] of Object.entries(headers)) {
    if (key.toLowerCase() !== 'content-type') {
      sinContentType[key] = value;
    }
  }
  return sinContentType;
}

/**
 * Hook funcional de Angular 22 para centralizar mutaciones POST, PUT, PATCH y DELETE.
 */
export function useHttpMutation(): UseHttpMutationHook {
  const http = inject(HttpClient);
  const destroyRef = inject(DestroyRef);
  const sending = signal(false);

  let activeRequests = 0;
  let lastSubscription: Subscription | null = null;

  const sendRequest = <T = unknown>(
    url: string,
    method: HttpMutationMethod,
    onSuccess?: HttpSuccessCallback<T>,
    onError?: HttpErrorCallback,
    body?: unknown,
    options: HttpMutationHookOptions = {},
  ): void => {
    const { params, headers, withCredentials = false, cancelPrevious = false } = options;

    if (cancelPrevious && lastSubscription) {
      lastSubscription.unsubscribe();
      lastSubscription = null;
    }

    activeRequests += 1;
    sending.set(true);

    const requestHeaders = prepararHeaders(headers, body);

    const subscription = http
      .request<T>(method, url, {
        body,
        params,
        headers: requestHeaders,
        withCredentials,
        observe: 'response',
      })
      .pipe(
        takeUntilDestroyed(destroyRef),
        finalize(() => {
          activeRequests = Math.max(0, activeRequests - 1);
          if (activeRequests === 0) {
            sending.set(false);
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
    sendRequest,
    sending: sending.asReadonly(),
  };
}
