import { Service, computed, signal } from '@angular/core';

export type AuthModalMode = 'login' | 'register' | 'forgot-password' | 'account-completion';

@Service()
export class AuthModalService {
  readonly #mode = signal<AuthModalMode | null>(null);
  readonly #returnUrl = signal<string | null>(null);
  readonly #isDirty = signal<boolean>(false);

  readonly mode = this.#mode.asReadonly();
  readonly returnUrl = this.#returnUrl.asReadonly();
  readonly isDirty = this.#isDirty.asReadonly();
  readonly isOpen = computed<boolean>(() => this.#mode() !== null);

  open(mode: AuthModalMode = 'login', returnUrl: string | null = null): void {
    this.#returnUrl.set(returnUrl);
    this.#isDirty.set(false);
    this.#mode.set(mode);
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
  }

  consumeReturnUrl(): string | null {
    const targetUrl = this.#returnUrl();
    this.close();
    return targetUrl;
  }
}
