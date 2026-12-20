import { HttpErrorResponse, HttpResponse } from '@angular/common/http';
import type {
  HttpErrorCallback,
  HttpNormalizedError,
  HttpResponseMeta,
  HttpSuccessCallback,
} from './http-hook.types';

function esObjeto(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null;
}

export function crearMetaRespuesta(statusCode: number, body: unknown): HttpResponseMeta {
  const isEmpty =
    statusCode === 204 ||
    body === null ||
    body === undefined ||
    (Array.isArray(body) && body.length === 0);

  return {
    statusCode,
    isEmpty,
  };
}

export function normalizarErrorProblemDetails(
  statusCode: number,
  body: unknown,
  raw: unknown,
): HttpNormalizedError {
  if (statusCode === 0) {
    return {
      statusCode: 0,
      title: 'Sin conexión con el servidor',
      message:
        'No fue posible conectar con el servidor. Verifique que el backend esté en ejecución.',
      errors: null,
      raw,
    };
  }

  if (esObjeto(body)) {
    const title = typeof body['title'] === 'string' ? body['title'] : undefined;
    const detail =
      typeof body['detail'] === 'string'
        ? body['detail']
        : typeof body['message'] === 'string'
          ? body['message']
          : title ?? 'Error al comunicarse con el servidor.';
    const errorCode =
      typeof body['errorCode'] === 'string' ? body['errorCode'] : undefined;
    const errors = esObjeto(body['errors'])
      ? (body['errors'] as Record<string, string[]>)
      : null;

    return {
      statusCode,
      errorCode,
      title,
      message: detail,
      errors,
      raw,
    };
  }

  if (typeof body === 'string' && body.trim().length > 0) {
    return {
      statusCode,
      message: body.trim(),
      errors: null,
      raw,
    };
  }

  return {
    statusCode,
    message:
      statusCode === 0
        ? 'No fue posible conectar con el servidor. Verifique que el backend esté en ejecución.'
        : 'Error inesperado al procesar la solicitud.',
    errors: null,
    raw,
  };
}

export function resolverRespuestaHttp<T>(
  response: HttpResponse<T>,
  onSuccess?: HttpSuccessCallback<T>,
  onError?: HttpErrorCallback,
): void {
  const { status, body } = response;
  if (status >= 200 && status < 300) {
    onSuccess?.(body as T, crearMetaRespuesta(status, body));
    return;
  }

  onError?.(normalizarErrorProblemDetails(status, body, response));
}

export function resolverErrorHttp(err: unknown, onError?: HttpErrorCallback): void {
  if (err instanceof HttpErrorResponse) {
    onError?.(normalizarErrorProblemDetails(err.status, err.error, err));
    return;
  }

  onError?.({
    statusCode: 0,
    message:
      err instanceof Error
        ? err.message
        : 'Se produjo un error inesperado al realizar la solicitud.',
    errors: null,
    raw: err,
  });
}
