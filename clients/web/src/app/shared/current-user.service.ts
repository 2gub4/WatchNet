import { Service, inject, computed } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { AuthService } from '@core/auth/auth.service';
import { CurrentUserData, UserType } from '@core/models';
import { environment } from '@env/environment';

@Service()
export class CurrentUserService {
  private readonly authService = inject(AuthService);

  readonly #userRes = httpResource<CurrentUserData | null>(
    () => {
      const uid = this.authService.userId();
      return uid ? `${environment.apiUrl}/me` : undefined;
    },
    { defaultValue: null },
  );

  readonly isAuthenticated = this.authService.isAuthenticated;
  readonly userId = this.authService.userId;

  readonly user = computed<CurrentUserData | null>(() =>
    this.authService.isAuthenticated() && this.#userRes.hasValue()
      ? this.#userRes.value()
      : null,
  );

  readonly username = computed<string | null>(
    () => this.user()?.userInfo.userName ?? this.authService.username(),
  );

  readonly email = computed<string | null>(() => this.user()?.userInfo.email ?? null);

  readonly emailConfirmed = computed<boolean>(
    () => this.user()?.userInfo.emailConfirmed ?? false,
  );

  readonly hasPassword = computed<boolean>(
    () => this.user()?.userInfo.hasPassword ?? false,
  );

  readonly avatarUrl = computed<string | null>(
    () => this.user()?.userInfo.profilePicturePath ?? null,
  );

  readonly initials = computed<string>(() => {
    const name = this.username()?.trim();
    return name ? name.slice(0, 2).toUpperCase() : '?';
  });

  readonly userType = computed<UserType>(() => {
    if (!this.authService.isAuthenticated()) return 'visitor';
    const info = this.user()?.userInfo;
    if (!info) return 'limited';
    return info.emailConfirmed ? 'confirmed' : 'limited';
  });

  readonly isVisitor = computed<boolean>(() => this.userType() === 'visitor');
  readonly isLimited = computed<boolean>(() => this.userType() === 'limited');
  readonly isConfirmed = computed<boolean>(() => this.userType() === 'confirmed');

  readonly isLoading = this.#userRes.isLoading;
  readonly error = this.#userRes.error;
  readonly hasUser = computed<boolean>(() => this.user() !== null);

  reload(): void {
    this.#userRes.reload();
  }

  setUser(user: CurrentUserData): void {
    this.#userRes.set(user);
  }

  patchUser(userPartial: Partial<CurrentUserData>): void {
    if (!this.#userRes.hasValue()) return;
    this.#userRes.update((curr) => (curr ? { ...curr, ...userPartial } : curr));
  }
}
