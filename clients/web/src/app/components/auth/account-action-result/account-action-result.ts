import { HttpClient, HttpContext } from '@angular/common/http';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { SKIP_ERROR_TOAST } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { ApiError, USER_CONSTRAINTS } from '@models';
import { delay, finalize } from 'rxjs';
import { noWhitespaceValidator, strictEmailValidator } from '../auth.validators';

function mapOAuthErrorToPolish(code: string | null): string {
  switch (code) {
    case 'cancelled':
      return 'Logowanie przez Google zostało anulowane.';
    case 'account-locked':
      return 'Konto zostało tymczasowo zablokowane po zbyt wielu nieudanych próbach logowania. Spróbuj ponownie później.';
    case 'unverified-email':
      return 'Adres e-mail przypisany do wybranego konta Google nie jest zweryfikowany.';
    case 'missing-email':
      return 'Konto Google nie udostępniło adresu e-mail wymaganego do logowania w WatchNet.';
    case 'account-linking-failed':
      return 'Nie udało się powiązać konta Google z istniejącym kontem WatchNet.';
    case 'registration-failed':
      return 'Nie udało się utworzyć nowego konta WatchNet na podstawie danych Google.';
    case 'sign-in-not-allowed':
      return 'Logowanie na to konto nie jest obecnie dozwolone.';
    case 'popup-blocked':
      return 'Przeglądarka zablokowała wyskakujące okno logowania Google. Zezwól na popupy dla tej strony i spróbuj ponownie.';
    default:
      return 'Wystąpił błąd podczas logowania przez Google. Spróbuj ponownie za chwilę.';
  }
}

@Component({
  imports: [ReactiveFormsModule],
  selector: 'wn-account-action-result',
  styleUrls: ['../auth.shared.css', './account-action-result.css'],
  templateUrl: './account-action-result.html',
})
export class AccountActionResult {
  private readonly http = inject(HttpClient);
  protected readonly service = inject(AuthModalService);

  protected readonly constraints = USER_CONSTRAINTS;
  protected readonly resendingActivation = signal<boolean>(false);
  protected readonly resendSuccess = signal<boolean>(false);
  protected readonly resendError = signal<string | null>(null);

  protected readonly oauthErrorMessage = computed<string>(() =>
    mapOAuthErrorToPolish(this.service.oauthErrorCode()),
  );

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
      this.service.prefilledEmail(),
      this.service.isUserAuthenticated(),
    );
  }
}
