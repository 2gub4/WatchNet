import { Service, computed, signal } from '@angular/core';

export type AuthModalMode =
  | 'login'
  | 'register'
  | 'forgot-password'
  | 'account-completion'
  | 'email-confirmed'
  | 'email-confirmation-failed';

export type EmailActivationStatus = 'success' | 'already-confirmed' | 'failed';

@Service()
export class AuthModalService {
  readonly #mode = signal<AuthModalMode | null>(null);
  readonly #returnUrl = signal<string | null>(null);
  readonly #isDirty = signal<boolean>(false);
  readonly #activationAlreadyConfirmed = signal<boolean>(false);
  readonly #isUserAuthenticated = signal<boolean>(false);
  readonly #prefilledEmail = signal<string>('');

  readonly mode = this.#mode.asReadonly();
  readonly returnUrl = this.#returnUrl.asReadonly();
  readonly isDirty = this.#isDirty.asReadonly();
  readonly activationAlreadyConfirmed = this.#activationAlreadyConfirmed.asReadonly();
  readonly isUserAuthenticated = this.#isUserAuthenticated.asReadonly();
  readonly prefilledEmail = this.#prefilledEmail.asReadonly();
  readonly isOpen = computed<boolean>(() => this.#mode() !== null);

  open(mode: AuthModalMode = 'login', returnUrl: string | null = null): void {
    this.#returnUrl.set(returnUrl);
    this.#isDirty.set(false);
    this.#activationAlreadyConfirmed.set(false);
    this.#mode.set(mode);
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
    this.#mode.set(status === 'failed' ? 'email-confirmation-failed' : 'email-confirmed');
  }

  switchMode(mode: AuthModalMode): void {
    this.#isDirty.set(false);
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
  }

  consumeReturnUrl(): string | null {
    const targetUrl = this.#returnUrl();
    this.close();
    return targetUrl;
  }
}
