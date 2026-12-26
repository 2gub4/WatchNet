import { A11yModule } from '@angular/cdk/a11y';
import { HttpClient, HttpContext } from '@angular/common/http';
import { Component, effect, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { SKIP_ERROR_TOAST } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { ApiError, USER_CONSTRAINTS } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { delay, finalize } from 'rxjs';
import { AccountCompletionForm } from '../account-completion-form/account-completion-form';
import { noWhitespaceValidator, strictEmailValidator } from '../auth.validators';
import { ForgotPasswordForm } from '../forgot-password-form/forgot-password-form';
import { LoginForm } from '../login-form/login-form';
import { RegisterForm } from '../register-form/register-form';
import { ResetPasswordForm } from '../reset-password-form/reset-password-form';

@Component({
  imports: [
    ReactiveFormsModule,
    LoginForm,
    RegisterForm,
    ForgotPasswordForm,
    ResetPasswordForm,
    AccountCompletionForm,
    A11yModule,
  ],
  selector: 'wn-auth-modal',
  styleUrls: ['../auth.shared.css', './auth-modal.css'],
  templateUrl: './auth-modal.html',
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class AuthModal {
  private readonly http = inject(HttpClient);
  private readonly currentUser = inject(CurrentUserService);
  readonly service = inject(AuthModalService);
  #mouseDownOnBackdrop = false;

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly resendingActivation = signal<boolean>(false);
  protected readonly resendSuccess = signal<boolean>(false);
  protected readonly resendError = signal<string | null>(null);

  protected readonly resendEmailCtrl = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      noWhitespaceValidator(),
      strictEmailValidator(),
      Validators.maxLength(USER_CONSTRAINTS.emailMaxLength),
    ],
  });

  constructor() {
    effect((onCleanup) => {
      if (this.service.isOpen()) {
        document.body.style.overflow = 'hidden';
        onCleanup(() => {
          document.body.style.overflow = '';
        });
      }
    });

    effect(() => {
      if (this.service.mode() === 'email-confirmation-failed') {
        this.resendSuccess.set(false);
        this.resendError.set(null);
        this.resendEmailCtrl.reset(this.service.prefilledEmail());
      }
    });
  }

  protected hasResendEmailError(): boolean {
    return (
      this.resendEmailCtrl.invalid &&
      (this.resendEmailCtrl.touched || this.resendEmailCtrl.dirty)
    );
  }

  protected onResendActivation(event: Event): void {
    event.preventDefault();
    if (this.resendingActivation()) return;

    if (this.resendEmailCtrl.invalid) {
      this.resendEmailCtrl.markAsTouched();
      return;
    }

    this.resendError.set(null);
    this.resendSuccess.set(false);
    this.resendingActivation.set(true);

    const email = this.resendEmailCtrl.value.trim();

    this.http
      .post(
        `${environment.apiUrl}/auth/email-confirmation/resend`,
        { email },
        {
          responseType: 'text',
          context: new HttpContext().set(SKIP_ERROR_TOAST, true),
        },
      )
      .pipe(
        delay(350),
        finalize(() => this.resendingActivation.set(false)),
      )
      .subscribe({
        next: () => {
          this.resendSuccess.set(true);
        },
        error: (err: ApiError) => {
          this.resendError.set(
            err.message ?? 'Nie udało się wysłać wiadomości aktywacyjnej.',
          );
        },
      });
  }

  protected onRequestNewPasswordResetLink(): void {
    this.service.openForgotPassword(
      this.currentUser.email() ?? this.service.prefilledEmail(),
      this.service.isUserAuthenticated(),
    );
  }

  onBackdropMouseDown(event: MouseEvent): void {
    this.#mouseDownOnBackdrop = event.target === event.currentTarget;
  }

  onBackdropClick(event: MouseEvent): void {
    const clickedBackdrop = event.target === event.currentTarget && this.#mouseDownOnBackdrop;
    this.#mouseDownOnBackdrop = false;

    if (
      clickedBackdrop &&
      !this.service.isDirty() &&
      this.service.mode() !== 'account-completion'
    ) {
      this.service.close();
    }
  }

  onFormInteraction(event: Event): void {
    const target = event.target;
    if (
      target instanceof HTMLInputElement ||
      target instanceof HTMLTextAreaElement ||
      target instanceof HTMLSelectElement
    ) {
      this.service.setDirty(true);
    }
  }

  onEscape(): void {
    if (this.service.isOpen()) {
      this.service.close();
    }
  }
}
