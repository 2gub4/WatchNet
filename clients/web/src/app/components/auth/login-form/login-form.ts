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
import { noWhitespaceValidator } from '../auth.validators';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-login-form',
  styleUrls: ['./login-form.css', '../auth.shared.css'],
  templateUrl: './login-form.html',
})
export class LoginForm {
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly showPassword = signal<boolean>(false);

  protected readonly loginForm = new FormGroup({
    login: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        noWhitespaceValidator(),
        Validators.maxLength(USER_CONSTRAINTS.emailMaxLength),
      ],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.maxLength(USER_CONSTRAINTS.passwordMaxLength),
      ],
    }),
  });

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected togglePasswordVisibility(): void {
    this.showPassword.update((visible) => !visible);
  }

  protected onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }
    //wywołać this.authService.login() z obsługą duringSubmission i zamknięciem modala
  }

  protected googleSignIn(): void {
    //przekierowanie na this.authService.getGoogleLoginUrl(...)
  }

  protected forgotPassword(): void {
    this.modalService.switchMode('forgot-password');
  }

  protected signUp(): void {
    this.modalService.switchMode('register');
  }

}
