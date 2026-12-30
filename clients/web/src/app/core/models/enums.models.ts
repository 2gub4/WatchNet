export enum Gender {
  NotSpecified = 0,
  Female = 1,
  Male = 2,
  NonBinary = 3,
}

export enum Language {
  Polish = 0,
  English = 1,
}

export type AcceptLanguageHeader = 'pl-PL' | 'en-US';

export enum ListType {
  Custom = 0,
  Favorites = 1,
  Watched = 2,
  ToWatch = 3,
  Rated = 4,
}

export enum MediaType {
  Movie = 0,
  TvSeries = 1,
  Person = 2,
}

export type MediaTypeRouteParam = 'movie' | 'tv' | 'tv-series' | 'person';

export type TrendingTimeWindow = 'day' | 'week';

export type MovieListCategory = 'now_playing' | 'popular' | 'top_rated' | 'upcoming';

export type TvSeriesListCategory = 'airing_today' | 'popular' | 'top_rated' | 'on_the_air';

export enum RatingCriterion {
  Plot = 1,
  Characters = 2,
  Acting = 3,
  Music = 4,
  Sfx = 5,
}

export enum ReleaseType {
  Premiere = 1,
  LimitedTheatrical = 2,
  Theatrical = 3,
  Digital = 4,
  Physical = 5,
  TV = 6,
}

export const LIST_COLORS = {
  Default: '0xFF7F52FF',
  WatchNetPurple: '0xFF7F52FF',
  Red: '0xFFF44336',
  Pink: '0xFFE91E63',
  Purple: '0xFF9C27B0',
  Indigo: '0xFF3F51B5',
  Blue: '0xFF2196F3',
  LightBlue: '0xFF03A9F4',
  Cyan: '0xFF00BCD4',
  Teal: '0xFF009688',
  Green: '0xFF4CAF50',
  LightGreen: '0xFF8BC34A',
  Yellow: '0xFFFFEB3B',
  Amber: '0xFFFFC107',
  Orange: '0xFFFF9800',
  DeepOrange: '0xFFFF5722',
  Brown: '0xFF795548',
} as const;

export const LIST_COLOR_PALETTE: readonly string[] = [
  LIST_COLORS.WatchNetPurple,
  LIST_COLORS.Red,
  LIST_COLORS.Pink,
  LIST_COLORS.Purple,
  LIST_COLORS.Indigo,
  LIST_COLORS.Blue,
  LIST_COLORS.LightBlue,
  LIST_COLORS.Cyan,
  LIST_COLORS.Teal,
  LIST_COLORS.Green,
  LIST_COLORS.LightGreen,
  LIST_COLORS.Yellow,
  LIST_COLORS.Amber,
  LIST_COLORS.Orange,
  LIST_COLORS.DeepOrange,
  LIST_COLORS.Brown,
];

export const USER_CONSTRAINTS = {
  idMaxLength: 64,
  userNameMinLength: 3,
  userNameMaxLength: 64,
  emailMaxLength: 256,
  fullNameMaxLength: 128,
  passwordMinLength: 8,
  passwordMaxLength: 128,
  minBirthYear: 1900,
  reservedUserNames: ['me', 'lists', 'list', 'rating', 'ratings', 'profile', 'settings'] as const,
} as const;

export const USER_LIST_CONSTRAINTS = {
  nameMinLength: 2,
  nameMaxLength: 100,
  descriptionMaxLength: 256,
  colorLength: 10,
  colorPattern: /^0x[0-9A-Fa-f]{8}$/,
} as const;

export const RATING_CONSTRAINTS = {
  minOverallScore: 1.0,
  maxOverallScore: 10.0,
  commentMaxLength: 2000,
  minSubscoreValue: 1,
  maxSubscoreValue: 10,
} as const;
