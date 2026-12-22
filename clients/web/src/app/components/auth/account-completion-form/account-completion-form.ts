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
import { Gender, USER_CONSTRAINTS } from '@models';
import {
  birthYearValidator,
  fullNameValidator,
  noWhitespaceValidator,
  usernameCharactersValidator,
} from '../auth.validators';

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
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);
  private readonly router = inject(Router);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly currentYear = new Date().getFullYear();
  protected readonly duringSubmission = signal<boolean>(false);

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
    if (this.completionForm.invalid) {
      this.completionForm.markAllAsTouched();
      return;
    }
    // podpiąć metodę i obsłuzyć zachowanie
  }

  protected skip(): void {
    const returnUrl = this.modalService.consumeReturnUrl();
    if (returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//')) {
      void this.router.navigateByUrl(returnUrl);
    }
  }
}
