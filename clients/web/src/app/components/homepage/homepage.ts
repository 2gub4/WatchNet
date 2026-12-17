import {
  Component,
  computed,
  effect,
  inject,
  input,
  untracked,
} from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { MediaTile } from '@components/media-tile/media-tile';
import {
  MEDIA_TYPE_LABEL_PL,
  MediaType,
  getMediaBrowseRoute,
} from '@models';
import { InfiniteScroll } from '@shared/directives/infinite-scroll.directive';
import { MediaFeedService } from '@shared/media-feed-service';

export type MovieCategory = 'discover' | 'popular' | 'top_rated' | 'now_playing' | 'upcoming';
export type TvCategory = 'discover' | 'popular' | 'top_rated' | 'on_the_air' | 'airing_today';
export type PersonCategory = 'popular';
export type FeedCategory = MovieCategory | TvCategory | PersonCategory;

export interface CategoryFilterOption<T extends FeedCategory = FeedCategory> {
  readonly key: T;
  readonly label: string;
}

const MOVIE_CATEGORY_FILTERS: readonly CategoryFilterOption<MovieCategory>[] = [
  { key: 'discover', label: 'Odkrywaj' },
  { key: 'popular', label: 'Popularne' },
  { key: 'top_rated', label: 'Najwyżej oceniane' },
  { key: 'now_playing', label: 'Teraz w kinach' },
  { key: 'upcoming', label: 'Nadchodzące' },
];

const TV_CATEGORY_FILTERS: readonly CategoryFilterOption<TvCategory>[] = [
  { key: 'discover', label: 'Odkrywaj' },
  { key: 'popular', label: 'Popularne' },
  { key: 'top_rated', label: 'Najwyżej oceniane' },
  { key: 'on_the_air', label: 'Na antenie' },
  { key: 'airing_today', label: 'Dzisiaj w TV' },
];

const PERSON_CATEGORY_FILTERS: readonly CategoryFilterOption<PersonCategory>[] = [
  { key: 'popular', label: 'Popularne' },
];

@Component({
  selector: 'wn-homepage',
  imports: [MediaTile, RouterLink, RouterLinkActive, InfiniteScroll],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {
  private readonly mediaFeed = inject(MediaFeedService);

  protected readonly moviesRoute = getMediaBrowseRoute(MediaType.Movie);
  protected readonly tvRoute = getMediaBrowseRoute(MediaType.TvSeries);

  readonly mediaType = input.required<MediaType>();

  protected readonly headingLabel = computed<string>(() => MEDIA_TYPE_LABEL_PL[this.mediaType()]);

  readonly availableCategories = computed<readonly CategoryFilterOption[]>(() => {
    switch (this.mediaType()) {
      case MediaType.Movie:
        return MOVIE_CATEGORY_FILTERS;
      case MediaType.TvSeries:
        return TV_CATEGORY_FILTERS;
      case MediaType.Person:
        return PERSON_CATEGORY_FILTERS;
    }
  });

  protected readonly defaultCategory = computed<FeedCategory>(
    () => this.availableCategories()[0].key,
  );

  readonly categoryParam = input<string | undefined>(undefined, { alias: 'category' });

  readonly category = computed<FeedCategory>(() => {
    const raw = this.categoryParam();
    const isValid = this.availableCategories().some((f) => f.key === raw);
    return isValid ? (raw as FeedCategory) : this.defaultCategory();
  });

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
