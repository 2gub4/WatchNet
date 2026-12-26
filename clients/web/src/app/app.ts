import { Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { AuthModal } from '@components/auth/auth-modal/auth-modal';
import { Footer } from '@components/layout/footer/footer';
import { NavBar } from '@components/layout/nav-bar/nav-bar';
import {
  AuthModalService,
  EmailActivationStatus,
  PasswordResetRedirectStatus,
} from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { CurrentUserService } from '@shared/current-user.service';
import { NgxSonnerToaster } from 'ngx-sonner';
import { filter } from 'rxjs';

function isEmailActivationStatus(value: unknown): value is EmailActivationStatus {
  return value === 'success' || value === 'already-confirmed' || value === 'failed';
}

function isPasswordResetStatus(value: unknown): value is PasswordResetRedirectStatus {
  return value === 'valid' || value === 'failed';
}

@Component({
  selector: 'wn-root',
  imports: [RouterOutlet, NgxSonnerToaster, NavBar, Footer, AuthModal],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly router = inject(Router);
  private readonly authModal = inject(AuthModalService);
  private readonly authService = inject(AuthService);
  private readonly currentUser = inject(CurrentUserService);

  constructor() {
    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(),
      )
      .subscribe(() => {
        const tree = this.router.parseUrl(this.router.url);
        const rawActivationStatus = tree.queryParams['emailActivation'];
        if (isEmailActivationStatus(rawActivationStatus)) {
          const isAuthenticated = this.authService.isAuthenticated();
          if (isAuthenticated && rawActivationStatus !== 'failed') {
            this.currentUser.reload();
          }

          this.authModal.openEmailActivationResult(rawActivationStatus, {
            isAuthenticated,
            email: this.currentUser.email(),
          });

          delete tree.queryParams['emailActivation'];
          void this.router.navigateByUrl(tree, { replaceUrl: true });
          return;
        }

        const rawResetStatus = tree.queryParams['passwordReset'];
        if (!isPasswordResetStatus(rawResetStatus)) return;

        const fragmentParams = new URLSearchParams(tree.fragment ?? '');
        const uid = fragmentParams.get('uid') ?? (typeof tree.queryParams['uid'] === 'string' ? tree.queryParams['uid'] : null);
        const token = fragmentParams.get('token') ?? (typeof tree.queryParams['token'] === 'string' ? tree.queryParams['token'] : null);

        this.authModal.openPasswordResetResult(rawResetStatus, {
          context: uid && token ? { userId: uid, token } : null,
          isAuthenticated: this.authService.isAuthenticated(),
          email: this.currentUser.email(),
        });

        delete tree.queryParams['passwordReset'];
        delete tree.queryParams['uid'];
        delete tree.queryParams['token'];
        tree.fragment = null;
        void this.router.navigateByUrl(tree, { replaceUrl: true });
      });
  }
}
