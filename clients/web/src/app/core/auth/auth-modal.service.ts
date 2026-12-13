import { Service, computed, signal } from '@angular/core';

export type AuthModalMode = 'login' | 'register' | 'forgot-password';

@Service()
export class AuthModalService {
  readonly #mode = signal<AuthModalMode | null>(null);
  readonly #returnUrl = signal<string | null>(null);

  readonly mode = this.#mode.asReadonly();
  readonly returnUrl = this.#returnUrl.asReadonly();
  readonly isOpen = computed<boolean>(() => this.#mode() !== null);

  open(mode: AuthModalMode = 'login', returnUrl: string | null = null): void {
    this.#returnUrl.set(returnUrl);
    this.#mode.set(mode);
  }

  switchMode(mode: AuthModalMode): void {
    this.#mode.set(mode);
  }

  close(): void {
    this.#mode.set(null);
    this.#returnUrl.set(null);
  }

  consumeReturnUrl(): string | null {
    const targetUrl = this.#returnUrl();
    this.close();
    return targetUrl;
  }
}
