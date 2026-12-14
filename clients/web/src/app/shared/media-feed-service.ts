import { HttpClient } from '@angular/common/http';
import { Service, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { environment } from '@env/environment';
import { TmdbMediaPreviewDto, TmdbResultsPageDto } from '@models';

export interface FeedState {
  readonly items: readonly TmdbMediaPreviewDto[];
  readonly page: number;
  readonly totalPages: number;
  readonly isLoading: boolean;
  readonly error: string | null;
}

const EMPTY_FEED: FeedState = {
  items: [],
  page: 0,
  totalPages: 1,
  isLoading: false,
  error: null,
};

@Service()
export class MediaFeedService {
  
  private readonly http = inject(HttpClient); 

  readonly #cache = signal<Record<string, FeedState>>({});

  getFeed(endpoint: string): FeedState {
    return this.#cache()[endpoint] ?? EMPTY_FEED;
  }

  async initialLoading(endpoint: string): Promise<void> {
    if (this.getFeed(endpoint).items.length > 0) return;
    await this.loadNextPage(endpoint);
  }

  async loadNextPage(endpoint: string): Promise<void> {
    const currentFeed: FeedState = this.getFeed(endpoint);
    if (currentFeed.isLoading || 
      (currentFeed.page > 0 && 
        currentFeed.page >= currentFeed.totalPages
      )
    ) return;

    const nextPage = currentFeed.page + 1;
    this.patchFeed(endpoint, { isLoading: true, error: null });

    try {
      const res = await firstValueFrom(
        this.http.get<TmdbResultsPageDto>(
          `${environment.apiUrl}/${endpoint}`, {
            params: { page: nextPage }, 
          }
        )
      )

      const existingIds = new Set(currentFeed.items.map((m) => m.id));

      const newItems = res.results.filter(
        (m): m is TmdbMediaPreviewDto => m !== null &&
          !existingIds.has(m.id)
      );

      this.patchFeed(endpoint,
        {
          items: [...currentFeed.items, ...newItems],
          page: res.page,
          totalPages: res.total_pages,
          isLoading: false,
        }
      )
    } catch {
      this.patchFeed(endpoint, {
          isLoading: false,
          error: "Nie udało się załadować kolejnej strony"
        }
      );
    }
  }

  private patchFeed(endpoint: string, changes: Partial<FeedState>): void {
    this.#cache.update((map) => ({
        ...map,
        [endpoint]: { ...this.getFeed(endpoint), ...changes }
      })
    );
  }

  clearCache(): void {
    this.#cache.set({});
  }

}