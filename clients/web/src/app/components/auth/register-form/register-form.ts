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
import { USER_CONSTRAINTS, RegistrationRequest, ApiError } from '@models';
import { toast } from 'ngx-sonner';
import { finalize } from 'rxjs';
import {
  noWhitespaceValidator,
  passwordsMatchValidator,
  reservedUsernameValidator,
  strictEmailValidator,
  strongPasswordValidator,
  usernameCharactersValidator,
} from '../auth.validators';
import { Router } from '@angular/router';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-register-form',
  styleUrls: ['./register-form.css', '../auth.shared.css'],
  templateUrl: './register-form.html',
})
export class RegisterForm {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly showPassword = signal<boolean>(false);
  protected readonly showRepeatPassword = signal<boolean>(false);
  
  protected readonly errorMessage = signal<string | null>(null);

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
          reservedUsernameValidator(),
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
      subscribesNewsletter: new FormControl<boolean>(false, {
        nonNullable: true,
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
    if (this.duringSubmission()) return;

    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.duringSubmission.set(true);

    const payload = {
      email: this.registerForm.controls.email.value.trim(),
      username: this.registerForm.controls.username.value.trim(),
      password: this.registerForm.controls.password.value,
      subscribesNewsletter: this.registerForm.controls.subscribesNewsletter.value,
    } satisfies RegistrationRequest;

    this.authService
      .register(payload)
      .pipe(finalize(() => this.duringSubmission.set(false)))
      .subscribe({
        next: () => {
          const targetUrl = this.modalService.consumeReturnUrl();
          if (targetUrl) {
            void this.router.navigateByUrl(targetUrl);
          }
          toast.success('Pomyślnie utworzono konto! Sprawdź e-mail, by aktywować.');
        
        },
        error: (err: ApiError) => {
          this.handleRegistrationError(err);
        },
      });
  }

  private handleRegistrationError(err: ApiError): void {
    const normalizedMsg = err.message.toLowerCase();

    if (
      err.identityCodes.includes('ReservedUserName') ||
      normalizedMsg.includes('reserved')
    ) {
      this.registerForm.controls.username.setErrors({ reservedUsername: true });
      this.registerForm.controls.username.markAsTouched();
      this.errorMessage.set('Ta nazwa użytkownika jest zarezerwowana.');
      return;
    }

    if (
      err.identityCodes.includes('DuplicateUserName') ||
      normalizedMsg.includes('username already exists')
    ) {
      this.registerForm.controls.username.setErrors({ usernameTaken: true });
      this.registerForm.controls.username.markAsTouched();
      this.errorMessage.set('Ta nazwa użytkownika jest już zajęta.');
      return;
    }

    if (
      err.identityCodes.includes('DuplicateEmail') ||
      normalizedMsg.includes('bound to this email')
    ) {
      this.registerForm.controls.email.setErrors({ emailTaken: true });
      this.registerForm.controls.email.markAsTouched();
      this.errorMessage.set('Konto powiązane z tym adresem e-mail już istnieje.');
      return;
    }

    if (err.kind === 'validation' || err.kind === 'identity') {
      this.errorMessage.set(err.messages[0] ?? 'Sprawdź poprawność wprowadzonych danych.');
      return;
    }

    this.errorMessage.set(err.message);
  }

    protected googleSignIn() {
    this.authService.googleSignIn().subscribe({
      next: ({ firstSignIn }) => {
        if (firstSignIn) {
          this.modalService.switchMode('account-completion');
          return;
        }

        const targetUrl = this.modalService.consumeReturnUrl();

        if (targetUrl) {
          void this.router.navigateByUrl(targetUrl);
        }

        toast.success(
          `Pomyślnie ${firstSignIn ? 'zarejestrowano ' : 'zalogowano '} przez Google`
        );
      },
      error: (errStatus: unknown) => {
        const code = typeof errStatus === 'string' ? errStatus : 'login-failed';
        if (errStatus === 'cancelled') return;
        this.modalService.openOAuthError(code);
      }
    });
  }

  protected forgotPassword(): void {
    this.modalService.switchMode('forgot-password');
  }

  protected signIn(): void {
    this.modalService.switchMode('login');
  }

}
