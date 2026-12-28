import { A11yModule } from '@angular/cdk/a11y';
import { Component, effect, inject } from '@angular/core';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AccountActionResult } from '../account-action-result/account-action-result';
import { AccountCompletionForm } from '../account-completion-form/account-completion-form';
import { ForgotPasswordForm } from '../forgot-password-form/forgot-password-form';
import { LoginForm } from '../login-form/login-form';
import { RegisterForm } from '../register-form/register-form';
import { ResetPasswordForm } from '../reset-password-form/reset-password-form';

@Component({
  imports: [
    LoginForm,
    RegisterForm,
    ForgotPasswordForm,
    ResetPasswordForm,
    AccountCompletionForm,
    AccountActionResult,
    A11yModule,
  ],
  selector: 'wn-auth-modal',
  styleUrl: './auth-modal.css',
  templateUrl: './auth-modal.html',
  host: {
    '(document:keydown.escape)': 'onEscape()',
  },
})
export class AuthModal {
  readonly service = inject(AuthModalService);
  #mouseDownOnBackdrop = false;

  constructor() {
    effect((onCleanup) => {
      if (this.service.isOpen()) {
        document.body.style.overflow = 'hidden';
        onCleanup(() => {
          document.body.style.overflow = '';
        });
      }
    });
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
