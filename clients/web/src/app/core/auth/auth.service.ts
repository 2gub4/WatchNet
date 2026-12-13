import { HttpClient } from '@angular/common/http';
import { Service, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '@env/environment';
import { CurrentUserClaims, LoginRequest, LoginResponse, RegistrationRequest } from '@models';
import { LocalStorageService } from '@shared/storage/local-storage.service';

export type AuthModalMode = 'login' | 'register' | 'forgot-password';

export interface AuthTokensPayload {
  readonly tokenValue: string;
  readonly expirationTime: string;
}

const ACCESS_TOKEN_STORAGE_KEY = 'wn_access_token';
const ACCESS_EXPIRES_STORAGE_KEY = 'wn_access_expires_at';

@Service()
export class AuthService {
  
  private readonly http = inject(HttpClient);
  private readonly storage = inject(LocalStorageService);

  readonly #accessToken = signal<string | null>(
    this.storage.getItem<string>(ACCESS_TOKEN_STORAGE_KEY)
  );

  readonly #accessTokenExpiresAt = signal<string | null>(
    this.storage.getItem<string>(ACCESS_EXPIRES_STORAGE_KEY),
  );

  readonly #currentUser = signal<CurrentUserClaims | null>(null);

  readonly #authModalMode = signal<AuthModalMode | null>(null);

  readonly #pendingReturnUrl = signal<string | null>(null);

  readonly accessToken = this.#accessToken.asReadonly();

  readonly currentUser = this.#currentUser.asReadonly();

  readonly authModalMode = this.#authModalMode.asReadonly();

  readonly pendingReturnUrl = this.#pendingReturnUrl.asReadonly();

  
  readonly isAuthenticated = computed<boolean>(() => {
    const token = this.#accessToken();
    return (token != null && !this.isJwtExpired());
  });

  
  private isJwtExpired(): boolean {
    const expirationTime = this.#accessTokenExpiresAt();
    if (!expirationTime) return true;
    return (Date.parse(expirationTime) <= Date.now())
  };
  
  getJwtToken(): string | null {
    return this.#accessToken();
  }

  openAuthModal(mode: AuthModalMode = 'login', returnUrl: string | null = null): void {
    this.#pendingReturnUrl.set(returnUrl);
    this.#authModalMode.set(mode);
  }

  switchAuthModalMode(mode: AuthModalMode): void {
    this.#authModalMode.set(mode);
  }

  closeAuthModal(): void {
    this.#authModalMode.set(null);
    this.#pendingReturnUrl.set(null);
  }

  login(payload: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, payload)
      .pipe(tap((res) => this.setSession(res)));
  }

  register(payload: RegistrationRequest): Observable<string> {
    return this.http.post(`${environment.apiUrl}/auth/register`, payload, {
      responseType: 'text',
    });
  }

  fetchCurrentUser(): Observable<CurrentUserClaims> {
    return this.http
      .get<CurrentUserClaims>(`${environment.apiUrl}/me`)
      .pipe(tap((claims) => this.#currentUser.set(claims)));
  }

  getGoogleLoginUrl(returnUrl = '/movies'): string {
    const callbackUrl = `${window.location.origin}/auth/callback?returnUrl=${encodeURIComponent(returnUrl)}`;
    return `${environment.apiUrl}/auth/login/google?returnUrl=${encodeURIComponent(callbackUrl)}`;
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
    this.#currentUser.set(null);
    this.storage.removeItem(ACCESS_TOKEN_STORAGE_KEY);
    this.storage.removeItem(ACCESS_EXPIRES_STORAGE_KEY);
  }
}
