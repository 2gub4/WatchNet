import { Component, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { AuthModal } from '@components/auth/auth-modal/auth-modal';
import { Footer } from '@components/layout/footer/footer';
import { NavBar } from '@components/layout/nav-bar/nav-bar';
import { AuthModalService, EmailActivationStatus } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { CurrentUserService } from '@shared/current-user.service';
import { NgxSonnerToaster } from 'ngx-sonner';
import { filter } from 'rxjs';

function isEmailActivationStatus(value: unknown): value is EmailActivationStatus {
  return value === 'success' || value === 'already-confirmed' || value === 'failed';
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
        const rawStatus = tree.queryParams['emailActivation'];
        if (!isEmailActivationStatus(rawStatus)) return;

        const isAuthenticated = this.authService.isAuthenticated();
        if (isAuthenticated && rawStatus !== 'failed') {
          this.currentUser.reload();
        }

        this.authModal.openEmailActivationResult(rawStatus, {
          isAuthenticated,
          email: this.currentUser.email(),
        });

        delete tree.queryParams['emailActivation'];
        void this.router.navigateByUrl(tree, { replaceUrl: true });
      });
  }
}
