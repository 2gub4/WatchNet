import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { CurrentUserService } from '@shared/current-user.service';
import { 
    ApiError,
  Gender, 
  USER_CONSTRAINTS
} from '@models';
import {
  birthYearValidator,
  fullNameValidator,
  noWhitespaceValidator,
  reservedUsernameValidator,
  usernameCharactersValidator,
} from '../auth.validators';
import { finalize } from 'rxjs';
import { toast } from 'ngx-sonner';

interface GenderOption {
  readonly value: Gender;
  readonly label: string;
}

const DEFAULT_BIRTH_YEAR = 2000;

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-account-completion-form',
  styleUrls: ['./account-completion-form.css', '../auth.shared.css'],
  templateUrl: './account-completion-form.html',
})
export class AccountCompletionForm {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);
  private readonly userService = inject(CurrentUserService);

  protected readonly constraints = USER_CONSTRAINTS;

  protected readonly currentYear = new Date().getFullYear();
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly genderOptions: readonly GenderOption[] = [
    { value: Gender.NotSpecified, label: 'Wolę nie podawać' },
    { value: Gender.Female, label: 'Kobieta' },
    { value: Gender.Male, label: 'Mężczyzna' },
    { value: Gender.NonBinary, label: 'Osoba niebinarna' },
  ];

  protected readonly completionForm = new FormGroup({
    username: new FormControl('', {
      nonNullable: true,
      validators: [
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

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected stepBirthYear(delta: 1 | -1): void {
    const ctrl = this.completionForm.controls.birthYear;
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

  protected onBirthYearKeydown(event: KeyboardEvent): void {
    if (event.key === 'ArrowUp') {
      event.preventDefault();
      this.stepBirthYear(1);
    } else if (event.key === 'ArrowDown') {
      event.preventDefault();
      this.stepBirthYear(-1);
    }
  }

  protected onSubmit(): void {
    if (this.duringSubmission()) return;

    if (this.completionForm.invalid) {
      this.completionForm.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.duringSubmission.set(true);

    const controls = this.completionForm.controls;
    const trimmedUsername = controls.username.value.trim();
    const trimmedFullName = controls.fullName.value.trim();

    this.authService
      .completeRegistration({
        username: trimmedUsername || null,
        fullName: trimmedFullName || null,
        gender: controls.gender.value,
        birthYear: controls.birthYear.value,
        subscribesNewsletter: controls.subscribesNewsletter.value,
        isProfilePublic: controls.isProfilePublic.value,
      })
      .pipe(finalize(() => this.duringSubmission.set(false)))
      .subscribe({
        next: () => {
          this.userService.reload();
          const returnUrl = this.modalService.consumeReturnUrl();
          if (returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//')) {
            void this.router.navigateByUrl(returnUrl);
          }
          toast.success('Pomyślnie dokończono konfigurację konta.');
        },
        error: (err: ApiError) => {
          this.handleCompletionError(err);
        },
      });
  }

  private handleCompletionError(err: ApiError): void {
    const normalizedMsg = err.message.toLowerCase();

    if (
      err.identityCodes.includes('ReservedUserName') ||
      normalizedMsg.includes('reserved')
    ) {
      this.completionForm.controls.username.setErrors({ reservedUsername: true });
      this.completionForm.controls.username.markAsTouched();
      this.errorMessage.set('Ta nazwa użytkownika jest zarezerwowana.');
      return;
    }

    if (
      err.status === 409 ||
      err.kind === 'conflict' ||
      err.identityCodes.includes('DuplicateUserName') ||
      normalizedMsg.includes('username already')
    ) {
      this.completionForm.controls.username.setErrors({ usernameTaken: true });
      this.completionForm.controls.username.markAsTouched();
      this.errorMessage.set('Ta nazwa użytkownika jest już zajęta.');
      return;
    }

    if (err.kind === 'validation' || err.kind === 'identity') {
      this.errorMessage.set(err.messages[0] ?? 'Sprawdź poprawność wprowadzonych danych.');
      return;
    }

    this.errorMessage.set(err.message || 'Nie udało się zapisać danych profilu.');
  }

  protected skip(): void {
    const returnUrl = this.modalService.consumeReturnUrl();
    if (returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//')) {
      void this.router.navigateByUrl(returnUrl);
    }
  }
}
