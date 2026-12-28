import { Service, computed, signal } from '@angular/core';

export type AccountActionResultMode =
  | 'email-confirmed'
  | 'email-confirmation-failed'
  | 'password-reset-success'
  | 'password-reset-failed'
  | 'oauth-failed';

export type AuthModalMode =
  | 'login'
  | 'register'
  | 'forgot-password'
  | 'reset-password'
  | 'account-completion'
  | AccountActionResultMode;

export type EmailActivationStatus = 'success' | 'already-confirmed' | 'failed';

export type PasswordResetRedirectStatus = 'valid' | 'failed';

export interface PasswordResetContext {
  readonly userId: string;
  readonly token: string;
}

@Service()
export class AuthModalService {
  readonly #mode = signal<AuthModalMode | null>(null);
  readonly #returnUrl = signal<string | null>(null);
  readonly #isDirty = signal<boolean>(false);
  readonly #activationAlreadyConfirmed = signal<boolean>(false);
  readonly #isUserAuthenticated = signal<boolean>(false);
  readonly #prefilledEmail = signal<string>('');
  readonly #passwordResetContext = signal<PasswordResetContext | null>(null);
  readonly #oauthErrorCode = signal<string | null>(null);

  readonly mode = this.#mode.asReadonly();
  readonly returnUrl = this.#returnUrl.asReadonly();
  readonly isDirty = this.#isDirty.asReadonly();
  readonly activationAlreadyConfirmed = this.#activationAlreadyConfirmed.asReadonly();
  readonly isUserAuthenticated = this.#isUserAuthenticated.asReadonly();
  readonly prefilledEmail = this.#prefilledEmail.asReadonly();
  readonly passwordResetContext = this.#passwordResetContext.asReadonly();
  readonly oauthErrorCode = this.#oauthErrorCode.asReadonly();
  readonly isOpen = computed<boolean>(() => this.#mode() !== null);

  open(mode: AuthModalMode = 'login', returnUrl: string | null = null): void {
    this.#returnUrl.set(returnUrl);
    this.#mode.set(mode);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#passwordResetContext.set(null);
    this.#oauthErrorCode.set(null);
    this.#prefilledEmail.set('');
    this.#isUserAuthenticated.set(false);
  }

  openEmailActivationResult(
    status: EmailActivationStatus,
    options: { readonly isAuthenticated?: boolean; readonly email?: string | null } = {},
  ): void {
    this.#returnUrl.set(null);
    this.#isDirty.set(false);
    this.#isUserAuthenticated.set(Boolean(options.isAuthenticated));
    this.#prefilledEmail.set(options.email?.trim() ?? '');
    this.#activationAlreadyConfirmed.set(status === 'already-confirmed');
    this.#passwordResetContext.set(null);
    this.#oauthErrorCode.set(null);
    this.#mode.set(status === 'failed' ? 'email-confirmation-failed' : 'email-confirmed');
  }

  openPasswordResetResult(
    status: PasswordResetRedirectStatus,
    options: {
      readonly context?: PasswordResetContext | null;
      readonly isAuthenticated?: boolean;
      readonly email?: string | null;
    } = {},
  ): void {
    this.#returnUrl.set(null);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#isUserAuthenticated.set(Boolean(options.isAuthenticated));
    this.#prefilledEmail.set(options.email?.trim() ?? '');
    this.#oauthErrorCode.set(null);

    const ctx = options.context;
    if (status === 'valid' && ctx?.userId && ctx?.token) {
      this.#passwordResetContext.set(ctx);
      this.#mode.set('reset-password');
    } else {
      this.#passwordResetContext.set(null);
      this.#mode.set('password-reset-failed');
    }
  }

  openOAuthError(errorCode: string): void {
    this.#returnUrl.set(null);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#passwordResetContext.set(null);
    this.#oauthErrorCode.set(errorCode.trim() || 'login-failed');
    this.#mode.set('oauth-failed');
  }

  openForgotPassword(prefilledEmail = '', isAuthenticated = false): void {
    this.#returnUrl.set(null);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#passwordResetContext.set(null);
    this.#oauthErrorCode.set(null);
    this.#isUserAuthenticated.set(isAuthenticated);
    this.#prefilledEmail.set(prefilledEmail.trim());
    this.#mode.set('forgot-password');
  }

  switchMode(mode: AuthModalMode): void {
    this.#isDirty.set(false);
    this.#prefilledEmail.set('');

    if (mode !== 'reset-password') {
      this.#passwordResetContext.set(null);
    }

    if (mode !== 'oauth-failed') {
      this.#oauthErrorCode.set(null);
    }
    
    this.#mode.set(mode);
  }

  setDirty(dirty: boolean): void {
    this.#isDirty.set(dirty);
  }

  close(): void {
    this.#mode.set(null);
    this.#returnUrl.set(null);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#passwordResetContext.set(null);
    this.#prefilledEmail.set('');
    this.#isUserAuthenticated.set(false);
    this.#oauthErrorCode.set(null);
  }

  consumeReturnUrl(): string | null {
    const targetUrl = this.#returnUrl();
    this.close();
    return targetUrl;
  }
}
