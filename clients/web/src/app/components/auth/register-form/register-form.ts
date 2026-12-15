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
import {
  noWhitespaceValidator,
  passwordsMatchValidator,
  strictEmailValidator,
  strongPasswordValidator,
  usernameCharactersValidator,
} from '../auth.validators';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-register-form',
  styleUrls: ['./register-form.css', '../auth.shared.css'],
  templateUrl: './register-form.html',
})
export class RegisterForm {
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly showPassword = signal<boolean>(false);
  protected readonly showRepeatPassword = signal<boolean>(false);

  protected readonly registerForm = new FormGroup(
    {
      email: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          noWhitespaceValidator(),
          strictEmailValidator(),
          Validators.maxLength(USER_CONSTRAINTS.emailMaxLength),
        ],
      }),
      username: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          noWhitespaceValidator(),
          Validators.minLength(USER_CONSTRAINTS.userNameMinLength),
          Validators.maxLength(USER_CONSTRAINTS.userNameMaxLength),
          usernameCharactersValidator(),
        ],
      }),
      password: new FormControl('', {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(USER_CONSTRAINTS.passwordMinLength),
          Validators.maxLength(USER_CONSTRAINTS.passwordMaxLength),
          strongPasswordValidator(),
        ],
      }),
      repeatPassword: new FormControl('', {
        nonNullable: true,
        validators: [Validators.required],
      }),
    },
    { validators: [passwordsMatchValidator('password', 'repeatPassword')] },
  );

  protected hasError(control: AbstractControl): boolean {
    return control.invalid && (control.touched || control.dirty);
  }

  protected hasPasswordMismatch(): boolean {
    const repeatCtrl = this.registerForm.controls.repeatPassword;
    return (
      this.registerForm.hasError('passwordMismatch') &&
      (repeatCtrl.touched || repeatCtrl.dirty)
    );
  }

  protected togglePasswordVisibility(): void {
    this.showPassword.update((visible) => !visible);
  }

  protected toggleRepeatPasswordVisibility(): void {
    this.showRepeatPassword.update((visible) => !visible);
  }

  protected onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    //this.authService.register(...) z obsługą duringSubmission
  }

  protected googleSignIn(): void {
    //przekierowanie na this.authService.getGoogleLoginUrl(...)
  }

  protected forgotPassword(): void {
    this.modalService.switchMode('forgot-password');
  }

  protected signIn(): void {
    this.modalService.switchMode('login');
  }

}
