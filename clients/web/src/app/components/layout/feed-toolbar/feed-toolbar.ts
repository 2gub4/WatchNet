import {
  Component,
  ElementRef,
  afterRenderEffect,
  computed,
  inject,
  input,
  viewChild,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import {
  CategoryFilterOption,
  FeedCategory,
  MediaType,
  getCategoriesForMediaType,
  getCategoryQueryParam,
  getMediaBrowseRoute,
} from '@models';
import { NavigationContextService } from '@shared/navigation-context.service';

@Component({
  selector: 'wn-feed-toolbar',
  imports: [RouterLink],
  templateUrl: './feed-toolbar.html',
  styleUrl: './feed-toolbar.css',
})
export class FeedToolbar {
  private readonly navContext = inject(NavigationContextService);
  private readonly router = inject(Router);
  private readonly searchInput = viewChild<ElementRef<HTMLInputElement>>('searchInput');

  readonly variant = input<'standalone' | 'docked'>('standalone');
  readonly mediaTypeInput = input<MediaType | null>(null, { alias: 'mediaType' });
  readonly activeCategoryInput = input<FeedCategory | null>(null, { alias: 'activeCategory' });

  protected readonly resolvedMediaType = computed<MediaType>(
    () => this.mediaTypeInput() ?? this.navContext.activeMediaType() ?? MediaType.Movie,
  );

  protected readonly resolvedCategory = computed<FeedCategory>(
    () => this.activeCategoryInput() ?? this.navContext.activeCategory(),
  );

  protected readonly categories = computed<readonly CategoryFilterOption[]>(() =>
    getCategoriesForMediaType(this.resolvedMediaType()),
  );

  protected readonly browseRoute = computed<readonly [string]>(() =>
    getMediaBrowseRoute(this.resolvedMediaType()),
  );

  protected readonly searchExpanded = this.navContext.searchExpanded;
  protected readonly searchQuery = this.navContext.searchQuery;

  constructor() {
    afterRenderEffect({
      read: () => {
        if (!this.searchExpanded()) return;
        const el = this.searchInput()?.nativeElement;
        if (!el || el.offsetParent === null) return;
        if (document.activeElement !== el) {
          el.focus();
        }
      },
    });
  }

  protected categoryQueryParam(key: FeedCategory): string | null {
    return getCategoryQueryParam(key, this.resolvedMediaType());
  }

  protected toggleSearch(): void {
    this.navContext.toggleSearch();
  }

  protected onSearchInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.navContext.setSearchQuery(value);
  }

  protected onSearchKeydown(event: KeyboardEvent): void {
    if (event.key === 'Escape') {
      event.preventDefault();
      this.navContext.closeSearch();
      return;
    }

    if (event.key === 'Enter') {
      const trimmed = this.searchQuery().trim();
      if (trimmed.length >= 2) {
        event.preventDefault();
        void this.router.navigate(['/explore/search'], {
          queryParams: { q: trimmed },
        });
      }
    }
  }

  protected closeSearch(): void {
    this.navContext.closeSearch();
  }
}
