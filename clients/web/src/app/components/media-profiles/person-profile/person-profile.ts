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
  Gender,
  MediaType,
  PersonProfileDto,
  TmdbMediaPreviewDto,
  TmdbPersonCastCreditDto,
  TmdbPersonCrewCreditDto,
  TmdbPersonDto,
  getMediaProfileRoute,
  parseMediaType,
} from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';
import { MediaTile } from '../../media-tile/media-tile';
import {
  ProductionDetails,
  ProductionFact,
} from '../production-details/production-details';
import {
  LIMITED_ACCOUNT_TOOLTIP,
  USER_TYPES,
  UserType,
  calculateAge,
  extractYear,
  formatIsoDate,
  formatPolishPlural,
  sanitizeExternalUrl,
  translateDepartmentPl,
  translateGenderPl,
} from '../profile.utils';

export type PersonCreditSectionKind = 'movies' | 'tv' | 'productions';
export type PersonCreditsSortMode = 'newest' | 'popular';

export interface PersonCreditTileItem {
  readonly key: string;
  readonly id: number;
  readonly mediaType: MediaType;
  readonly preview: TmdbMediaPreviewDto;
  readonly title: string;
  readonly roleLabel: string | null;
  readonly year: string | null;
  readonly mediaBadge?: string;
}

export interface PersonCreditSection {
  readonly kind: PersonCreditSectionKind;
  readonly headingId: string;
  readonly heading: string;
  readonly counterLabel: string;
  readonly totalCount: number;
  readonly visibleItems: readonly PersonCreditTileItem[];
  readonly hasExpandable: boolean;
  readonly isExpanded: boolean;
  readonly collapseLabel: string;
  readonly expandLabel: string;
}

interface NormalizedPersonCredit {
  readonly tile: PersonCreditTileItem;
  readonly rawDate: string | null;
  readonly popularity: number;
  readonly voteAverage: number;
  readonly voteCount: number;
  readonly order?: number;
  readonly episodeCount?: number;
  readonly hasPoster: boolean;
  readonly isSelfAppearance: boolean;
  readonly isUncredited: boolean;
}

const KNOWN_FOR_LIMIT = 5;
const INITIAL_ACTOR_CREDITS_LIMIT = 10;
const INITIAL_PRODUCTION_CREDITS_LIMIT = 5;
const BIOGRAPHY_COLLAPSE_THRESHOLD = 650;
const MAX_DISPLAYED_ALIASES = 4;

const EXCLUDED_TV_PROGRAM_GENRE_IDS = new Set<number>([10763, 10764, 10767]);
const SELF_ROLE_PATTERN =
  /\b(self|himself|herself|themselves|archive footage|archival footage|archive sound)\b|on sam|ona sama/i;
