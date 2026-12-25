import { NgOptimizedImage } from '@angular/common';
import { Component, ElementRef, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { MediaType, getMediaBrowseRoute } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { NavigationContextService } from '@shared/navigation-context.service';
import { toast } from 'ngx-sonner';
import { FeedToolbar } from '../feed-toolbar/feed-toolbar';

@Component({
  imports: [RouterLink, FeedToolbar, NgOptimizedImage],
  selector: 'wn-nav-bar',
  styleUrl: './nav-bar.css',
  templateUrl: './nav-bar.html',
  host: {
    '(window:scroll)': 'onWindowScroll()',
    '(document:keydown.escape)': 'closeAllMenus()',
    '(document:click)': 'onDocumentClick($event)',
  },
})
export class NavBar {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly userService = inject(CurrentUserService);
  private readonly modalService = inject(AuthModalService);
  private readonly navContext = inject(NavigationContextService);

  private readonly scrollThreshold = 50;
  private readonly hideScrollDelta = 6;
  private readonly revealScrollDelta = 2;
  private lastScrollY = typeof window !== 'undefined' ? window.scrollY : 0;

  protected readonly moviesRoute = getMediaBrowseRoute(MediaType.Movie);
  protected readonly tvRoute = getMediaBrowseRoute(MediaType.TvSeries);

  readonly isAuthenticated = this.userService.isAuthenticated;
  readonly username = this.userService.username;
  readonly email = this.userService.email;
  readonly avatarUrl = this.userService.avatarUrl;
  readonly initials = this.userService.initials;
  readonly emailConfirmed = this.userService.emailConfirmed;
  readonly hasUserLoaded = this.userService.hasUser;

  protected readonly isScrolled = this.navContext.isScrolled;
  protected readonly isFeedPage = this.navContext.isFeedPage;
  protected readonly isProfilePage = this.navContext.isProfilePage;
  protected readonly activeMediaType = this.navContext.activeMediaType;
  protected readonly isMobileMenuOpen = signal<boolean>(false);
  protected readonly isUserMenuOpen = signal<boolean>(false);

  protected readonly isPillScrolled = computed(
    () => this.isScrolled() && !this.isProfilePage(),
  );
  protected readonly isSlideHidden = computed(
    () => this.isProfilePage() && this.navContext.isNavbarHidden(),
  );

  protected readonly isMovieActive = computed(
    () => this.activeMediaType() === MediaType.Movie,
  );
  protected readonly isTvActive = computed(
    () => this.activeMediaType() === MediaType.TvSeries,
  );

  protected readonly moviesQueryParams = computed(() =>
    this.navContext.getMediaSwitchQueryParams(MediaType.Movie),
  );
  protected readonly tvQueryParams = computed(() =>
    this.navContext.getMediaSwitchQueryParams(MediaType.TvSeries),
  );

  protected readonly showDockedToolbar = computed(
    () => this.isScrolled() && this.isFeedPage(),
  );

  onWindowScroll(): void {
    const currentY = Math.max(0, window.scrollY);
    const delta = currentY - this.lastScrollY;

    this.navContext.setScrolled(currentY > this.scrollThreshold);

    if (!this.isProfilePage()) {
      this.navContext.setNavbarHidden(false);
      this.lastScrollY = currentY;
      return;
    }

    if (currentY <= this.scrollThreshold) {
      this.navContext.setNavbarHidden(false);
    } else if (delta >= this.hideScrollDelta) {
      this.navContext.setNavbarHidden(true);
      this.closeAllMenus();
    } else if (delta <= -this.revealScrollDelta) {
      this.navContext.setNavbarHidden(false);
    }

    this.lastScrollY = currentY;
  }

  protected onDocumentClick(event: MouseEvent): void {
    if (!this.isUserMenuOpen()) return;
    const target = event.target;
    if (!(target instanceof Node)) return;

    const menuWrap = this.elementRef.nativeElement.querySelector('.nav-user-menu-wrap');
    if (!menuWrap?.contains(target)) {
      this.closeUserMenu();
    }
  }

  protected toggleMobileMenu(): void {
    this.closeUserMenu();
    this.isMobileMenuOpen.update((open) => !open);
  }

  protected closeMobileMenu(): void {
    this.isMobileMenuOpen.set(false);
  }

  protected toggleUserMenu(): void {
    this.closeMobileMenu();
    this.isUserMenuOpen.update((open) => !open);
  }

  protected closeUserMenu(): void {
    this.isUserMenuOpen.set(false);
  }

  protected closeAllMenus(): void {
    this.isUserMenuOpen.set(false);
    this.isMobileMenuOpen.set(false);
  }

  openLoginModal(): void {
    this.closeAllMenus();
    this.modalService.open();
  }

  logout(): void {
    const cleanPath = this.router.url.split('?')[0].split('#')[0];
    const userInfo = this.userService.user()?.userInfo;
    const ownUsername = userInfo?.userName ?? this.username();
    const isOwnPrivateProfile = Boolean(
      ownUsername &&
        userInfo?.isProfilePublic === false &&
        cleanPath.toLowerCase() === `/user/${encodeURIComponent(ownUsername).toLowerCase()}`,
    );
    const shouldRedirectHome =
      cleanPath.startsWith('/lists') ||
      cleanPath.startsWith('/settings') ||
      isOwnPrivateProfile;

    setTimeout(() => {
      this.closeAllMenus();
      this.authService.logout();
      toast.success('Wylogowano');

      if (shouldRedirectHome) {
        void this.router.navigate(this.moviesRoute);
      }
    }, 300);
  }
}
