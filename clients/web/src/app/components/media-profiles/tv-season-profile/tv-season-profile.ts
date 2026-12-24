import { DecimalPipe, NgOptimizedImage } from '@angular/common';
import { httpResource } from '@angular/common/http';
import {
  Component,
  computed,
  inject,
  input,
  linkedSignal,
  numberAttribute,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { environment } from '@env/environment';
import { TmdbCastMemberDto, TmdbTvEpisodeDto, TmdbTvSeasonDto, TvSeasonProfileDto } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { TmdbImageService } from '@shared/tmdb-image.service';
import { CastMemberTile } from '../cast-member-tile/cast-member-tile';
import {
  ProductionDetails,
  ProductionFact,
} from '../production-details/production-details';
import {
  DEFAULT_CAST_PREVIEW_LIMIT,
  LIMITED_ACCOUNT_TOOLTIP,
  extractYear,
  formatEpisodeCode,
  formatIsoDate,
  formatPolishPlural,
  formatRuntimeMinutes,
  sanitizeExternalUrl,
} from '../profile.utils';

interface SeasonNavigationState {
  readonly seriesName?: string;
  readonly seriesPosterPath?: string | null;
  readonly seriesBackdropPath?: string | null;
  readonly streamingLink?: string | null;
}

const INITIAL_EPISODES_LIMIT = 12;

@Component({
  imports: [
    RouterLink,
    NgOptimizedImage,
    DecimalPipe,
    CastMemberTile,
    ProductionDetails,
  ],
  selector: 'wn-tv-season-profile',
  styleUrls: [
    '../media-profiles.shared.css',
    '../media-profiles.sections.css',
    './tv-season-profile.css',
  ],
  templateUrl: './tv-season-profile.html',
})
export class TvSeasonProfile {
  private readonly router = inject(Router);
  private readonly tmdbImage = inject(TmdbImageService);
  private readonly currentUser = inject(CurrentUserService);

  private readonly navState = this.readNavigationState();

  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly seasonNumber = input<number, unknown>(-1, { transform: numberAttribute });

  protected readonly limitedTooltip = LIMITED_ACCOUNT_TOOLTIP;

  readonly userType = this.currentUser.userType;
  readonly isVisitor = computed<boolean>(() => this.userType() === 'visitor');
  readonly isLimited = computed<boolean>(() => this.userType() === 'limited');
  readonly isConfirmed = computed<boolean>(() => this.userType() === 'confirmed');

  readonly seasonData = httpResource<TvSeasonProfileDto>(() => {
    const seriesId = this.id();
    const seasonNum = this.seasonNumber();
    return seriesId > 0 && seasonNum >= 0
      ? `${environment.apiUrl}/tv-series/${seriesId}/seasons/${seasonNum}`
      : undefined;
  });

  readonly details = computed<TmdbTvSeasonDto | null>(
    () => this.seasonData.value()?.details ?? null,
  );

  readonly safeStreamingLink = computed<string | null>(() =>
    sanitizeExternalUrl(
      this.seasonData.value()?.streamingLink ?? this.navState.streamingLink ?? null,
    ),
  );

  readonly isEpisodesExpanded = linkedSignal({
    source: () => `${this.id()}:${this.seasonNumber()}`,
    computation: () => false,
  });

  readonly isCastExpanded = linkedSignal({
    source: () => `${this.id()}:${this.seasonNumber()}`,
    computation: () => false,
  });

  protected readonly seriesName = this.navState.seriesName ?? null;

  readonly backdropUrl = computed<string | null>(() => {
    const firstStill = this.details()?.episodes[0]?.still_path ?? null;
    const rawPath = this.navState.seriesBackdropPath ?? firstStill;
    return this.tmdbImage.getBackdropUrl(rawPath, 'backdropLarge');
  });

  readonly posterUrl = computed<string>(() =>
    this.tmdbImage.getPosterUrl(
      this.details()?.poster_path ?? this.navState.seriesPosterPath,
      'posterLarge',
    ),
  );

  readonly seasonBadgeLabel = computed<string>(() => {
    const num = this.details()?.season_number ?? this.seasonNumber();
    return num === 0 ? 'Odcinki specjalne' : `Sezon ${num}`;
  });

  readonly airYear = computed<string | null>(() =>
    extractYear(this.details()?.air_date),
  );

  readonly episodes = computed<readonly TmdbTvEpisodeDto[]>(() =>
    [...(this.details()?.episodes ?? [])].sort(
      (a, b) => a.episode_number - b.episode_number,
    ),
  );

  readonly episodesCountLabel = computed<string>(() =>
    formatPolishPlural(this.episodes().length, 'odcinek', 'odcinki', 'odcinków'),
  );

  readonly hasExpandableEpisodes = computed<boolean>(
    () => this.episodes().length > INITIAL_EPISODES_LIMIT,
  );

  readonly visibleEpisodes = computed<readonly TmdbTvEpisodeDto[]>(() => {
    const list = this.episodes();
    return this.isEpisodesExpanded() ? list : list.slice(0, INITIAL_EPISODES_LIMIT);
  });

  readonly tmdbScore = computed<number | null>(() => {
    const avg = this.details()?.vote_average ?? 0;
    return avg > 0 ? avg : null;
  });

  readonly allCast = computed<readonly TmdbCastMemberDto[]>(() =>
    [...(this.details()?.credits?.cast ?? [])].sort(
      (a, b) =>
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

  readonly seasonFacts = computed<readonly ProductionFact[]>(() => {
    const season = this.details();
    if (!season) return [];

    const facts: ProductionFact[] = [];

    if (season.air_date) {
      facts.push({
        label: 'Data premiery',
        value: formatIsoDate(season.air_date),
      });
    }

    facts.push({
      label: 'Liczba odcinków',
      value: String(season.episodes.length),
    });

    const totalMinutes = season.episodes.reduce(
      (sum, ep) => sum + (ep.runtime && ep.runtime > 0 ? ep.runtime : 0),
      0,
    );
    const totalFormatted = formatRuntimeMinutes(totalMinutes);
    if (totalFormatted) {
      facts.push({
        label: 'Łączny czas trwania',
        value: totalFormatted,
      });
    }

    return facts;
  });

  reloadSeason(): void {
    this.seasonData.reload();
  }

  toggleEpisodesExpanded(): void {
    this.isEpisodesExpanded.update((open) => !open);
  }

  toggleCastExpanded(): void {
    this.isCastExpanded.update((open) => !open);
  }

  protected episodeStillUrl(episode: TmdbTvEpisodeDto): string | null {
    return this.tmdbImage.getStillUrl(episode.still_path, 'stillMedium');
  }

  protected episodeCode(episode: TmdbTvEpisodeDto): string {
    return formatEpisodeCode(episode.season_number, episode.episode_number);
  }

  protected episodeAirDate(episode: TmdbTvEpisodeDto): string | null {
    return episode.air_date ? formatIsoDate(episode.air_date) : null;
  }

  protected episodeRuntime(episode: TmdbTvEpisodeDto): string | null {
    return formatRuntimeMinutes(episode.runtime);
  }

  private readNavigationState(): SeasonNavigationState {
    const routerState = this.router.currentNavigation()?.extras.state as
      | SeasonNavigationState
      | undefined;
    if (routerState) return routerState;

    if (typeof history !== 'undefined' && history.state && typeof history.state === 'object') {
      return history.state as SeasonNavigationState;
    }

    return {};
  }
}
