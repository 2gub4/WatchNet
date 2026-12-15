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
import { USER_CONSTRAINTS } from '@models';
import { noWhitespaceValidator, strictEmailValidator } from '../auth.validators';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-forgot-password-form',
  styleUrls: ['./forgot-password-form.css', '../auth.shared.css'],
  templateUrl: './forgot-password-form.html',
})
export class ForgotPasswordForm {
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);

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

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected onSubmit(): void {
    if (this.forgotPasswordForm.invalid) {
      this.forgotPasswordForm.markAllAsTouched();
      return;
    }
    //wywołać /auth/password/forgot
  }

  protected signIn(): void {
    this.modalService.switchMode('login');
  }
}
