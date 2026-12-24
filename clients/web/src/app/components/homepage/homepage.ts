import {
  Component,
  computed,
  effect,
  inject,
  input,
  untracked,
} from '@angular/core';
import { FeedToolbar } from '@components/layout/feed-toolbar/feed-toolbar';
import { MediaTile } from '@components/media-tile/media-tile';
import {
  CategoryFilterOption,
  FeedCategory,
  MediaType,
  TmdbMediaPreviewDto,
  getCategoriesForMediaType,
  resolveCategoryForMediaType,
} from '@models';
import { InfiniteScroll } from '@shared/directives/infinite-scroll.directive';
import { MediaFeedService } from '@shared/media-feed-service';
import { NavigationContextService } from '@shared/navigation-context.service';
import { WatchlistService } from '@shared/watchlist.service';

export type {
  CategoryFilterOption,
  FeedCategory,
  MovieCategory,
  PersonCategory,
  TvCategory,
} from '@models';

@Component({
  selector: 'wn-homepage',
  imports: [MediaTile, FeedToolbar, InfiniteScroll],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {
  private readonly mediaFeed = inject(MediaFeedService);
  private readonly navContext = inject(NavigationContextService);
  private readonly watchlist = inject(WatchlistService);

  readonly mediaType = input.required<MediaType>();
  readonly categoryParam = input<string | undefined>(undefined, { alias: 'category' });

  readonly availableCategories = computed<readonly CategoryFilterOption[]>(() =>
    getCategoriesForMediaType(this.mediaType()),
  );

  readonly category = computed<FeedCategory>(() =>
    resolveCategoryForMediaType(this.categoryParam(), this.mediaType()),
  );

  readonly endpoint = computed(() => {
    const type = this.mediaType();
    const cat = this.category();

    switch (type) {
      case MediaType.Movie:
        return cat === 'discover' ? 'discover/movie' : `movies/${cat}`;
      case MediaType.TvSeries:
        return cat === 'discover' ? 'discover/tv' : `tv-series/${cat}`;
      case MediaType.Person:
        return `people/${cat}`;
    }
  });

  readonly feed = computed(() => this.mediaFeed.getFeed(this.endpoint()));

  protected readonly isToolbarDocked = this.navContext.isScrolled;

  protected readonly showWatchlistOnTiles = computed<boolean>(
    () => this.watchlist.canUseWatchlist() && this.mediaType() !== MediaType.Person,
  );

  protected readonly canLoadMore = computed(() => {
    const state = this.feed();
    return (
      !state.isLoading &&
      !state.error &&
      state.page > 0 &&
      state.page < state.totalPages
    );
  });

  constructor() {
    effect(() => {
      const endpoint = this.endpoint();
      untracked(() => void this.mediaFeed.initialLoading(endpoint));
    });
  }

  protected loadMore(): void {
    void this.mediaFeed.loadNextPage(this.endpoint());
  }

  protected isInWatchlist(tmdbId: number): boolean {
    return this.watchlist.isInWatchlist(this.mediaType(), tmdbId);
  }

  protected isWatchlistPending(tmdbId: number): boolean {
    return this.watchlist.isPending(this.mediaType(), tmdbId);
  }

  protected toggleWatchlist(item: TmdbMediaPreviewDto): void {
    void this.watchlist.toggle(item, this.mediaType());
  }
}
