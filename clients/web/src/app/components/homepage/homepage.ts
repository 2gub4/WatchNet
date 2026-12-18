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
  getCategoriesForMediaType,
  resolveCategoryForMediaType,
} from '@models';
import { InfiniteScroll } from '@shared/directives/infinite-scroll.directive';
import { MediaFeedService } from '@shared/media-feed-service';
import { NavigationContextService } from '@shared/navigation-context.service';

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
}
