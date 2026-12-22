import { Service, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRouteSnapshot, NavigationEnd, Router } from '@angular/router';
import {
  FeedCategory,
  MediaType,
  getCategoryQueryParam,
  mapCategoryBetweenMediaTypes,
  resolveCategoryForMediaType,
} from '@models';
import { filter, map, startWith, tap } from 'rxjs';

interface RouteNavigationSnapshot {
  readonly mediaType: MediaType | null;
  readonly isFeedPage: boolean;
  readonly isProfilePage: boolean;
  readonly rawCategory: string | null;
}

@Service()
export class NavigationContextService {
  private readonly router = inject(Router);

  readonly #routeSnapshot = toSignal(
    this.router.events.pipe(
      filter((event): event is NavigationEnd => event instanceof NavigationEnd),
      tap(() => {
        this.#isNavbarHidden.set(false);
      }),
      startWith(null),
      map(() => this.extractSnapshot()),
    ),
    { initialValue: this.extractSnapshot() },
  );

  readonly #isScrolled = signal<boolean>(false);
  readonly #isNavbarHidden = signal<boolean>(false);
  readonly #searchExpanded = signal<boolean>(false);
  readonly #searchQuery = signal<string>('');

  readonly activeMediaType = computed<MediaType | null>(() => this.#routeSnapshot().mediaType);
  readonly isFeedPage = computed<boolean>(() => this.#routeSnapshot().isFeedPage);
  readonly isProfilePage = computed<boolean>(() => this.#routeSnapshot().isProfilePage);

  readonly activeCategory = computed<FeedCategory>(() => {
    const mediaType = this.activeMediaType() ?? MediaType.Movie;
    return resolveCategoryForMediaType(this.#routeSnapshot().rawCategory, mediaType);
  });

  readonly isScrolled = this.#isScrolled.asReadonly();
  readonly isNavbarHidden = this.#isNavbarHidden.asReadonly();
  readonly searchExpanded = this.#searchExpanded.asReadonly();
  readonly searchQuery = this.#searchQuery.asReadonly();

  setScrolled(scrolled: boolean): void {
    this.#isScrolled.set(scrolled);
  }

  setNavbarHidden(hidden: boolean): void {
    this.#isNavbarHidden.set(hidden);
  }

  toggleSearch(): void {
    this.#searchExpanded.update((open) => !open);
  }

  openSearch(): void {
    this.#searchExpanded.set(true);
  }

  closeSearch(): void {
    this.#searchExpanded.set(false);
    this.#searchQuery.set('');
  }

  setSearchQuery(query: string): void {
    this.#searchQuery.set(query);
  }

  getMediaSwitchQueryParams(targetMediaType: MediaType): { category: string | null } {
    if (!this.isFeedPage()) {
      return { category: null };
    }

    const mapped = mapCategoryBetweenMediaTypes(this.activeCategory(), targetMediaType);
    return { category: getCategoryQueryParam(mapped, targetMediaType) };
  }

  private extractSnapshot(): RouteNavigationSnapshot {
    let current: ActivatedRouteSnapshot | null = this.router.routerState.snapshot.root;
    let mediaType: MediaType | null = null;
    let isFeedPage = false;
    let isProfilePage = false;
    let leaf: ActivatedRouteSnapshot = current;

    while (current) {
      leaf = current;
      const routeMediaType = current.data['mediaType'];
      if (typeof routeMediaType === 'number') {
        mediaType = routeMediaType as MediaType;
      }
      if (current.data['isFeedPage'] === true) {
        isFeedPage = true;
      }
      if (current.data['isProfilePage'] === true) {
        isProfilePage = true;
      }
      current = current.firstChild;
    }

    return {
      mediaType,
      isFeedPage,
      isProfilePage,
      rawCategory: leaf.queryParamMap.get('category'),
    };
  }
}
