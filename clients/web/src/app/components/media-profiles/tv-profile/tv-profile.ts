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
  OmdbRatingsDto,
  RatingDto,
  TmdbCastMemberDto,
  TmdbCreatedByDto,
  TmdbNetworkDto,
  TmdbTvSeasonSummaryDto,
  TmdbTvSeriesDto,
  TvSeriesProfileDto,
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
  formatEpisodeCode,
  formatIsoDate,
  formatPolishNumber,
  formatPolishPlural,
  sanitizeExternalUrl,
  translateTvStatusPl,
  translateTvTypePl,
} from '../profile.utils';
import { Rating } from '../rating/rating';
import { RatingDisplay } from '../rating-display/rating-display';
import {
  RatingsSummary,
  WatchNetRatingSummary,
} from '../ratings-summary/ratings-summary';
import { TvSeasonTile } from '../tv-season-tile/tv-season-tile';
import { WatchProviders } from '../watch-providers/watch-providers';

const INITIAL_SEASONS_LIMIT = 10;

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
    CastMemberTile,
    TvSeasonTile,
  ],
  selector: 'wn-tv-profile',
  styleUrls: [
    '../media-profiles.shared.css',
    '../media-profiles.sections.css',
    './tv-profile.css',
  ],
  templateUrl: './tv-profile.html',
})
export class TvProfile {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.TvSeries);

  protected readonly userTypes: readonly UserType[] = USER_TYPES;
  readonly userType = signal<UserType>('confirmed');

  protected readonly limitedTooltip = LIMITED_ACCOUNT_TOOLTIP;
  protected readonly missingRatingTooltip = MISSING_RATING_TOOLTIP;

  readonly profileData = httpResource<TvSeriesProfileDto>(() => {
    const seriesId = this.id();
    return seriesId > 0 ? `${environment.apiUrl}/tv-series/${seriesId}` : undefined;
  });

  readonly details = computed<TmdbTvSeriesDto | null>(
    () => this.profileData.value()?.details ?? null,
  );

  readonly containingListIds = linkedSignal<readonly number[]>(
    () => this.profileData.value()?.containingLists ?? [],
  );

  readonly omdbRatings = computed<OmdbRatingsDto | null>(
    () => this.profileData.value()?.omdbRatings ?? null,
  );

  readonly userRating = linkedSignal<RatingDto | null>(
    () => this.profileData.value()?.userRating ?? null,
  );

  readonly communityRatings = computed<readonly RatingDto[]>(
    () => this.profileData.value()?.watchNetRatings ?? [],
  );

  readonly isOpinionEditorOpen = linkedSignal<boolean>(() => this.userRating() === null);

  readonly isSeasonsExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly isCastExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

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

  readonly airYearsSpan = computed<string | null>(() => {
    const tv = this.details();
    if (!tv) return null;
    const firstYear = extractYear(tv.first_air_date);
    if (!firstYear) return null;

    const lastYear = extractYear(tv.last_air_date);
    const isFinished = tv.status === 'Ended' || tv.status === 'Canceled';

    if (isFinished) {
      return lastYear && lastYear !== firstYear ? `${firstYear}–${lastYear}` : firstYear;
    }

    return `${firstYear}–obecnie`;
  });

  readonly showOriginalTitle = computed<boolean>(() => {
    const tv = this.details();
    if (!tv) return false;
    return Boolean(
      tv.original_name &&
        tv.original_name.trim().toLowerCase() !== tv.name.trim().toLowerCase(),
    );
  });

  readonly genresLine = computed<string>(() =>
    (this.details()?.genres ?? []).map((g) => g.name).join(', '),
  );

  readonly tagline = computed<string | null>(() => {
    const raw = this.details()?.tagline?.trim();
    return raw && raw.length > 0 ? raw : null;
  });

  readonly seasonsCountLabel = computed<string | null>(() => {
    const count = this.details()?.number_of_seasons ?? 0;
    return count > 0 ? formatPolishPlural(count, 'sezon', 'sezony', 'sezonów') : null;
  });

  readonly episodesCountLabel = computed<string | null>(() => {
    const count = this.details()?.number_of_episodes ?? 0;
    return count > 0 ? `${count} odc.` : null;
  });

  readonly createdByList = computed<readonly TmdbCreatedByDto[]>(() =>
    (this.details()?.created_by ?? []).filter(
      (item): item is TmdbCreatedByDto => item !== null,
    ),
  );

  readonly orderedSeasons = computed<readonly TmdbTvSeasonSummaryDto[]>(() => {
    const raw = this.details()?.seasons ?? [];
    const regular = raw
      .filter((s) => s.season_number > 0)
      .sort((a, b) => a.season_number - b.season_number);
    const specials = raw.filter((s) => s.season_number === 0);
    return [...regular, ...specials];
  });

  readonly hasExpandableSeasons = computed<boolean>(
    () => this.orderedSeasons().length > INITIAL_SEASONS_LIMIT,
  );

  readonly visibleSeasons = computed<readonly TmdbTvSeasonSummaryDto[]>(() => {
    const list = this.orderedSeasons();
    return this.isSeasonsExpanded() ? list : list.slice(0, INITIAL_SEASONS_LIMIT);
  });

  readonly allCast = computed<readonly TmdbCastMemberDto[]>(() =>
    [...(this.details()?.aggregate_credits?.cast ?? [])].sort(
      (a, b) =>
        (b.total_episode_count ?? 0) - (a.total_episode_count ?? 0) ||
        (a.order ?? Number.MAX_SAFE_INTEGER) - (b.order ?? Number.MAX_SAFE_INTEGER) ||
        b.popularity - a.popularity,
    ),
  );

  readonly hasExpandableCast = computed<boolean>(
    () => this.allCast().length > DEFAULT_CAST_PREVIEW_LIMIT,
  );

  readonly castPreview = computed<readonly TmdbCastMemberDto[]>(() => {
    const list = this.allCast();
    return this.isCastExpanded() ? list : list.slice(0, DEFAULT_CAST_PREVIEW_LIMIT);
  });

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
    const tv = this.details();
    if (!tv) return [];

    const facts: ProductionFact[] = [];

    if (tv.status) {
      facts.push({
        label: 'Status',
        value: translateTvStatusPl(tv.status),
      });
    }

    const tvType = translateTvTypePl(tv.type);
    if (tvType) {
      facts.push({
        label: 'Typ serialu',
        value: tvType,
      });
    }

    if (typeof tv.in_production === 'boolean') {
      facts.push({
        label: 'W produkcji',
        value: tv.in_production ? 'Tak' : 'Nie',
      });
    }

    if (tv.first_air_date) {
      facts.push({
        label: 'Pierwsza emisja',
        value: formatIsoDate(tv.first_air_date),
      });
    }

    if (tv.last_air_date) {
      facts.push({
        label: 'Ostatnia emisja',
        value: formatIsoDate(tv.last_air_date),
      });
    }

    if (tv.number_of_seasons > 0 || tv.number_of_episodes > 0) {
      facts.push({
        label: 'Sezony / odcinki',
        value: `${tv.number_of_seasons} / ${tv.number_of_episodes}`,
      });
    }

    if (tv.last_episode_to_air !== null) {
      const lastEp = tv.last_episode_to_air;
      facts.push({
        label: 'Ostatni odcinek',
        value: `${formatEpisodeCode(lastEp.season_number, lastEp.episode_number)} · ${lastEp.name}`,
      });
    }

    if (tv.next_episode_to_air !== null) {
      const nextEp = tv.next_episode_to_air;
      const datePart = nextEp.air_date ? ` (${formatIsoDate(nextEp.air_date)})` : '';
      facts.push({
        label: 'Następny odcinek',
        value: `${formatEpisodeCode(nextEp.season_number, nextEp.episode_number)}${datePart}`,
      });
    }

    const networks = (tv.networks ?? [])
      .filter((n): n is TmdbNetworkDto => Boolean(n?.name))
      .map((n) => n.name);
    if (networks.length > 0) {
      facts.push({
        label: 'Stacja / platforma',
        value: networks.join(', '),
      });
    }

    if (tv.original_language) {
      facts.push({
        label: 'Język oryginału',
        value: tv.original_language,
        uppercase: true,
      });
    }

    const countries = tv.origin_country.filter((c): c is string => Boolean(c));
    if (countries.length > 0) {
      facts.push({
        label: 'Kraj produkcji',
        value: countries.join(', '),
      });
    }

    const formattedVotes = formatPolishNumber(tv.vote_count);
    if (formattedVotes) {
      facts.push({
        label: 'Głosy TMDB',
        value: formattedVotes,
      });
    }

    if (tv.popularity && tv.popularity > 0) {
      facts.push({
        label: 'Popularność TMDB',
        value: tv.popularity.toFixed(1),
      });
    }

    if (tv.imdbId) {
      facts.push({
        label: 'IMDb ID',
        value: tv.imdbId,
        href: `https://www.imdb.com/title/${tv.imdbId}`,
      });
    }

    const homepage = sanitizeExternalUrl(tv.homepage);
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

  setUserType(type: UserType): void {
    this.userType.set(type);
  }

  reloadProfile(): void {
    this.profileData.reload();
  }

  toggleSeasonsExpanded(): void {
    this.isSeasonsExpanded.update((open) => !open);
  }

  toggleCastExpanded(): void {
    this.isCastExpanded.update((open) => !open);
  }

  toggleSystemList(listId: number): void {
    if (!this.isConfirmed()) return;

    this.containingListIds.update((current) => {
      const exists = current.includes(listId);
      if (exists) {
        return current.filter((id) => id !== listId);
      }

      if (listId === SYSTEM_LIST_IDS.watched) {
        return [...current.filter((id) => id !== SYSTEM_LIST_IDS.toWatch), listId];
      }

      return [...current, listId];
    });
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
