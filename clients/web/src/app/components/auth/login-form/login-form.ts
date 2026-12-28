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
import { noWhitespaceValidator } from '../auth.validators';
import { finalize } from 'rxjs';
import { Router } from '@angular/router';
import { toast } from 'ngx-sonner';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-login-form',
  styleUrls: ['./login-form.css', '../auth.shared.css'],
  templateUrl: './login-form.html',
})
export class LoginForm {
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly modalService = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly duringSubmission = signal<boolean>(false);
  protected readonly showPassword = signal<boolean>(false);

  protected readonly errorMsg = signal<string | null>(null);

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
    if (this.duringSubmission()) return;
    
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.errorMsg.set(null);
    this.duringSubmission.set(true);

    const identifier = this.loginForm.controls.login.value.trim();
    const password = this.loginForm.controls.password.value;


    this.authService.login({
      identifier,
      password
    })
    .pipe(
      finalize(() => this.duringSubmission.set(false))
    )
    .subscribe({
      next: () => {
        const targetUrl = this.modalService.consumeReturnUrl();
        if (targetUrl) {
          void this.router.navigateByUrl(targetUrl);
        }
      },
      error: (err: ApiError) => {
        this.loginForm.controls.password.reset();
        this.errorMsg.set(
          err.status === 401 ? 
          'Nieprawidłowy login lub hasło.' : err.message
        )
      }
    }); 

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

  protected signUp(): void {
    this.modalService.switchMode('register');
  }

}
