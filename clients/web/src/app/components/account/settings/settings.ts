import { HttpClient } from '@angular/common/http';
import { Component, effect, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { AuthService } from '@core/auth/auth.service';
import { environment } from '@env/environment';
import {
  AccountCompletionRequest,
  ApiError,
  Gender,
  USER_CONSTRAINTS,
} from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { toast } from 'ngx-sonner';
import { finalize } from 'rxjs';
import {
  birthYearValidator,
  fullNameValidator,
  noWhitespaceValidator,
  passwordsMatchValidator,
  reservedUsernameValidator,
  strongPasswordValidator,
  usernameCharactersValidator,
} from '../../auth/auth.validators';

interface GenderOption {
  readonly value: Gender;
  readonly label: string;
}

const DEFAULT_BIRTH_YEAR = 2000;

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-settings',
  styleUrls: ['./settings.css', '../../auth/auth.shared.css'],
  templateUrl: './settings.html',
})
export class Settings {
  private readonly http = inject(HttpClient);
  private readonly authService = inject(AuthService);
  protected readonly currentUser = inject(CurrentUserService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly currentYear = new Date().getFullYear();

  protected readonly savingProfile = signal<boolean>(false);
  protected readonly savingPassword = signal<boolean>(false);
  protected readonly sendingEmailLink = signal<boolean>(false);
  protected readonly sendingPasswordReset = signal<boolean>(false);

  protected readonly showCurrentPassword = signal<boolean>(false);
  protected readonly showNewPassword = signal<boolean>(false);
  protected readonly showConfirmPassword = signal<boolean>(false);

  protected readonly genderOptions: readonly GenderOption[] = [
    { value: Gender.NotSpecified, label: 'Wolę nie podawać' },
    { value: Gender.Female, label: 'Kobieta' },
    { value: Gender.Male, label: 'Mężczyzna' },
    { value: Gender.NonBinary, label: 'Osoba niebinarna' },
  ];

  protected readonly profileForm = new FormGroup({
    username: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        noWhitespaceValidator(),
        Validators.minLength(USER_CONSTRAINTS.userNameMinLength),
        Validators.maxLength(USER_CONSTRAINTS.userNameMaxLength),
        usernameCharactersValidator(),
        reservedUsernameValidator(),
      ],
    }),
    fullName: new FormControl('', {
      nonNullable: true,
      validators: [
        noWhitespaceValidator(),
        fullNameValidator(),
        Validators.maxLength(USER_CONSTRAINTS.fullNameMaxLength),
      ],
    }),
    gender: new FormControl<Gender>(Gender.NotSpecified, {
      nonNullable: true,
    }),
    birthYear: new FormControl<number | null>(null, {
      validators: [birthYearValidator(USER_CONSTRAINTS.minBirthYear, this.currentYear)],
    }),
    isProfilePublic: new FormControl<boolean>(false, {
      nonNullable: true,
    }),
    subscribesNewsletter: new FormControl<boolean>(false, {
      nonNullable: true,
    }),
  });

  protected readonly passwordForm = new FormGroup(
    {
      currentPassword: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.maxLength(USER_CONSTRAINTS.passwordMaxLength),
        ],
      }),
      newPassword: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(USER_CONSTRAINTS.passwordMinLength),
          Validators.maxLength(USER_CONSTRAINTS.passwordMaxLength),
          strongPasswordValidator(),
        ],
      }),
      confirmPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
    },
    { validators: [passwordsMatchValidator('newPassword', 'confirmPassword')] },
  );

  constructor() {
    effect(() => {
      const info = this.currentUser.user();
      if (!info || this.profileForm.dirty) return;

      this.profileForm.patchValue({
        username: info.userName,
        fullName: info.fullName ?? '',
        gender: info.gender,
        birthYear: info.birthYear ?? null,
        isProfilePublic: info.isProfilePublic,
        subscribesNewsletter: info.subscribesNewsletter,
      });
      this.profileForm.markAsPristine();
    });
  }

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected hasPasswordMismatch(): boolean {
    const confirmCtrl = this.passwordForm.controls.confirmPassword;
    return (
      this.passwordForm.hasError('passwordMismatch') &&
      (confirmCtrl.touched || confirmCtrl.dirty)
    );
  }

  protected stepBirthYear(delta: 1 | -1): void {
    const ctrl = this.profileForm.controls.birthYear;
    const raw = ctrl.value;

    if (raw === null || raw === undefined || Number.isNaN(Number(raw))) {
      ctrl.setValue(DEFAULT_BIRTH_YEAR);
    } else {
      const next = Math.trunc(Number(raw)) + delta;
      const clamped = Math.min(this.currentYear, Math.max(USER_CONSTRAINTS.minBirthYear, next));
      ctrl.setValue(clamped);
    }

    ctrl.markAsDirty();
    ctrl.markAsTouched();
  }

  protected togglePassword(field: 'current' | 'new' | 'confirm'): void {
    if (field === 'current') this.showCurrentPassword.update((v) => !v);
    if (field === 'new') this.showNewPassword.update((v) => !v);
    if (field === 'confirm') this.showConfirmPassword.update((v) => !v);
  }

  protected onSaveProfile(): void {
    if (this.savingProfile()) return;

    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    const raw = this.profileForm.getRawValue();
    const payload: AccountCompletionRequest = {
      username: raw.username.trim(),
      fullName: raw.fullName.trim(),
      gender: raw.gender,
      birthYear: raw.birthYear,
      isProfilePublic: raw.isProfilePublic,
      subscribesNewsletter: raw.subscribesNewsletter,
    };

    this.savingProfile.set(true);
    this.authService
      .completeRegistration(payload)
      .pipe(finalize(() => this.savingProfile.set(false)))
      .subscribe({
        next: () => {
          this.profileForm.markAsPristine();
          this.currentUser.reload();
          toast.success('Zapisano ustawienia profilu.');
        },
        error: (err: ApiError) => {
          if (
            err.identityCodes.includes('ReservedUserName') ||
            err.message.toLowerCase().includes('reserved')
          ) {
            this.profileForm.controls.username.setErrors({ reservedUsername: true });
            this.profileForm.controls.username.markAsTouched();
            toast.error('Ta nazwa użytkownika jest zastrzeżona.');
            return;
          }
          if (
            err.status === 409 ||
            err.kind === 'conflict' ||
            err.identityCodes.includes('DuplicateUserName')
          ) {
            this.profileForm.controls.username.setErrors({ usernameTaken: true });
            this.profileForm.controls.username.markAsTouched();
            toast.error('Ta nazwa użytkownika jest już zajęta.');
            return;
          }
          toast.error(err.message || 'Nie udało się zapisać zmian profilu.');
        },
      });
  }

  protected onResendConfirmation(): void {
    const email = this.currentUser.email();
    if (!email) return;

    this.sendingEmailLink.set(true);
    this.http
      .post(
        `${environment.apiUrl}/auth/email-confirmation/resend`,
        { email },
        { responseType: 'text' },
      )
      .pipe(finalize(() => this.sendingEmailLink.set(false)))
      .subscribe({
        next: () => toast.success('Wysłano nowy link aktywacyjny na Twój adres e-mail.'),
        error: () => toast.error('Nie udało się wysłać linku aktywacyjnego.'),
      });
  }

  protected onChangePassword(): void {
    if (this.savingPassword()) return;

    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    const payload = this.passwordForm.getRawValue();
    if (payload.currentPassword === payload.newPassword) {
      this.passwordForm.controls.newPassword.setErrors({ sameAsCurrent: true });
      this.passwordForm.controls.newPassword.markAsTouched();
      return;
    }

    this.savingPassword.set(true);
    this.authService
      .changePassword(payload)
      .pipe(finalize(() => this.savingPassword.set(false)))
      .subscribe({
        next: () => {
          this.passwordForm.reset();
          toast.success('Hasło zostało zmienione.');
        },
        error: (err: ApiError) => {
          if (err.identityCodes.includes('PasswordMismatch')) {
            this.passwordForm.controls.currentPassword.setErrors({ incorrectPassword: true });
            this.passwordForm.controls.currentPassword.markAsTouched();
            toast.error('Podane obecne hasło jest nieprawidłowe.');
            return;
          }
          toast.error(err.message || 'Nie udało się zmienić hasła. Sprawdź obecne hasło.');
        },
      });
  }

  protected onSendPasswordSetupLink(): void {
    if (this.sendingPasswordReset()) return;

    const email = this.currentUser.email();
    if (!email) return;

    this.sendingPasswordReset.set(true);
    this.authService
      .forgotPassword({ email: email.trim() })
      .pipe(finalize(() => this.sendingPasswordReset.set(false)))
      .subscribe({
        next: () => toast.success('Wysłaliśmy link do ustawienia hasła na Twój adres e-mail.'),
        error: () => toast.error('Nie udało się wysłać linku do ustawienia hasła.'),
      });
  }
}
