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
  translateDepartmentPl,
  translateGenderPl,
} from '../profile.utils';

export type PersonCreditSectionKind = 'movies' | 'tv' | 'productions';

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

const INITIAL_ACTOR_CREDITS_LIMIT = 10;
const INITIAL_PRODUCTION_CREDITS_LIMIT = 5;
const BIOGRAPHY_COLLAPSE_THRESHOLD = 650;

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

  readonly movieCastCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const cast = this.details()?.combined_credits?.cast ?? [];
    return this.mapCastCredits(
      cast.filter((c) => this.resolveCreditMediaType(c.media_type) === MediaType.Movie),
      MediaType.Movie,
    );
  });

  readonly hasExpandableMovies = computed<boolean>(
    () => this.movieCastCredits().length > INITIAL_ACTOR_CREDITS_LIMIT,
  );

  readonly visibleMovieCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.movieCastCredits();
    return this.isMoviesExpanded()
      ? items
      : items.slice(0, INITIAL_ACTOR_CREDITS_LIMIT);
  });

  readonly tvCastCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const cast = this.details()?.combined_credits?.cast ?? [];
    return this.mapCastCredits(
      cast.filter((c) => this.resolveCreditMediaType(c.media_type) === MediaType.TvSeries),
      MediaType.TvSeries,
    );
  });

  readonly hasExpandableTv = computed<boolean>(
    () => this.tvCastCredits().length > INITIAL_ACTOR_CREDITS_LIMIT,
  );

  readonly visibleTvCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.tvCastCredits();
    return this.isTvExpanded() ? items : items.slice(0, INITIAL_ACTOR_CREDITS_LIMIT);
  });

  private readonly directingAndProductionCrew = computed<readonly TmdbPersonCrewCreditDto[]>(
    () =>
      (this.details()?.combined_credits?.crew ?? []).filter((c) =>
        this.isDirectingOrProduction(c),
      ),
  );

  readonly productionsSectionHeading = computed<string>(() =>
    this.directingAndProductionCrew().length > 0
      ? 'Reżyseria i produkcja'
      : 'Realizacja i ekipa twórcza',
  );

  readonly productionCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const primary = this.directingAndProductionCrew();
    const source =
      primary.length > 0 ? primary : (this.details()?.combined_credits?.crew ?? []);
    return this.mapCrewCredits(source);
  });

  readonly hasExpandableProductions = computed<boolean>(
    () => this.productionCredits().length > INITIAL_PRODUCTION_CREDITS_LIMIT,
  );

  readonly visibleProductionCredits = computed<readonly PersonCreditTileItem[]>(() => {
    const items = this.productionCredits();
    return this.isProductionsExpanded()
      ? items
      : items.slice(0, INITIAL_PRODUCTION_CREDITS_LIMIT);
  });

  readonly isPrimaryCreator = computed<boolean>(() => {
    const dept = this.details()?.known_for_department?.trim().toLowerCase();
    return Boolean(dept && dept !== 'acting');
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
            heading: 'Seriale ',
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

    return facts;
  });

  setUserType(type: UserType): void {
    this.userType.set(type);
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

  private mapCastCredits(
    credits: readonly TmdbPersonCastCreditDto[],
    mediaType: MediaType,
  ): readonly PersonCreditTileItem[] {
    const grouped = new Map<
      number,
      {
        readonly item: TmdbPersonCastCreditDto;
        readonly roles: string[];
      }
    >();

    for (const credit of credits) {
      const role = credit.character?.trim();
      const existing = grouped.get(credit.id);
      if (existing) {
        if (role && !existing.roles.includes(role)) {
          existing.roles.push(role);
        }
      } else {
        grouped.set(credit.id, {
          item: credit,
          roles: role ? [role] : [],
        });
      }
    }

    return Array.from(grouped.values()).map(({ item, roles }) => {
      const title = item.title ?? item.name ?? 'Bez tytułu';
      const rawDate = item.release_date ?? item.first_air_date;
      const baseRole = roles.length > 0 ? roles.join(' / ') : null;
      const epSuffix =
        mediaType === MediaType.TvSeries && item.episode_count && item.episode_count > 0
          ? ` (${item.episode_count} odc.)`
          : '';

      return {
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
          poster_path: item.poster_path ?? undefined,
          backdrop_path: item.backdrop_path ?? undefined,
          media_type: mediaType === MediaType.TvSeries ? 'tv' : 'movie',
          release_date: item.release_date,
          first_air_date: item.first_air_date,
          popularity: item.popularity,
        },
      };
    });
  }

  private mapCrewCredits(
    credits: readonly TmdbPersonCrewCreditDto[],
  ): readonly PersonCreditTileItem[] {
    const grouped = new Map<
      string,
      {
        readonly item: TmdbPersonCrewCreditDto;
        readonly mediaType: MediaType;
        readonly jobs: string[];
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
      } else {
        grouped.set(mapKey, {
          item: credit,
          mediaType,
          jobs: job ? [job] : [],
        });
      }
    }

    return Array.from(grouped.entries()).map(([mapKey, { item, mediaType, jobs }]) => {
      const title = item.title ?? item.name ?? 'Bez tytułu';
      const rawDate = item.release_date ?? item.first_air_date;

      return {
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
          poster_path: item.poster_path ?? undefined,
          backdrop_path: item.backdrop_path ?? undefined,
          media_type: mediaType === MediaType.TvSeries ? 'tv' : 'movie',
          release_date: item.release_date,
          first_air_date: item.first_air_date,
          popularity: item.popularity,
        },
      };
    });
  }
}
