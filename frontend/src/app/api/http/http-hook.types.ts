import type { HttpHeaders, HttpParams } from '@angular/common/http';

export type HttpMutationMethod = 'POST' | 'PUT' | 'PATCH' | 'DELETE';

export type HttpParamsInput =
  | HttpParams
  | Record<
      string,
      string | number | boolean | ReadonlyArray<string | number | boolean>
    >;

export type HttpHeadersInput = HttpHeaders | Record<string, string | string[]>;

export interface HttpResponseMeta {
  statusCode: number;
  errorCode?: string;
  isEmpty: boolean;
}

export interface HttpNormalizedError {
  statusCode: number;
  errorCode?: string;
  title?: string;
  message: string;
  errors: Record<string, string[]> | null;
  raw: unknown;
}

export type HttpSuccessCallback<T> = (data: T, meta: HttpResponseMeta) => void;

export type HttpMultipleSuccessCallback<T extends readonly unknown[]> = (
  data: T,
  metas: HttpResponseMeta[],
) => void;

export type HttpErrorCallback = (error: HttpNormalizedError) => void;

export interface HttpHookBaseOptions {
  headers?: HttpHeadersInput;
  withCredentials?: boolean;
  cancelPrevious?: boolean;
}

export interface HttpGetHookOptions extends HttpHookBaseOptions {
  params?: HttpParamsInput;
}

export type HttpGetMultipleRequest =
  | string
  | {
      url: string;
      params?: HttpParamsInput;
      headers?: HttpHeadersInput;
      withCredentials?: boolean;
    };

export type HttpMutationHookOptions = HttpGetHookOptions;
