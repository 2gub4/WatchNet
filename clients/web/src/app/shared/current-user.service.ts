import { Service, inject, computed } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { AuthService } from '@core/auth/auth.service';
import { CurrentUserClaims, CurrentUserData } from '@core/models';
import { environment } from '@env/environment';

@Service()
export class CurrentUserService {
  private readonly authService = inject(AuthService);

  readonly #userRes = httpResource</*CurrentUserData |*/ CurrentUserClaims | null>(
    () => (this.authService.isAuthenticated() ? `${environment.apiUrl}/me` : undefined),
    { defaultValue: null },
  );

  readonly user = computed</*CurrentUserData*/ CurrentUserClaims | null>(() =>
    this.#userRes.hasValue() ? this.#userRes.value() : null,
  );

  readonly isLoading = this.#userRes.isLoading;
  readonly error = this.#userRes.error;
  readonly hasUser = computed<boolean>(() => this.user() !== null);

  reload(): void {
    this.#userRes.reload();
  }

  setUser(user: /*CurrentUserData*/ CurrentUserClaims): void {
    this.#userRes.set(user);
  }

  // patchUser(userPartial: Partial<CurrentUserData>): void {
  //   if (!this.#userRes.hasValue()) return;
  //   this.#userRes.update((curr) => (curr ? { ...curr, ...userPartial } : curr));
  // }
}