const UNCREDITED_PATTERN = /\b(uncredited|niewymienion[ya])\b/i;
const LATIN_SCRIPT_PATTERN = /^[\p{Script=Latin}\p{Number}\s.'’"(),-]+$/u;

@Component({
  imports: [NgOptimizedImage, RouterLink, MediaTile, ProductionDetails],
  selector: 'wn-person-profile',
  styleUrls: [
    '../media-profiles.shared.css',
    '../media-profiles.sections.css',
    './person-profile.css',
  ],
  templateUrl: './person-profile.html',
})
export class PersonProfile {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.Person);

  protected readonly userTypes: readonly UserType[] = USER_TYPES;
  readonly userType = signal<UserType>('confirmed');

  protected readonly limitedTooltip = LIMITED_ACCOUNT_TOOLTIP;

  readonly creditsSort = signal<PersonCreditsSortMode>('newest');

  readonly profileData = httpResource<PersonProfileDto>(() => {
    const personId = this.id();
    return personId > 0 ? `${environment.apiUrl}/person/${personId}` : undefined;
  });

  readonly details = computed<TmdbPersonDto | null>(
    () => this.profileData.value()?.details ?? null,
  );

  readonly isFollowedCreator = linkedSignal<boolean>(
    () => (this.profileData.value()?.containingLists?.length ?? 0) > 0,
  );

  readonly isBioExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly isMoviesExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly isTvExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly isProductionsExpanded = linkedSignal({
    source: this.id,
    computation: () => false,
  });

  readonly isVisitor = computed<boolean>(() => this.userType() === 'visitor');
  readonly isLimited = computed<boolean>(() => this.userType() === 'limited');
  readonly isConfirmed = computed<boolean>(() => this.userType() === 'confirmed');

  readonly personName = computed<string>(
    () => this.details()?.name?.trim() || 'Nieznana osoba',
  );

  readonly knownForHeading = computed<string>(() =>
    this.details()?.gender === Gender.Female ? 'Znana z' : 'Znany z',
  );

  readonly portraitUrl = computed<string>(() =>
    this.tmdbImage.getProfileUrl(this.details()?.profile_path, 'profileLarge'),
  );

  readonly backdropUrl = computed<string | null>(() =>
    this.tmdbImage.getImageUrl(this.details()?.profile_path, 'profileLarge'),
  );

  readonly departmentLabel = computed<string | null>(() =>
    translateDepartmentPl(this.details()?.known_for_department),
  );

  readonly lifespanMeta = computed<string | null>(() => {
    const person = this.details();
    if (!person?.birthday) return null;

    const birthFormatted = formatIsoDate(person.birthday);
    if (person.deathday) {
      const deathFormatted = formatIsoDate(person.deathday);
      const deathAge = calculateAge(person.birthday, person.deathday);
      return deathAge !== null
        ? `${birthFormatted} – ${deathFormatted} (${deathAge} l.)`
        : `${birthFormatted} – ${deathFormatted}`;
    }

    const currentAge = calculateAge(person.birthday);
    return currentAge !== null
      ? `${birthFormatted} (${formatPolishPlural(currentAge, 'rok', 'lata', 'lat')})`
      : birthFormatted;
  });

  readonly fullBiography = computed<string | null>(() => {
    const raw = this.details()?.biography?.trim();
    return raw && raw.length > 0 ? raw : null;
  });

  readonly hasExpandableBio = computed<boolean>(
    () => (this.fullBiography()?.length ?? 0) > BIOGRAPHY_COLLAPSE_THRESHOLD,
  );

  readonly displayedBiography = computed<string | null>(() => {
    const bio = this.fullBiography();
    if (!bio) return null;
    if (!this.hasExpandableBio() || this.isBioExpanded()) return bio;

    const sliced = bio.slice(0, BIOGRAPHY_COLLAPSE_THRESHOLD);
    const lastSpace = sliced.lastIndexOf(' ');
    return `${(lastSpace > 400 ? sliced.slice(0, lastSpace) : sliced).trimEnd()}…`;
  });

  readonly biographyParagraphs = computed<readonly string[]>(() => {
    const text = this.displayedBiography();
    if (!text) return [];
    return text
      .split(/\n{2,}|\r\n\r\n/)
      .map((p) => p.trim())
      .filter((p) => p.length > 0);
  });

  readonly isPrimaryCreator = computed<boolean>(() => {
    const dept = this.details()?.known_for_department?.trim().toLowerCase();
    return Boolean(dept && dept !== 'acting');
  });

  private readonly allNormalizedMovieCast = computed<readonly NormalizedPersonCredit[]>(() => {
    const cast = this.details()?.combined_credits?.cast ?? [];
    return this.normalizeCastCredits(
      cast.filter((c) => this.resolveCreditMediaType(c.media_type) === MediaType.Movie),
      MediaType.Movie,
    );
  });

  private readonly allNormalizedTvCast = computed<readonly NormalizedPersonCredit[]>(() => {
    const cast = this.details()?.combined_credits?.cast ?? [];
    return this.normalizeCastCredits(
      cast.filter(
        (c) =>
          this.resolveCreditMediaType(c.media_type) === MediaType.TvSeries &&
          !this.isExcludedTvProgram(c.genre_ids),
      ),
      MediaType.TvSeries,
    );
  });

  private readonly filteredCrew = computed<readonly TmdbPersonCrewCreditDto[]>(() =>
    (this.details()?.combined_credits?.crew ?? []).filter(
      (c) =>
        this.resolveCreditMediaType(c.media_type) !== MediaType.TvSeries ||
        !this.isExcludedTvProgram(c.genre_ids),
    ),
  );

  private readonly directingAndProductionCrew = computed<readonly TmdbPersonCrewCreditDto[]>(
    () => this.filteredCrew().filter((c) => this.isDirectingOrProduction(c)),
  );

  readonly productionsSectionHeading = computed<string>(() =>
    this.directingAndProductionCrew().length > 0
      ? 'Reżyseria i produkcja'
      : 'Realizacja i ekipa twórcza',
  );

  private readonly allNormalizedProductions = computed<readonly NormalizedPersonCredit[]>(() => {
    const primary = this.directingAndProductionCrew();
    const source = primary.length > 0 ? primary : this.filteredCrew();
    return this.normalizeCrewCredits(source);
  });

  readonly knownForCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const allActing = [
      ...this.allNormalizedMovieCast(),
      ...this.allNormalizedTvCast(),
    ];
    const actingNonSelf = allActing.filter((c) => !c.isSelfAppearance);
    const crewPool = this.allNormalizedProductions();

    const primaryPool = this.isPrimaryCreator() ? crewPool : actingNonSelf;
    const secondaryPool = this.isPrimaryCreator() ? actingNonSelf : crewPool;

    const selected = new Map<string, PersonCreditTileItem>();

    const appendRanked = (pool: readonly NormalizedPersonCredit[]) => {
      const ranked = [...pool].sort(
        (a, b) =>
          this.computeKnownForScore(b) - this.computeKnownForScore(a) ||
          b.popularity - a.popularity ||
          (b.rawDate ?? '').localeCompare(a.rawDate ?? ''),
      );

      for (const candidate of ranked) {
        if (selected.size >= KNOWN_FOR_LIMIT) break;
        const dedupKey = `${candidate.tile.mediaType}-${candidate.tile.id}`;
        if (!selected.has(dedupKey)) {
          selected.set(dedupKey, {
            ...candidate.tile,
            key: `known-for-${dedupKey}`,
            mediaBadge:
              candidate.tile.mediaType === MediaType.TvSeries ? 'Serial' : 'Film',
          });
        }
      }
    };

    appendRanked(primaryPool);
    if (selected.size < KNOWN_FOR_LIMIT) {
      appendRanked(secondaryPool);
    }
    if (selected.size < KNOWN_FOR_LIMIT) {
      appendRanked(allActing);
    }

    return Array.from(selected.values());
  });

  readonly movieCastCredits = computed<readonly PersonCreditTileItem[]>(() =>
    this.sortCredits(this.allNormalizedMovieCast(), this.creditsSort()),
  );

  readonly hasExpandableMovies = computed<boolean>(
    () => this.movieCastCredits().length > INITIAL_ACTOR_CREDITS_LIMIT,
  );

  readonly visibleMovieCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.movieCastCredits();
    return this.isMoviesExpanded()
      ? items
      : items.slice(0, INITIAL_ACTOR_CREDITS_LIMIT);
  });

  readonly tvCastCredits = computed<readonly PersonCreditTileItem[]>(() =>
    this.sortCredits(this.allNormalizedTvCast(), this.creditsSort()),
  );

  readonly hasExpandableTv = computed<boolean>(
    () => this.tvCastCredits().length > INITIAL_ACTOR_CREDITS_LIMIT,
  );

  readonly visibleTvCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.tvCastCredits();
    return this.isTvExpanded() ? items : items.slice(0, INITIAL_ACTOR_CREDITS_LIMIT);
  });

  readonly productionCredits = computed<readonly PersonCreditTileItem[]>(() =>
    this.sortCredits(this.allNormalizedProductions(), this.creditsSort()),
  );

  readonly hasExpandableProductions = computed<boolean>(
    () => this.productionCredits().length > INITIAL_PRODUCTION_CREDITS_LIMIT,
  );

  readonly visibleProductionCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.productionCredits();
    return this.isProductionsExpanded()
      ? items
      : items.slice(0, INITIAL_PRODUCTION_CREDITS_LIMIT);
  });

  readonly creditSections = computed<readonly PersonCreditSection[]>(() => {
    const movies = this.movieCastCredits();
    const tv = this.tvCastCredits();
    const productions = this.productionCredits();

    const moviesSection: PersonCreditSection | null =
      movies.length > 0
        ? {
            kind: 'movies',
            headingId: 'person-movies-heading',
            heading: 'Filmy',
            counterLabel: 'Filmy',
            totalCount: movies.length,
            visibleItems: this.visibleMovieCredits(),
            hasExpandable: this.hasExpandableMovies(),
            isExpanded: this.isMoviesExpanded(),
            collapseLabel: 'Zwiń listę filmów',
            expandLabel: `Pokaż wszystkie filmy (${movies.length})`,
          }
        : null;

    const tvSection: PersonCreditSection | null =
      tv.length > 0
        ? {
            kind: 'tv',
            headingId: 'person-tv-heading',
            heading: 'Seriale',
            counterLabel: 'Seriale',
            totalCount: tv.length,
            visibleItems: this.visibleTvCredits(),
            hasExpandable: this.hasExpandableTv(),
            isExpanded: this.isTvExpanded(),
            collapseLabel: 'Zwiń listę seriali',
            expandLabel: `Pokaż wszystkie seriale (${tv.length})`,
          }
        : null;

    const productionsSection: PersonCreditSection | null =
      productions.length > 0
        ? {
            kind: 'productions',
            headingId: 'person-prod-heading',
            heading: this.productionsSectionHeading(),
            counterLabel: this.productionsSectionHeading(),
            totalCount: productions.length,
            visibleItems: this.visibleProductionCredits(),
            hasExpandable: this.hasExpandableProductions(),
            isExpanded: this.isProductionsExpanded(),
            collapseLabel: 'Zwiń realizacje',
            expandLabel: `Pokaż wszystkie (${productions.length})`,
          }
        : null;

    const ordered = this.isPrimaryCreator()
      ? [productionsSection, moviesSection, tvSection]
      : [moviesSection, tvSection, productionsSection];

    return ordered.filter((section): section is PersonCreditSection => section !== null);
  });

  readonly hasAnyCredits = computed<boolean>(() => this.creditSections().length > 0);

  readonly personFacts = computed<readonly ProductionFact[]>(() => {
    const person = this.details();
    if (!person) return [];

    const facts: ProductionFact[] = [];

    const department = this.departmentLabel();
    if (department) {
      facts.push({
        label: 'Główna dziedzina',
        value: department,
      });
    }

    const genderLabel = translateGenderPl(person.gender);
    if (genderLabel) {
      facts.push({
        label: 'Płeć',
        value: genderLabel,
      });
    }

    if (person.birthday) {
      const age = person.deathday ? null : calculateAge(person.birthday);
      const ageSuffix =
        age !== null ? ` (${formatPolishPlural(age, 'rok', 'lata', 'lat')})` : '';
      facts.push({
        label: 'Data urodzenia',
        value: `${formatIsoDate(person.birthday)}${ageSuffix}`,
      });
    }

    if (person.deathday) {
      const deathAge = person.birthday
        ? calculateAge(person.birthday, person.deathday)
        : null;
      const ageSuffix = deathAge !== null ? ` (${deathAge} l.)` : '';
      facts.push({
        label: 'Data śmierci',
        value: `${formatIsoDate(person.deathday)}${ageSuffix}`,
      });
    }

    if (person.place_of_birth) {
      facts.push({
        label: 'Miejsce urodzenia',
        value: person.place_of_birth,
      });
    }

    const aliases = this.selectDisplayAliases(person.also_known_as, person.name);
    if (aliases.length > 0) {
      facts.push({
        label: person.gender === Gender.Female ? 'Znana także jako' : 'Znany także jako',
        value: aliases.join(', '),
      });
    }

    if (person.popularity > 0) {
      facts.push({
        label: 'Popularność TMDB',
        value: person.popularity.toFixed(1),
      });
    }

    if (person.imdb_id) {
      facts.push({
        label: 'IMDb ID',
        value: person.imdb_id,
        href: `https://www.imdb.com/name/${person.imdb_id}`,
      });
    }

    const homepage = sanitizeExternalUrl(person.homepage);
    if (homepage) {
      facts.push({
        label: 'Strona oficjalna',
        value: 'Otwórz witrynę',
        href: homepage,
      });
    }

    return facts;
  });

  setUserType(type: UserType): void {
    this.userType.set(type);
  }

  setCreditsSort(mode: PersonCreditsSortMode): void {
    this.creditsSort.set(mode);
  }

  reloadProfile(): void {
    this.profileData.reload();
  }

  toggleFollowCreator(): void {
    if (!this.isConfirmed()) return;
    this.isFollowedCreator.update((followed) => !followed);
  }

  toggleBioExpanded(): void {
    this.isBioExpanded.update((open) => !open);
  }

  toggleMoviesExpanded(): void {
    this.isMoviesExpanded.update((open) => !open);
  }

  toggleTvExpanded(): void {
    this.isTvExpanded.update((open) => !open);
  }

  toggleProductionsExpanded(): void {
    this.isProductionsExpanded.update((open) => !open);
  }

  toggleSectionExpanded(kind: PersonCreditSectionKind): void {
    switch (kind) {
      case 'movies':
        this.toggleMoviesExpanded();
        break;
      case 'tv':
        this.toggleTvExpanded();
        break;
      case 'productions':
        this.toggleProductionsExpanded();
        break;
    }
  }

  protected creditRoute(item: PersonCreditTileItem): readonly [string, number] {
    return getMediaProfileRoute(item.mediaType, item.id);
  }

  protected formatItemsCount(count: number): string {
    return formatPolishPlural(count, 'pozycja', 'pozycje', 'pozycji');
  }

  private resolveCreditMediaType(rawType: string): MediaType {
    return parseMediaType(rawType) ?? MediaType.Movie;
  }

  private isExcludedTvProgram(genreIds?: readonly number[]): boolean {
    return Boolean(genreIds?.some((id) => EXCLUDED_TV_PROGRAM_GENRE_IDS.has(id)));
  }

  private selectDisplayAliases(
    rawAliases: readonly string[] | undefined,
    primaryName: string | null,
  ): readonly string[] {
    if (!rawAliases || rawAliases.length === 0) return [];

    const primaryNormalized = primaryName?.trim().toLowerCase() ?? '';
    const seen = new Set<string>();
    const latin: string[] = [];
    const other: string[] = [];

    for (const raw of rawAliases) {
      const trimmed = raw.trim();
      if (!trimmed) continue;
      const key = trimmed.toLowerCase();
      if (key === primaryNormalized || seen.has(key)) continue;
      seen.add(key);

      if (LATIN_SCRIPT_PATTERN.test(trimmed)) {
        latin.push(trimmed);
      } else {
        other.push(trimmed);
      }
    }

    const prioritized = latin.length > 0 ? latin : other;
    return prioritized.slice(0, MAX_DISPLAYED_ALIASES);
  }

  private isDirectingOrProduction(credit: TmdbPersonCrewCreditDto): boolean {
    const dept = credit.department.trim().toLowerCase();
    if (dept === 'directing' || dept === 'production' || dept === 'creator') {
      return true;
    }

    const job = credit.job.trim().toLowerCase();
    if (job.includes('photography') || job.includes('art director')) {
      return false;
    }

    return (
      job.includes('director') ||
      job.includes('producer') ||
      job.includes('creator') ||
      job.includes('showrunner')
    );
  }

  private isSelfCharacter(character: string | null | undefined): boolean {
    const role = character?.trim() ?? '';
    return role.length > 0 && SELF_ROLE_PATTERN.test(role);
  }

  private sortCredits(
    credits: readonly NormalizedPersonCredit[],
    sortMode: PersonCreditsSortMode,
  ): readonly PersonCreditTileItem[] {
    const sorted = [...credits].sort((a, b) => {
      if (sortMode === 'popular') {
        return (
          b.popularity - a.popularity ||
          b.voteCount - a.voteCount ||
          this.compareDatesDesc(a.rawDate, b.rawDate) ||
          b.tile.id - a.tile.id
        );
      }

      return (
        this.compareDatesDesc(a.rawDate, b.rawDate) ||
        b.popularity - a.popularity ||
        b.voteCount - a.voteCount ||
        b.tile.id - a.tile.id
      );
    });

    return sorted.map((entry) => entry.tile);
  }

  private compareDatesDesc(dateA: string | null, dateB: string | null): number {
    const hasA = Boolean(dateA && dateA.length >= 4);
    const hasB = Boolean(dateB && dateB.length >= 4);
    if (hasA && hasB) {
      return dateB!.localeCompare(dateA!);
    }
    if (hasA) return -1;
    if (hasB) return 1;
    return 0;
  }

  private computeKnownForScore(item: NormalizedPersonCredit): number {
    const voteScore = Math.log10(Math.max(0, item.voteCount) + 1) * 24;
    const popularityScore = Math.log10(Math.max(0, item.popularity) + 1) * 18;
    const qualityBonus =
      item.voteCount >= 50 ? Math.max(0, (item.voteAverage - 5.5) * 3.5) : 0;

    let roleWeight = 1;
    if (item.tile.mediaType === MediaType.TvSeries && item.episodeCount !== undefined) {
      if (item.episodeCount >= 16) roleWeight = 1.15;
      else if (item.episodeCount >= 6) roleWeight = 1.05;
      else if (item.episodeCount >= 3) roleWeight = 0.85;
      else if (item.episodeCount === 2) roleWeight = 0.55;
      else roleWeight = 0.32;
    } else if (item.tile.mediaType === MediaType.Movie && item.order !== undefined) {
      if (item.order <= 2) roleWeight = 1.18;
      else if (item.order <= 6) roleWeight = 1.05;
      else if (item.order <= 12) roleWeight = 0.9;
      else if (item.order <= 20) roleWeight = 0.72;
      else roleWeight = 0.48;
    }

    if (item.isUncredited) {
      roleWeight *= 0.35;
    }

    const posterMultiplier = item.hasPoster ? 1 : 0.72;
    return (voteScore + popularityScore + qualityBonus) * roleWeight * posterMultiplier;
  }

  private normalizeCastCredits(
    credits: readonly TmdbPersonCastCreditDto[],
    mediaType: MediaType,
  ): readonly NormalizedPersonCredit[] {
    const grouped = new Map<
      number,
      {
        item: TmdbPersonCastCreditDto;
        roles: string[];
        bestOrder?: number;
        maxEpisodes?: number;
        maxPopularity: number;
        maxVoteCount: number;
        bestVoteAverage: number;
        allSelf: boolean;
        allUncredited: boolean;
      }
    >();

    for (const credit of credits) {
      const role = credit.character?.trim() ?? '';
      const isSelf = this.isSelfCharacter(credit.character);
      const isUncredited = role.length > 0 && UNCREDITED_PATTERN.test(role);
      const existing = grouped.get(credit.id);

      if (existing) {
        if (role && !existing.roles.includes(role)) {
          existing.roles.push(role);
        }
        if (
          credit.order !== undefined &&
          (existing.bestOrder === undefined || credit.order < existing.bestOrder)
        ) {
          existing.bestOrder = credit.order;
        }
        if (
          credit.episode_count !== undefined &&
          (existing.maxEpisodes === undefined ||
            credit.episode_count > existing.maxEpisodes)
        ) {
          existing.maxEpisodes = credit.episode_count;
        }
        if (credit.popularity > existing.maxPopularity) {
          existing.maxPopularity = credit.popularity;
        }
        if ((credit.vote_count ?? 0) > existing.maxVoteCount) {
          existing.maxVoteCount = credit.vote_count ?? 0;
        }
        if ((credit.vote_average ?? 0) > existing.bestVoteAverage) {
          existing.bestVoteAverage = credit.vote_average ?? 0;
        }
        if (!existing.item.poster_path && credit.poster_path) {
          existing.item = { ...existing.item, poster_path: credit.poster_path };
        }
        const existingDate = existing.item.release_date ?? existing.item.first_air_date;
        const nextDate = credit.release_date ?? credit.first_air_date;
        if (!existingDate && nextDate) {
          existing.item = {
            ...existing.item,
            release_date: credit.release_date,
            first_air_date: credit.first_air_date,
          };
        }
        existing.allSelf = existing.allSelf && isSelf;
        existing.allUncredited = existing.allUncredited && isUncredited;
      } else {
        grouped.set(credit.id, {
          item: credit,
          roles: role ? [role] : [],
          bestOrder: credit.order,
          maxEpisodes: credit.episode_count,
          maxPopularity: credit.popularity,
          maxVoteCount: credit.vote_count ?? 0,
          bestVoteAverage: credit.vote_average ?? 0,
          allSelf: isSelf,
          allUncredited: isUncredited,
        });
      }
    }

    return Array.from(grouped.values()).map((entry) => {
      const { item, roles, maxEpisodes } = entry;
      const title = item.title ?? item.name ?? 'Bez tytułu';
      const rawDate = item.release_date ?? item.first_air_date ?? null;
      const baseRole = roles.length > 0 ? roles.join(' / ') : null;
      const epSuffix =
        mediaType === MediaType.TvSeries && maxEpisodes && maxEpisodes > 0
          ? ` (${maxEpisodes} odc.)`
          : '';

      return {
        rawDate,
        popularity: entry.maxPopularity,
        voteAverage: entry.bestVoteAverage,
        voteCount: entry.maxVoteCount,
        order: entry.bestOrder,
        episodeCount: maxEpisodes,
        hasPoster: Boolean(item.poster_path),
        isSelfAppearance: entry.allSelf,
        isUncredited: entry.allUncredited,
        tile: {
          key: `cast-${mediaType}-${item.id}`,
          id: item.id,
          mediaType,
          title,
          roleLabel: baseRole ? `${baseRole}${epSuffix}` : epSuffix ? epSuffix.trim() : null,
          year: extractYear(rawDate),
          preview: {
            id: item.id,
            title: item.title,
            name: item.name,
            genre_ids: item.genre_ids,
            poster_path: item.poster_path ?? undefined,
            backdrop_path: item.backdrop_path ?? undefined,
            media_type: mediaType === MediaType.TvSeries ? 'tv' : 'movie',
            release_date: item.release_date,
            first_air_date: item.first_air_date,
            popularity: entry.maxPopularity,
            vote_average: entry.bestVoteAverage,
            vote_count: entry.maxVoteCount,
          },
        },
      };
    });
  }

  private normalizeCrewCredits(
    credits: readonly TmdbPersonCrewCreditDto[],
  ): readonly NormalizedPersonCredit[] {
    const grouped = new Map<
      string,
      {
        item: TmdbPersonCrewCreditDto;
        mediaType: MediaType;
        jobs: string[];
        maxEpisodes?: number;
        maxPopularity: number;
        maxVoteCount: number;
        bestVoteAverage: number;
      }
    >();

    for (const credit of credits) {
      const mediaType = this.resolveCreditMediaType(credit.media_type);
      const mapKey = `${mediaType}-${credit.id}`;
      const job = credit.job.trim();
      const existing = grouped.get(mapKey);

      if (existing) {
        if (job && !existing.jobs.includes(job)) {
          existing.jobs.push(job);
        }
        if (
          credit.episode_count !== undefined &&
          (existing.maxEpisodes === undefined ||
            credit.episode_count > existing.maxEpisodes)
        ) {
          existing.maxEpisodes = credit.episode_count;
        }
        if (credit.popularity > existing.maxPopularity) {
          existing.maxPopularity = credit.popularity;
        }
        if ((credit.vote_count ?? 0) > existing.maxVoteCount) {
          existing.maxVoteCount = credit.vote_count ?? 0;
        }
        if ((credit.vote_average ?? 0) > existing.bestVoteAverage) {
          existing.bestVoteAverage = credit.vote_average ?? 0;
        }
        if (!existing.item.poster_path && credit.poster_path) {
          existing.item = { ...existing.item, poster_path: credit.poster_path };
        }
      } else {
        grouped.set(mapKey, {
          item: credit,
          mediaType,
          jobs: job ? [job] : [],
          maxEpisodes: credit.episode_count,
          maxPopularity: credit.popularity,
          maxVoteCount: credit.vote_count ?? 0,
          bestVoteAverage: credit.vote_average ?? 0,
        });
      }
    }

    return Array.from(grouped.entries()).map(([mapKey, entry]) => {
      const { item, mediaType, jobs } = entry;
      const title = item.title ?? item.name ?? 'Bez tytułu';
      const rawDate = item.release_date ?? item.first_air_date ?? null;

      return {
        rawDate,
        popularity: entry.maxPopularity,
        voteAverage: entry.bestVoteAverage,
        voteCount: entry.maxVoteCount,
        episodeCount: entry.maxEpisodes,
        hasPoster: Boolean(item.poster_path),
        isSelfAppearance: false,
        isUncredited: false,
        tile: {
          key: `crew-${mapKey}`,
          id: item.id,
          mediaType,
          title,
          roleLabel: jobs.length > 0 ? jobs.join(', ') : item.department || null,
          year: extractYear(rawDate),
          mediaBadge: mediaType === MediaType.TvSeries ? 'Serial' : 'Film',
          preview: {
            id: item.id,
            title: item.title,
            name: item.name,
            genre_ids: item.genre_ids,
            poster_path: item.poster_path ?? undefined,
            backdrop_path: item.backdrop_path ?? undefined,
            media_type: mediaType === MediaType.TvSeries ? 'tv' : 'movie',
            release_date: item.release_date,
            first_air_date: item.first_air_date,
            popularity: entry.maxPopularity,
            vote_average: entry.bestVoteAverage,
            vote_count: entry.maxVoteCount,
          },
        },
      };
    });
  }
}
