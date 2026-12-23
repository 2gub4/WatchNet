import { NgOptimizedImage } from '@angular/common';
import { httpResource } from '@angular/common/http';
import {
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  numberAttribute,
  signal,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { environment } from '@env/environment';
import {
  CreateRatingDto,
  MediaType,
  MovieProfileDto,
  OmdbRatingsDto,
  RatingDto,
  TmdbCastMemberDto,
  TmdbMovieDto,
} from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';
import { CastMemberTile } from '../cast-member-tile/cast-member-tile';
import { Creators } from '../creators/creators';
import {
  ProductionDetails,
  ProductionFact,
} from '../production-details/production-details';
import {
  DEFAULT_CAST_PREVIEW_LIMIT,
  LIMITED_ACCOUNT_TOOLTIP,
  MISSING_RATING_TOOLTIP,
  SYSTEM_LIST_IDS,
  USER_TYPES,
  UserType,
  extractYear,
  formatIsoDate,
  formatPolishNumber,
  formatRuntimeMinutes,
  formatUsdAmount,
  sanitizeExternalUrl,
  translateMovieStatusPl,
} from '../profile.utils';
import { Rating } from '../rating/rating';
import { RatingDisplay } from '../rating-display/rating-display';
import {
  RatingsSummary,
  WatchNetRatingSummary,
} from '../ratings-summary/ratings-summary';
import { WatchProviders } from '../watch-providers/watch-providers';

export type { UserType };

@Component({
  imports: [
    RouterLink,
    NgOptimizedImage,
    Rating,
    RatingDisplay,
    Creators,
    RatingsSummary,
    ProductionDetails,
    WatchProviders,
    CastMemberTile
  ],
  selector: 'wn-movie-profile',
  styleUrls: [
    '../media-profiles.shared.css',
    '../media-profiles.sections.css',
    './movie-profile.css',
  ],
  templateUrl: './movie-profile.html',
})
export class MovieProfile {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.Movie);

  protected readonly userTypes: readonly UserType[] = USER_TYPES;
  readonly userType = signal<UserType>('confirmed');

  protected readonly limitedTooltip = LIMITED_ACCOUNT_TOOLTIP;
  protected readonly missingRatingTooltip = MISSING_RATING_TOOLTIP;
  protected readonly castInitialLimit = DEFAULT_CAST_PREVIEW_LIMIT;

  readonly profileData = httpResource<MovieProfileDto>(() => {
    const movieId = this.id();
    return movieId > 0 ? `${environment.apiUrl}/movie/${movieId}` : undefined;
  });

  readonly details = computed<TmdbMovieDto | null>(
    () => this.profileData.value()?.details ?? null,
  );

  readonly containingListIds = linkedSignal<readonly number[]>(
    () => this.profileData.value()?.containingLists ?? [],
  );

  readonly omdbRatings = computed<OmdbRatingsDto | null>(
    () => this.profileData.value()?.omdbRatings ?? null,
  );

  readonly userRating = linkedSignal<RatingDto | null>(
    () =>
      this.profileData.value()?.userRating ?? null
  );

  readonly communityRatings = computed<readonly RatingDto[]>(() => {
    const live = this.profileData.value()?.watchNetRatings;
    return live && live.length > 0
      ? live : [];
  });

  readonly isOpinionEditorOpen = linkedSignal<boolean>(() => this.userRating() === null);

  readonly isVisitor = computed<boolean>(() => this.userType() === 'visitor');
  readonly isLimited = computed<boolean>(() => this.userType() === 'limited');
  readonly isConfirmed = computed<boolean>(() => this.userType() === 'confirmed');

  readonly shouldShowOpinionBox = computed<boolean>(() => {
    if (this.isVisitor()) return false;
    if (this.isLimited()) return true;
    return this.userRating() === null || this.isOpinionEditorOpen();
  });

  readonly backdropUrl = computed<string | null>(() =>
    this.tmdbImage.getBackdropUrl(this.details()?.backdrop_path, 'backdropLarge'),
  );

  readonly posterUrl = computed<string>(() =>
    this.tmdbImage.getPosterUrl(this.details()?.poster_path, 'posterLarge'),
  );

  readonly releaseYear = computed<string | null>(() => {
    const movie = this.details();
    if (!movie) return null;
    return extractYear(movie.release_date ?? movie.polishReleaseDate);
  });

  readonly showOriginalTitle = computed<boolean>(() => {
    const movie = this.details();
    if (!movie) return false;
    const { title, original_title } = movie;
    return Boolean(
      original_title && original_title.trim().toLowerCase() !== title.trim().toLowerCase(),
    );
  });

  readonly formattedRuntime = computed<string | null>(() =>
    formatRuntimeMinutes(this.details()?.runtime),
  );

  readonly tagline = computed<string | null>(() => {
    const raw = this.details()?.tagline?.trim();
    return raw && raw.length > 0 ? raw : null;
  });

  readonly genresLine = computed<string>(() =>
    (this.details()?.genres ?? []).map((g) => g.name).join(', '),
  );

  readonly watchNetRatingStats = computed<WatchNetRatingSummary | null>(() => {
    const scores: number[] = [];
    const own = this.userRating();
    if (own) {
      scores.push(own.overallScore);
    }
    for (const r of this.communityRatings()) {
      scores.push(r.overallScore);
    }
    if (scores.length === 0) return null;
    const sum = scores.reduce((acc, s) => acc + s, 0);
    return {
      average: sum / scores.length,
      count: scores.length,
    };
  });

  readonly tmdbScore = computed<number | null>(() => {
    const avg = this.details()?.vote_average ?? 0;
    return avg > 0 ? avg : null;
  });

  readonly safeStreamingLink = computed<string | null>(() =>
    sanitizeExternalUrl(this.profileData.value()?.streamingLink, true),
  );

  readonly productionFacts = computed<readonly ProductionFact[]>(() => {
    const movie = this.details();
    if (!movie) return [];

    const facts: ProductionFact[] = [];

    if (movie.status) {
      facts.push({
        label: 'Status',
        value: translateMovieStatusPl(movie.status),
      });
    }

    if (movie.release_date) {
      facts.push({
        label: 'Premiera światowa',
        value: formatIsoDate(movie.release_date),
      });
    }

    if (movie.polishReleaseDate) {
      facts.push({
        label: 'Premiera w Polsce',
        value: formatIsoDate(movie.polishReleaseDate),
      });
    }

    const formattedBudget = formatUsdAmount(movie.budget);
    if (formattedBudget) {
      facts.push({
        label: 'Budżet',
        value: formattedBudget,
      });
    }

    const formattedRevenue = formatUsdAmount(movie.revenue);
    if (formattedRevenue) {
      facts.push({
        label: 'Przychód (Box office)',
        value: formattedRevenue,
      });
    }

    const formattedVotes = formatPolishNumber(movie.vote_count);
    if (formattedVotes) {
      facts.push({
        label: 'Głosy TMDB',
        value: formattedVotes,
      });
    }

    if (movie.popularity && movie.popularity > 0) {
      facts.push({
        label: 'Popularność TMDB',
        value: movie.popularity.toFixed(1),
      });
    }

    if (movie.original_language) {
      facts.push({
        label: 'Język oryginału',
        value: movie.original_language,
        uppercase: true,
      });
    }

    const countries = movie.origin_country.filter((c): c is string => Boolean(c));
    if (countries.length > 0) {
      facts.push({
        label: 'Kraj produkcji',
        value: countries.join(', '),
      });
    }

    if (movie.imdb_id) {
      facts.push({
        label: 'IMDb ID',
        value: movie.imdb_id,
        href: `https://www.imdb.com/title/${movie.imdb_id}`,
      });
    }

    const homepage = sanitizeExternalUrl(movie.homepage);
    if (homepage) {
      facts.push({
        label: 'Strona oficjalna',
        value: 'Otwórz witrynę',
        href: homepage,
      });
    }

    return facts;
  });

  readonly isFavorite = computed<boolean>(() =>
    this.containingListIds().includes(SYSTEM_LIST_IDS.favorites),
  );
  readonly isWatched = computed<boolean>(() =>
    this.containingListIds().includes(SYSTEM_LIST_IDS.watched),
  );
  readonly isToWatch = computed<boolean>(() =>
    this.containingListIds().includes(SYSTEM_LIST_IDS.toWatch),
  );

  readonly allCast = computed<readonly TmdbCastMemberDto[]>(() =>
    [...(this.details()?.credits?.cast ?? [])].sort(
      (a, b) =>
        (a.order ?? Number.MAX_SAFE_INTEGER) - (b.order ?? Number.MAX_SAFE_INTEGER) ||
        b.popularity - a.popularity,
    ),
  );

  readonly isCastExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly hasExpandableCast = computed<boolean>(
    () => this.allCast().length > this.castInitialLimit,
  );

  readonly castPreview = computed<readonly TmdbCastMemberDto[]>(() => {
    const list = this.allCast();
    return this.isCastExpanded() ? list : list.slice(0, this.castInitialLimit);
  });

  toggleCastExpanded(): void {
    this.isCastExpanded.update((open) => !open);
  }

  setUserType(type: UserType): void {
    this.userType.set(type);
  }

  reloadProfile(): void {
    this.profileData.reload();
  }

  openOpinionEditor(): void {
    if (!this.isConfirmed()) return;
    this.isOpinionEditorOpen.set(true);
  }

  cancelOpinionEdit(): void {
    if (this.userRating() === null) return;
    this.isOpinionEditorOpen.set(false);
  }

  onRatingSaved(payload: CreateRatingDto): void {
    if (!this.isConfirmed()) return;

    const existing = this.userRating();
    const nowIso = new Date().toISOString();

    this.userRating.set({
      id: existing?.id ?? 999,
      userName: existing?.userName ?? 'jakub_dev',
      overallScore: payload.overallScore,
      comment: payload.comment ?? null,
      createdAt: existing?.createdAt ?? nowIso,
      updatedAt: existing ? nowIso : null,
      subscores: payload.subscores ?? [],
    });

    this.isOpinionEditorOpen.set(false);
  }

  deleteUserOpinion(): void {
    if (!this.isConfirmed()) return;
    this.userRating.set(null);
    this.isOpinionEditorOpen.set(true);
  }
}
