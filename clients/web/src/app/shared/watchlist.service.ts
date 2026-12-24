import { HttpClient, HttpContext, HttpErrorResponse } from '@angular/common/http';
import { Service, computed, effect, inject, signal, untracked } from '@angular/core';
import { SKIP_ERROR_TOAST } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import {
  ListType,
  MediaItemDto,
  MediaType,
  TmdbMediaPreviewDto,
  UserListDetailsDto,
  UserListSummaryDto,
} from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { toast } from 'ngx-sonner';
import { firstValueFrom } from 'rxjs';

@Service()
export class WatchlistService {
  private readonly http = inject(HttpClient);
  private readonly currentUser = inject(CurrentUserService);

  readonly #toWatchListId = signal<number | null>(null);
  readonly #itemKeys = signal<ReadonlySet<string>>(new Set());
  readonly #pendingKeys = signal<ReadonlySet<string>>(new Set());

  private loadedForUserId: string | null = null;
  private loadPromise: Promise<number | null> | null = null;

  readonly canUseWatchlist = computed<boolean>(
    () =>
      this.currentUser.isAuthenticated() &&
      this.currentUser.hasUser() &&
      this.currentUser.emailConfirmed(),
  );

  constructor() {
    effect(() => {
      const allowed = this.canUseWatchlist();
      const userId = this.currentUser.user()?.userInfo.id ?? null;

      untracked(() => {
        if (!allowed || !userId) {
          this.reset();
          return;
        }

        if (this.loadedForUserId !== userId && !this.loadPromise) {
          void this.ensureLoaded(userId);
        }
      });
    });
  }

  isInWatchlist(mediaType: MediaType, tmdbId: number): boolean {
    if (mediaType === MediaType.Person) return false;
    return this.#itemKeys().has(this.buildKey(mediaType, tmdbId));
  }

  isPending(mediaType: MediaType, tmdbId: number): boolean {
    return this.#pendingKeys().has(this.buildKey(mediaType, tmdbId));
  }

  async toggle(media: TmdbMediaPreviewDto, mediaType: MediaType): Promise<void> {
    if (mediaType === MediaType.Person || !this.canUseWatchlist()) return;

    const key = this.buildKey(mediaType, media.id);
    if (this.#pendingKeys().has(key)) return;

    const userId = this.currentUser.user()?.userInfo.id ?? null;
    if (!userId) return;

    this.setPending(key, true);

    try {
      const listId = await this.ensureLoaded(userId);
      if (listId === null) {
        toast.error('Nie znaleziono listy Do obejrzenia.');
        return;
      }

      const routeType = mediaType === MediaType.TvSeries ? 'tv' : 'movie';
      const url = `${environment.apiUrl}/user/lists/${listId}/items/${routeType}/${media.id}`;
      const context = new HttpContext().set(SKIP_ERROR_TOAST, true);
      const currentlyInList = this.#itemKeys().has(key);

      if (currentlyInList) {
        await firstValueFrom(this.http.delete(url, { context }));
        this.updateKey(key, false);
        toast.success('Usunięto z listy Do obejrzenia.');
      } else {
        const payload = this.buildMediaItemPayload(media, mediaType);
        await firstValueFrom(this.http.post(url, payload, { context }));
        this.updateKey(key, true);
        toast.success('Dodano do listy Do obejrzenia.');
      }
    } catch (error) {
      if (error instanceof HttpErrorResponse && error.status === 409) {
        const message = this.extractErrorText(error).toLowerCase();
        if (message.includes('watched')) {
          toast.info('Ta produkcja jest już na liście Obejrzane.');
          return;
        }
        if (message.includes('already in this list')) {
          this.updateKey(key, true);
          return;
        }
      }
      toast.error('Nie udało się zaktualizować listy Do obejrzenia.');
    } finally {
      this.setPending(key, false);
    }
  }

  private async ensureLoaded(userId: string): Promise<number | null> {
    if (this.loadedForUserId === userId && this.#toWatchListId() !== null) {
      return this.#toWatchListId();
    }

    if (this.loadPromise) {
      return this.loadPromise;
    }

    const request = this.fetchToWatchList(userId);
    this.loadPromise = request;

    try {
      return await request;
    } finally {
      if (this.loadPromise === request) {
        this.loadPromise = null;
      }
    }
  }

  private async fetchToWatchList(userId: string): Promise<number | null> {
    try {
      const context = new HttpContext().set(SKIP_ERROR_TOAST, true);
      const lists = await firstValueFrom(
        this.http.get<readonly UserListSummaryDto[]>(`${environment.apiUrl}/user/lists`, {
          context,
        }),
      );

      if (this.currentUser.user()?.userInfo.id !== userId) {
        return null;
      }

      const toWatch = lists.find((list) => list.type === ListType.ToWatch);
      if (!toWatch) {
        this.loadedForUserId = userId;
        this.#toWatchListId.set(null);
        this.#itemKeys.set(new Set());
        return null;
      }

      const details = await firstValueFrom(
        this.http.get<UserListDetailsDto>(`${environment.apiUrl}/user/lists/${toWatch.id}`, {
          context,
        }),
      );

      if (this.currentUser.user()?.userInfo.id !== userId) {
        return null;
      }

      const keys = new Set<string>(
        details.items.map((item) => this.buildKey(item.mediaType, item.tmdbId)),
      );

      this.loadedForUserId = userId;
      this.#toWatchListId.set(toWatch.id);
      this.#itemKeys.set(keys);
      return toWatch.id;
    } catch {
      return null;
    }
  }

  private reset(): void {
    this.loadedForUserId = null;
    this.loadPromise = null;
    this.#toWatchListId.set(null);
    this.#itemKeys.set(new Set());
    this.#pendingKeys.set(new Set());
  }

  private buildKey(mediaType: MediaType, tmdbId: number): string {
    return `${mediaType}:${tmdbId}`;
  }

  private updateKey(key: string, present: boolean): void {
    this.#itemKeys.update((prev) => {
      const next = new Set(prev);
      if (present) {
        next.add(key);
      } else {
        next.delete(key);
      }
      return next;
    });
  }

  private setPending(key: string, pending: boolean): void {
    this.#pendingKeys.update((prev) => {
      const next = new Set(prev);
      if (pending) {
        next.add(key);
      } else {
        next.delete(key);
      }
      return next;
    });
  }

  private buildMediaItemPayload(
    media: TmdbMediaPreviewDto,
    mediaType: MediaType,
  ): MediaItemDto {
    const title = (media.title ?? media.name ?? 'Bez tytułu').trim() || 'Bez tytułu';
    const rawDate = media.release_date ?? media.first_air_date ?? null;
    const releaseDate = rawDate && /^\d{4}-\d{2}-\d{2}$/.test(rawDate) ? rawDate : null;

    return {
      tmdbId: media.id,
      title,
      mediaType,
      originalTitle: media.original_title ?? media.original_name ?? null,
      posterPath: media.poster_path ?? null,
      backdropPath: media.backdrop_path ?? null,
      releaseDate,
    };
  }

  private extractErrorText(error: HttpErrorResponse): string {
    if (typeof error.error === 'string') return error.error;
    if (error.error && typeof error.error === 'object') {
      const detail = (error.error as { detail?: unknown; title?: unknown }).detail;
      if (typeof detail === 'string') return detail;
      const title = (error.error as { title?: unknown }).title;
      if (typeof title === 'string') return title;
    }
    return error.message ?? '';
  }
}
