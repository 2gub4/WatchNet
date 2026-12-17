import { MediaType } from './enums.models';

export const MEDIA_TYPE_PROFILE_SEGMENT: Record<MediaType, 'movie' | 'tv' | 'person'> = {
  [MediaType.Movie]: 'movie',
  [MediaType.TvSeries]: 'tv',
  [MediaType.Person]: 'person',
};

export const MEDIA_TYPE_BROWSE_SEGMENT: Record<MediaType, 'movies' | 'tv' | 'people'> = {
  [MediaType.Movie]: 'movies',
  [MediaType.TvSeries]: 'tv',
  [MediaType.Person]: 'people',
};

export const MEDIA_TYPE_API_PROFILE_PREFIX: Record<MediaType, 'movie' | 'tv-series' | 'person'> = {
  [MediaType.Movie]: 'movie',
  [MediaType.TvSeries]: 'tv-series',
  [MediaType.Person]: 'person',
};

export const MEDIA_TYPE_LABEL_PL: Record<MediaType, string> = {
  [MediaType.Movie]: 'Filmy',
  [MediaType.TvSeries]: 'Seriale',
  [MediaType.Person]: 'Osoby',
};

export function getMediaProfileRoute(type: MediaType, id: number): readonly [string, number] {
  return [`/${MEDIA_TYPE_PROFILE_SEGMENT[type]}`, id];
}

export function getMediaBrowseRoute(type: MediaType): readonly [string] {
  return [`/${MEDIA_TYPE_BROWSE_SEGMENT[type]}`];
}

export function parseMediaType(value: string | null | undefined): MediaType | null {
  switch (value?.trim().toLowerCase()) {
    case 'movie':
    case 'movies':
      return MediaType.Movie;
    case 'tv':
    case 'tvseries':
    case 'tv-series':
    case 'tvshow':
    case 'tvshows':
    case 'tv-show':
    case 'tv-shows':
      return MediaType.TvSeries;
    case 'person':
    case 'people':
      return MediaType.Person;
    default:
      return null;
  }
}
