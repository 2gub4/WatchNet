import { MediaType } from './enums.models';

export type MovieCategory = 'discover' | 'popular' | 'top_rated' | 'now_playing' | 'upcoming';
export type TvCategory = 'discover' | 'popular' | 'top_rated' | 'airing_today' | 'on_the_air';
export type PersonCategory = 'popular';
export type FeedCategory = MovieCategory | TvCategory | PersonCategory;

export interface CategoryFilterOption<T extends FeedCategory = FeedCategory> {
  readonly key: T;
  readonly label: string;
}

export const MOVIE_CATEGORY_FILTERS: readonly CategoryFilterOption<MovieCategory>[] = [
  { key: 'discover', label: 'Odkrywaj' },
  { key: 'popular', label: 'Popularne' },
  { key: 'top_rated', label: 'Najwyżej oceniane' },
  { key: 'now_playing', label: 'Teraz w kinach' },
  { key: 'upcoming', label: 'Nadchodzące' },
];

export const TV_CATEGORY_FILTERS: readonly CategoryFilterOption<TvCategory>[] = [
  { key: 'discover', label: 'Odkrywaj' },
  { key: 'popular', label: 'Popularne' },
  { key: 'top_rated', label: 'Najwyżej oceniane' },
  { key: 'airing_today', label: 'Dzisiaj w TV' },
  { key: 'on_the_air', label: 'Na antenie' },
];

export const PERSON_CATEGORY_FILTERS: readonly CategoryFilterOption<PersonCategory>[] = [
  { key: 'popular', label: 'Popularne' },
];

const MOVIE_TO_TV_CATEGORY_MAP: Record<MovieCategory, TvCategory> = {
  discover: 'discover',
  popular: 'popular',
  top_rated: 'top_rated',
  now_playing: 'airing_today',
  upcoming: 'on_the_air',
};

const TV_TO_MOVIE_CATEGORY_MAP: Record<TvCategory, MovieCategory> = {
  discover: 'discover',
  popular: 'popular',
  top_rated: 'top_rated',
  airing_today: 'now_playing',
  on_the_air: 'upcoming',
};

export function getCategoriesForMediaType(
  mediaType: MediaType,
): readonly CategoryFilterOption[] {
  switch (mediaType) {
    case MediaType.Movie:
      return MOVIE_CATEGORY_FILTERS;
    case MediaType.TvSeries:
      return TV_CATEGORY_FILTERS;
    case MediaType.Person:
      return PERSON_CATEGORY_FILTERS;
  }
}

export function getDefaultCategoryForMediaType(mediaType: MediaType): FeedCategory {
  return getCategoriesForMediaType(mediaType)[0].key;
}

export function resolveCategoryForMediaType(
  raw: string | null | undefined,
  mediaType: MediaType,
): FeedCategory {
  const categories = getCategoriesForMediaType(mediaType);
  const match = categories.find((option) => option.key === raw);
  return match ? match.key : categories[0].key;
}

export function mapCategoryBetweenMediaTypes(
  current: FeedCategory,
  targetMediaType: MediaType,
): FeedCategory {
  if (targetMediaType === MediaType.TvSeries) {
    if (current in MOVIE_TO_TV_CATEGORY_MAP) {
      return MOVIE_TO_TV_CATEGORY_MAP[current as MovieCategory];
    }
    return resolveCategoryForMediaType(current, MediaType.TvSeries);
  }

  if (targetMediaType === MediaType.Movie) {
    if (current in TV_TO_MOVIE_CATEGORY_MAP) {
      return TV_TO_MOVIE_CATEGORY_MAP[current as TvCategory];
    }
    return resolveCategoryForMediaType(current, MediaType.Movie);
  }

  return getDefaultCategoryForMediaType(targetMediaType);
}

export function getCategoryQueryParam(
  category: FeedCategory,
  mediaType: MediaType,
): string | null {
  return category === getDefaultCategoryForMediaType(mediaType) ? null : category;
}
