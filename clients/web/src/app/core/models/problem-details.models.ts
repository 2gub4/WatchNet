export interface ProblemDetails {
  readonly type?: string;
  readonly title?: string;
  readonly status?: number;
  readonly detail?: string;
  readonly instance?: string;
  readonly errors?: Readonly<Record<string, readonly string[]>>;
}

export interface IdentityErrorDto {
  readonly code: string;
  readonly description: string;
}

export type ApiErrorKind =
  | 'network'
  | 'validation'
  | 'identity'
  | 'unauthorized'
  | 'email_unconfirmed'
  | 'not_found'
  | 'conflict'
  | 'locked'
  | 'rate_limited'
  | 'server'
  | 'unknown';

export interface ApiError {
  readonly status: number;
  readonly kind: ApiErrorKind;
  readonly message: string;
  readonly messages: readonly string[];
  readonly fieldErrors: Readonly<Record<string, readonly string[]>>;
  readonly identityCodes: readonly string[];
  readonly originalError: unknown;
}
