import { Component, ElementRef, computed, inject, model, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MediaType, getMediaBrowseRoute } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { NavigationContextService } from '@shared/navigation-context.service';

@Component({
  imports: [RouterLink],
  selector: 'wn-nav-user-menu',
  styleUrls: ['../nav-slider.shared.css', './nav-user-menu.css'],
  templateUrl: './nav-user-menu.html',
  host: {
    '(document:click)': 'onDocumentClick($event)',
  },
})
export class NavUserMenu {
  private readonly elementRef = inject(ElementRef<HTMLElement>);
  private readonly userService = inject(CurrentUserService);
  private readonly navContext = inject(NavigationContextService);

  readonly isOpen = model<boolean>(false);
  readonly logoutRequested = output<void>();

  protected readonly moviesRoute = getMediaBrowseRoute(MediaType.Movie);
  protected readonly tvRoute = getMediaBrowseRoute(MediaType.TvSeries);

  readonly username = this.userService.username;
  readonly email = this.userService.email;
  readonly avatarUrl = this.userService.avatarUrl;
  readonly initials = this.userService.initials;
  readonly emailConfirmed = this.userService.emailConfirmed;
  readonly hasUserLoaded = this.userService.hasUser;

  protected readonly activeMediaType = this.navContext.activeMediaType;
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

  toggleMenu(): void {
    this.isOpen.update((open) => !open);
  }

  closeMenu(): void {
    this.isOpen.set(false);
  }

  requestLogout(): void {
    this.logoutRequested.emit();
  }

  protected onDocumentClick(event: MouseEvent): void {
    if (!this.isOpen()) return;
    const target = event.target;
    if (!(target instanceof Node)) return;

    if (!this.elementRef.nativeElement.contains(target)) {
      this.closeMenu();
    }
  }
}
