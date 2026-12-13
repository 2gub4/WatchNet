import {
  HttpContextToken,
  HttpErrorResponse,
  HttpInterceptorFn,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { toast } from 'ngx-sonner';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '@core/auth/auth.service';
import { environment } from '@env/environment';
import {
  ApiError,
  ApiErrorKind,
  IdentityErrorDto,
  ProblemDetails,
} from '@models';

export const SKIP_ERROR_TOAST = new HttpContextToken<boolean>(() => false);

const GENERIC_HTTP_TITLES = new Set([
  'Bad Request',
  'Unauthorized',
  'Forbidden',
  'Not Found',
  'Conflict',
  'One or more validation errors occurred.',
]);

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const isApiRequest = req.url.startsWith(environment.apiUrl);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) return throwError(() => error);

      const apiError = unpackDotNetError(error);
  
      if (isApiRequest && error.status === 401 &&
        !req.url.includes('/auth/login') &&
        !req.url.includes('/auth/refresh') &&
        authService.getJwtToken()
      ) {
        authService.logout();
      }

      if (!req.context.get(SKIP_ERROR_TOAST)) {
        toast.error(apiError.message);
      }

      return throwError(() => apiError);
    }),
  );
};

export function unpackDotNetError(error: HttpErrorResponse): ApiError {
  const payload = parseRawPayload(error.error);
  const status = error.status;

  if (isIdentityErrorArray(payload)) {
    const messages = payload
      .map((item) => item.description?.trim())
      .filter((msg): msg is string => Boolean(msg));
    const identityCodes = payload
      .map((item) => item.code?.trim())
      .filter((code): code is string => Boolean(code));

    return {
      status,
      kind: 'identity',
      message: messages[0] ?? getFallbackMessageForStatus(status),
      messages,
      fieldErrors: {},
      identityCodes,
      originalError: error,
    };
  }

  if (isProblemDetails(payload)) {
    const fieldErrors = normalizeFieldErrors(payload.errors);
    const validationMessages = Object.values(fieldErrors).flat();

    const specificDetail = payload.detail?.trim();
    const specificTitle =
      payload.title && !GENERIC_HTTP_TITLES.has(payload.title.trim())
        ? payload.title.trim()
        : undefined;

    if (validationMessages.length > 0) {
      return {
        status,
        kind: 'validation',
        message: specificDetail ?? validationMessages[0],
        messages: validationMessages,
        fieldErrors,
        identityCodes: [],
        originalError: error,
      };
    }

    const problemMessage =
      specificDetail ?? specificTitle ?? getFallbackMessageForStatus(status);

    return {
      status,
      kind: mapStatusToKind(status),
      message: problemMessage,
      messages: [problemMessage],
      fieldErrors: {},
      identityCodes: [],
      originalError: error,
    };
  }

  if (typeof payload === 'string' && payload.trim().length > 0) {
    const cleanText = stripWrappingQuotes(payload.trim());
    return {
      status,
      kind: mapStatusToKind(status),
      message: cleanText,
      messages: [cleanText],
      fieldErrors: {},
      identityCodes: [],
      originalError: error,
    };
  }

  const fallbackMessage = getFallbackMessageForStatus(status);
  return {
    status,
    kind: mapStatusToKind(status),
    message: fallbackMessage,
    messages: [fallbackMessage],
    fieldErrors: {},
    identityCodes: [],
    originalError: error,
  };
}

function parseRawPayload(raw: unknown): unknown {
  if (typeof raw !== 'string') {
    return raw;
  }

  const trimmed = raw.trim();
  if (
    (trimmed.startsWith('{') && trimmed.endsWith('}')) ||
    (trimmed.startsWith('[') && trimmed.endsWith(']'))
  ) {
    try {
      return JSON.parse(trimmed);
    } catch {
      return trimmed;
    }
  }

  return trimmed;
}

function stripWrappingQuotes(text: string): string {
  if (text.length >= 2 && text.startsWith('"') && text.endsWith('"')) {
    return text.slice(1, -1);
  }
  return text;
}

function isIdentityErrorArray(value: unknown): value is readonly IdentityErrorDto[] {
  return (
    Array.isArray(value) &&
    value.length > 0 &&
    value.every(
      (item) =>
        typeof item === 'object' &&
        item !== null &&
        ('description' in item || 'code' in item),
    )
  );
}

function isProblemDetails(value: unknown): value is ProblemDetails {
  return (
    typeof value === 'object' &&
    value !== null &&
    !Array.isArray(value) &&
    ('title' in value || 'detail' in value || 'errors' in value || 'status' in value)
  );
}

function normalizeFieldErrors(
  errors: ProblemDetails['errors'],
): Record<string, readonly string[]> {
  if (!errors || typeof errors !== 'object') {
    return {};
  }

  const normalized: Record<string, readonly string[]> = {};
  for (const [field, messages] of Object.entries(errors)) {
    if (Array.isArray(messages) && messages.length > 0) {
      normalized[field] = messages.filter(
        (m): m is string => typeof m === 'string' && m.trim().length > 0,
      );
    }
  }
  return normalized;
}

function mapStatusToKind(status: number): ApiErrorKind {
  if (status === 0) return 'network';
  if (status === 400) return 'validation';
  if (status === 401) return 'unauthorized';
  if (status === 403) return 'email_unconfirmed';
  if (status === 404) return 'not_found';
  if (status === 409) return 'conflict';
  if (status === 423) return 'locked';
  if (status === 429) return 'rate_limited';
  if (status >= 500) return 'server';
  return 'unknown';
}

function getFallbackMessageForStatus(status: number): string {
  switch (status) {
    case 0:
      return 'Brak połączenia z serwerem WatchNet. Sprawdź, czy backend jest uruchomiony.';
    case 400:
      return 'Przesłane dane są nieprawidłowe.';
    case 401:
      return 'Brak autoryzacji lub sesja wygasła. Zaloguj się ponownie.';
    case 403:
      return 'Ta akcja wymaga potwierdzonego adresu e-mail.';
    case 404:
      return 'Nie znaleziono żądanego zasobu.';
    case 409:
      return 'Operacja koliduje z aktualnym stanem danych.';
    case 423:
      return 'Konto zostało tymczasowo zablokowane po zbyt wielu nieudanych próbach logowania.';
    case 429:
      return 'Zbyt wiele zapytań w krótkim czasie. Odczekaj chwilę i spróbuj ponownie.';
    default:
      return status >= 500
        ? 'Wystąpił wewnętrzny błąd serwera. Spróbuj ponownie za chwilę.'
        : 'Wystąpił nieoczekiwany błąd podczas komunikacji z API.';
  }
}
