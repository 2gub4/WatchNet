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
import { MediaFeedService } from '@shared/media-feed-service';
import { InfiniteScroll } from '../../shared/directives/infinite-scroll.directive';

export type MovieCategory = 'discover' | 'popular' | 'top_rated' | 'now_playing' | 'upcoming';
export type TvCategory = 'discover' | 'popular' | 'top_rated' | 'on_the_air' | 'airing_today';
export type FeedCategory = MovieCategory | TvCategory;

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

@Component({
  selector: 'wn-homepage',
  imports: [MediaTile, RouterLink, RouterLinkActive, InfiniteScroll],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {

  private readonly mediaFeed = inject(MediaFeedService);

  readonly mediaType = input.required<'movie' | 'tv'>();

  readonly availableCategories = computed<readonly CategoryFilterOption[]>(() =>
    this.mediaType() === 'movie' ? MOVIE_CATEGORY_FILTERS : TV_CATEGORY_FILTERS,
  );

  readonly categoryParam = input<string | undefined>(undefined, { alias: 'category' });

  readonly category = computed<FeedCategory>(() => {
    const raw = this.categoryParam();
    const isValid = this.availableCategories().some((f) => f.key === raw);
    return isValid ? (raw as FeedCategory) : 'discover';
  });

  readonly endpoint = computed(() => {
    const type = this.mediaType();
    const cat = this.category();

    if (cat === 'discover') {
      return `discover/${type}`;
    }

    return type === 'movie' ? `movies/${cat}` : `tv-series/${cat}`;
  });

  readonly feed = computed(() => this.mediaFeed.getFeed(this.endpoint()));

  protected readonly canLoadMore = computed(() => {
    const state = this.feed();
    return !state.isLoading && 
      !state.error && 
      state.page > 0 && 
      state.page < state.totalPages;
  });

  constructor() {
    effect(() => {
      const endpoint = this.endpoint();
      untracked(() => void this.mediaFeed.initialLoading(endpoint));
    });
  }

  protected loadMore(): void {
    this.mediaFeed.loadNextPage(this.endpoint());
  }
  
}
