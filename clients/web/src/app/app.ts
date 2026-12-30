import { Component, effect, inject, untracked } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet, UrlTree } from '@angular/router';
import { AuthModal } from '@components/auth/auth-modal/auth-modal';
import { Footer } from '@components/layout/footer/footer';
import { NavBar } from '@components/layout/nav-bar/nav-bar';
import {
  AuthModalService,
  EmailActivationStatus,
  PasswordResetRedirectStatus,
} from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { MediaType, getMediaBrowseRoute } from '@models';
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
  protected readonly authModal = inject(AuthModalService);
  private readonly authService = inject(AuthService);
  private readonly currentUser = inject(CurrentUserService);

  #wasAuthenticated = this.authService.isAuthenticated();
  //#lastPrivateProfilePath: string | null = null;

  constructor() {
    effect(() => {
      const isAuth = this.authService.isAuthenticated();
      //const userInfo = this.currentUser.user()?.userInfo;
      const wasAuth = this.#wasAuthenticated;

      if (isAuth) {
        this.#wasAuthenticated = true;
        // if (userInfo) {
        //   this.#lastPrivateProfilePath =
        //     userInfo.isProfilePublic === false
        //       ? `/user/${encodeURIComponent(userInfo.userName).toLowerCase()}`
        //       : null;
        // }

        if (!wasAuth) {
          const activeMode = untracked(() => this.authModal.mode());
          if (activeMode === 'login' || activeMode === 'register') {
            const targetUrl = this.authModal.consumeReturnUrl();
            if (targetUrl && targetUrl.startsWith('/') && !targetUrl.startsWith('//')) {
              void this.router.navigateByUrl(targetUrl);
            }
          }
        }
        return;
      }

      if (!this.#wasAuthenticated) return;

      this.#wasAuthenticated = false;
      // const privateProfilePath = this.#lastPrivateProfilePath;
      // this.#lastPrivateProfilePath = null;

      if (this.authModal.mode() === 'account-completion') {
        this.authModal.close();
      }

      const cleanPath = this.router.url.split('?')[0].split('#')[0];
      const shouldRedirectHome =
        cleanPath === '/settings' ||
        cleanPath.startsWith('/settings/') ||
        cleanPath === '/user' ||
        cleanPath.startsWith('/user/');

      if (shouldRedirectHome) {
        void this.router.navigate(getMediaBrowseRoute(MediaType.Movie));
      }
    });

    this.router.events
      .pipe(
        filter((event): event is NavigationEnd => event instanceof NavigationEnd),
        takeUntilDestroyed(),
      )
      .subscribe(() => {
        const tree = this.router.parseUrl(this.router.url);
        const rawActivationStatus = tree.queryParams['emailActivation'];
        if (isEmailActivationStatus(rawActivationStatus)) {
          const fragmentParams = new URLSearchParams(tree.fragment ?? '');
          const uid = this.extractRedirectParam(tree, fragmentParams, 'uid');
          const { isSameAuthenticatedUser, requesterEmail } =
            this.resolveExternalLinkUserContext(uid);

          if (isSameAuthenticatedUser && rawActivationStatus !== 'failed') {
            this.currentUser.reload();
          }

          this.authModal.openEmailActivationResult(rawActivationStatus, {
            isAuthenticated: isSameAuthenticatedUser,
            email: requesterEmail,
          });

          delete tree.queryParams['emailActivation'];
          delete tree.queryParams['uid'];
          tree.fragment = null;
          void this.router.navigateByUrl(tree, { replaceUrl: true });
          return;
        }

        const rawResetStatus = tree.queryParams['passwordReset'];
        if (!isPasswordResetStatus(rawResetStatus)) return;

        const fragmentParams = new URLSearchParams(tree.fragment ?? '');
        const uid = this.extractRedirectParam(tree, fragmentParams, 'uid');
        const token = this.extractRedirectParam(tree, fragmentParams, 'token');
        const { isSameAuthenticatedUser, requesterEmail } =
          this.resolveExternalLinkUserContext(uid);

        this.authModal.openPasswordResetResult(rawResetStatus, {
          context: uid && token ? { userId: uid, token } : null,
          isAuthenticated: isSameAuthenticatedUser,
          email: requesterEmail,
        });

        delete tree.queryParams['passwordReset'];
        delete tree.queryParams['uid'];
        delete tree.queryParams['token'];
        tree.fragment = null;
        void this.router.navigateByUrl(tree, { replaceUrl: true });
      });
  }

  private extractRedirectParam(
    tree: UrlTree,
    fragmentParams: URLSearchParams,
    key: string,
  ): string | null {
    const raw =
      fragmentParams.get(key) ??
      (typeof tree.queryParams[key] === 'string' ? tree.queryParams[key] : null);
    const trimmed = raw?.trim();
    return trimmed ? trimmed : null;
  }

  private getJwtEmail(): string | null {
    const email = this.authService.tokenClaims()?.['email'];
    return typeof email === 'string' && email.trim().length > 0 ? email.trim() : null;
  }

  private resolveExternalLinkUserContext(uid: string | null): {
    readonly isSameAuthenticatedUser: boolean;
    readonly requesterEmail: string | null;
  } {
    const currentUserId = this.authService.userId();

    if (uid && currentUserId && uid !== currentUserId) {
      this.authService.logout();
    }

    const isSameAuthenticatedUser = Boolean(
      this.authService.isAuthenticated() && uid && uid === this.authService.userId(),
    );
    const requesterEmail = isSameAuthenticatedUser
      ? (this.currentUser.email() ?? this.getJwtEmail())
      : null;

    return { isSameAuthenticatedUser, requesterEmail };
  }
}
