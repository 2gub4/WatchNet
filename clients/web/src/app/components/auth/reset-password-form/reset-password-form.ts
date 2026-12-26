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
import { CurrentUserService } from '@shared/current-user.service';
import { finalize } from 'rxjs';
import { passwordsMatchValidator, strongPasswordValidator } from '../auth.validators';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-reset-password-form',
  styleUrls: ['./reset-password-form.css', '../auth.shared.css'],
  templateUrl: './reset-password-form.html',
})
export class ResetPasswordForm {
  private readonly authService = inject(AuthService);
  protected readonly modalService = inject(AuthModalService);
  private readonly currentUser = inject(CurrentUserService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly showNewPassword = signal<boolean>(false);
  protected readonly showConfirmPassword = signal<boolean>(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly resetForm = new FormGroup(
    {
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

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected hasPasswordMismatch(): boolean {
    const confirmCtrl = this.resetForm.controls.confirmPassword;
    return (
      this.resetForm.hasError('passwordMismatch') &&
      (confirmCtrl.touched || confirmCtrl.dirty)
    );
  }

  protected toggleNewPasswordVisibility(): void {
    this.showNewPassword.update((visible) => !visible);
  }

  protected toggleConfirmPasswordVisibility(): void {
    this.showConfirmPassword.update((visible) => !visible);
  }

  protected onSubmit(): void {
    if (this.duringSubmission()) return;

    if (this.resetForm.invalid) {
      this.resetForm.markAllAsTouched();
      return;
    }

    const ctx = this.modalService.passwordResetContext();
    if (!ctx) {
      this.modalService.switchMode('password-reset-failed');
      return;
    }

    this.errorMessage.set(null);
    this.duringSubmission.set(true);

    const raw = this.resetForm.getRawValue();
    this.authService
      .resetPassword({
        userId: ctx.userId,
        token: ctx.token,
        newPassword: raw.newPassword,
        confirmPassword: raw.confirmPassword,
      })
      .pipe(finalize(() => this.duringSubmission.set(false)))
      .subscribe({
        next: () => {
          if (this.authService.isAuthenticated()) {
            this.currentUser.reload();
          }
          this.modalService.switchMode('password-reset-success');
        },
        error: (err: ApiError) => {
          if (
            err.identityCodes.includes('InvalidToken') ||
            err.message.toLowerCase().includes('invalid or expired')
          ) {
            this.modalService.switchMode('password-reset-failed');
            return;
          }
          this.errorMessage.set(err.message || 'Nie udało się ustawić nowego hasła.');
        },
      });
  }
}
