import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { MediaType, getMediaBrowseRoute } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { NavigationContextService } from '@shared/navigation-context.service';
import { FeedToolbar } from '../feed-toolbar/feed-toolbar';

@Component({
  imports: [RouterLink, FeedToolbar],
  selector: 'wn-nav-bar',
  styleUrl: './nav-bar.css',
  templateUrl: './nav-bar.html',
  host: {
    '(window:scroll)': 'onWindowScroll()',
    '(document:keydown.escape)': 'closeMobileMenu()',
  },
})
export class NavBar {
  private readonly userService = inject(CurrentUserService);
  private readonly modalService = inject(AuthModalService);
  private readonly navContext = inject(NavigationContextService);

  private readonly scrollThreshold = 50;

  protected readonly moviesRoute = getMediaBrowseRoute(MediaType.Movie);
  protected readonly tvRoute = getMediaBrowseRoute(MediaType.TvSeries);

  readonly username = this.userService.username;

  protected readonly isScrolled = this.navContext.isScrolled;
  protected readonly isFeedPage = this.navContext.isFeedPage;
  protected readonly activeMediaType = this.navContext.activeMediaType;
  protected readonly isMobileMenuOpen = signal<boolean>(false);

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
    this.navContext.setScrolled(window.scrollY > this.scrollThreshold);
  }

  protected toggleMobileMenu(): void {
    this.isMobileMenuOpen.update((open) => !open);
  }

  protected closeMobileMenu(): void {
    this.isMobileMenuOpen.set(false);
  }

  openLoginModal(): void {
    this.closeMobileMenu();
    this.modalService.open();
  }
}
