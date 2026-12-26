import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { ApiError, USER_CONSTRAINTS } from '@models';
import { finalize } from 'rxjs';
import { noWhitespaceValidator, strictEmailValidator } from '../auth.validators';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-forgot-password-form',
  styleUrls: ['./forgot-password-form.css', '../auth.shared.css'],
  templateUrl: './forgot-password-form.html',
})
export class ForgotPasswordForm {
  private readonly authService = inject(AuthService);
  protected readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly requestSent = signal<boolean>(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly forgotPasswordForm = new FormGroup({
    email: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        noWhitespaceValidator(),
        strictEmailValidator(),
        Validators.maxLength(USER_CONSTRAINTS.emailMaxLength),
      ],
    }),
  });

  constructor() {
    const prefilled = this.modalService.prefilledEmail();
    if (prefilled) {
      this.forgotPasswordForm.controls.email.setValue(prefilled);
    }
  }

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected onSubmit(): void {
    if (this.duringSubmission()) return;

    if (this.forgotPasswordForm.invalid) {
      this.forgotPasswordForm.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.duringSubmission.set(true);

    const email = this.forgotPasswordForm.controls.email.value.trim();

    this.authService
      .forgotPassword({ email })
      .pipe(finalize(() => this.duringSubmission.set(false)))
      .subscribe({
        next: () => {
          this.requestSent.set(true);
          this.modalService.setDirty(false);
        },
        error: (err: ApiError) => {
          this.errorMessage.set(err.message || 'Nie udało się wysłać linku resetującego.');
        },
      });
  }

  protected signIn(): void {
    this.modalService.switchMode('login');
  }
}
