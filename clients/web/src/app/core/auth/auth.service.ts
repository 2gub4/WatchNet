import { HttpClient, HttpContext } from '@angular/common/http';
import { Service, computed, inject, signal } from '@angular/core';
import { Observable, tap, delay } from 'rxjs';
import { SKIP_ERROR_TOAST } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import {
  AccountCompletionRequest,
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  RegistrationRequest,
  ResetPasswordRequest,
} from '@models';
import { LocalStorageService } from '@shared/storage/local-storage.service';

export interface AuthTokensPayload {
  readonly tokenValue: string;
  readonly expirationTime: string;
}

export type JwtPayloadClaims = Readonly<Record<string, unknown>>;

const ACCESS_TOKEN_STORAGE_KEY = 'wn_access_token';
const ACCESS_EXPIRES_STORAGE_KEY = 'wn_access_expires_at';

@Service()
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storage = inject(LocalStorageService);

  readonly #accessToken = signal<string | null>(
    this.storage.getItem<string>(ACCESS_TOKEN_STORAGE_KEY),
  );

  readonly #accessTokenExpiresAt = signal<string | null>(
    this.storage.getItem<string>(ACCESS_EXPIRES_STORAGE_KEY),
  );

  readonly accessToken = this.#accessToken.asReadonly();

  readonly isAuthenticated = computed<boolean>(() => {
    const token = this.#accessToken();
    return token != null && !this.isJwtExpired();
  });

  readonly tokenClaims = computed<JwtPayloadClaims | null>(() => {
    const token = this.#accessToken();
    if (!token || !this.isAuthenticated()) {
      return null;
    }
    return decodeJwtPayload(token);
  });

  readonly userId = computed<string | null>(() => {
    const sub = this.tokenClaims()?.['sub'];
    return typeof sub === 'string' ? sub : null;
  });

  readonly username = computed<string | null>(() => {
    const nick = this.tokenClaims()?.['nickname'];
    return typeof nick === 'string' ? nick : null;
  });

  readonly roles = computed<readonly string[]>(() => {
    const claims = this.tokenClaims();
    if (!claims) return [];

    const rawRoles = claims['role'] ?? claims[environment.dotNetRoleClaim];
    if (Array.isArray(rawRoles)) {
      return rawRoles.filter((r): r is string => typeof r === 'string');
    }
    return typeof rawRoles === 'string' ? [rawRoles] : [];
  });

  private isJwtExpired(): boolean {
    const expirationTime = this.#accessTokenExpiresAt();
    if (!expirationTime) return true;
    return Date.parse(expirationTime) <= Date.now();
  }

  getJwtToken(): string | null {
    return this.#accessToken();
  }

  hasRole(role: string): boolean {
    return this.roles().includes(role);
  }

  login(payload: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, payload, {
        context: new HttpContext().set(SKIP_ERROR_TOAST, true),
      })
      .pipe(
        delay(300),
        tap((res) => this.setSession(res))
      );
  }

  register(payload: RegistrationRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${environment.apiUrl}/auth/register`, 
      payload, { 
        context: new HttpContext().set(SKIP_ERROR_TOAST, true) 
      }
    )
    .pipe(
      delay(300),
      tap((res) => this.setSession(res))
    );
  }

  getGoogleLoginUrl(returnUrl = '/movies'): string {
    const callbackUrl = `${window.location.origin}/auth/callback?returnUrl=${encodeURIComponent(returnUrl)}`;
    return `${environment.apiUrl}/auth/login/google?returnUrl=${encodeURIComponent(callbackUrl)}`;
  }

  completeRegistration(payload: AccountCompletionRequest): Observable<LoginResponse> {
    return this.http
      .patch<LoginResponse>(`${environment.apiUrl}/auth/complete-registration`, payload, {
        context: new HttpContext().set(SKIP_ERROR_TOAST, true),
      })
      .pipe(
        delay(300),
        tap((res) => this.setSession(res)),
      );
  }

  forgotPassword(payload: ForgotPasswordRequest): Observable<string> {
    return this.http
      .post(`${environment.apiUrl}/auth/password/forgot`, payload, {
        responseType: 'text',
        context: new HttpContext().set(SKIP_ERROR_TOAST, true),
      })
      .pipe(delay(300));
  }

  resetPassword(payload: ResetPasswordRequest): Observable<string> {
    return this.http
      .post(`${environment.apiUrl}/auth/password/reset`, payload, {
        responseType: 'text',
        context: new HttpContext().set(SKIP_ERROR_TOAST, true),
      })
      .pipe(delay(300));
  }

  changePassword(payload: ChangePasswordRequest): Observable<string> {
    return this.http
      .post(`${environment.apiUrl}/auth/password/change`, payload, {
        responseType: 'text',
        context: new HttpContext().set(SKIP_ERROR_TOAST, true),
      })
      .pipe(delay(300));
  }


  setSession(tokens: AuthTokensPayload): void {
    this.#accessToken.set(tokens.tokenValue);
    this.#accessTokenExpiresAt.set(tokens.expirationTime);
    this.storage.setItem(ACCESS_TOKEN_STORAGE_KEY, tokens.tokenValue);
    this.storage.setItem(ACCESS_EXPIRES_STORAGE_KEY, tokens.expirationTime);
  }

  logout(): void {
    this.#accessToken.set(null);
    this.#accessTokenExpiresAt.set(null);
    this.storage.removeItem(ACCESS_TOKEN_STORAGE_KEY);
    this.storage.removeItem(ACCESS_EXPIRES_STORAGE_KEY);
  }
}

function decodeJwtPayload(token: string): JwtPayloadClaims | null {
  const parts = token.split('.');
  if (parts.length !== 3) {
    return null;
  }

  try {
    const base64Url = parts[1];
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, '=');
    const binary = atob(padded);
    const bytes = Uint8Array.from(binary, (char) => char.charCodeAt(0));
    const json = new TextDecoder().decode(bytes);
    const parsed: unknown = JSON.parse(json);

    return typeof parsed === 'object' && parsed !== null && !Array.isArray(parsed)
      ? (parsed as JwtPayloadClaims)
      : null;
  } catch {
    return null;
  }
}
