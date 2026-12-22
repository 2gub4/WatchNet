import { Service } from '@angular/core';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { MediaType, TmdbMediaPreviewDto } from '@models';

export type TmdbImageSize = keyof typeof TMDB_IMAGE_SIZES;
export type TmdbPosterSize = 'posterSmall' | 'posterMedium' | 'posterLarge' | 'original';
export type TmdbBackdropSize = 'backdropMedium' | 'backdropLarge' | 'original';
export type TmdbProfileSize = 'profileSmall' | 'profileLarge' | 'original';
export type TmdbStillSize = 'posterSmall' | 'stillMedium' | 'original';

export const DEFAULT_POSTER_FALLBACK = '/assets/no-poster.svg';

const SAFE_TMDB_PATH_PATTERN = /^\/?[a-zA-Z0-9_-][a-zA-Z0-9._-]*$/;

@Service()
export class TmdbImageService {
  getImageUrl(path: string | null | undefined, size: TmdbImageSize): string | null {
    const normalizedPath = this.normalizePath(path);
    if (!normalizedPath) {
      return null;
    }

    return `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES[size]}${normalizedPath}`;
  }

  getPosterUrl(
    path: string | null | undefined,
    size: TmdbPosterSize = 'posterMedium',
    fallback: string = DEFAULT_POSTER_FALLBACK,
  ): string {
    return this.getImageUrl(path, size) ?? fallback;
  }

  getBackdropUrl(
    path: string | null | undefined,
    size: TmdbBackdropSize = 'backdropLarge',
    fallback: string | null = null,
  ): string | null {
    return this.getImageUrl(path, size) ?? fallback;
  }

  getProfileUrl(
    path: string | null | undefined,
    size: TmdbProfileSize = 'profileSmall',
    fallback: string = DEFAULT_POSTER_FALLBACK,
  ): string {
    return this.getImageUrl(path, size) ?? fallback;
  }

  getStillUrl(
    path: string | null | undefined,
    size: TmdbStillSize = 'stillMedium',
    fallback: string | null = null,
  ): string | null {
    return this.getImageUrl(path, size) ?? fallback;
  }

  getMediaPreviewUrl(
    media: Pick<TmdbMediaPreviewDto, 'poster_path' | 'profile_path'>,
    mediaType: MediaType,
    size: TmdbPosterSize = 'posterMedium',
    fallback: string = DEFAULT_POSTER_FALLBACK,
  ): string {
    const path =
      mediaType === MediaType.Person
        ? (media.profile_path ?? media.poster_path)
        : (media.poster_path ?? media.profile_path);

    return this.getPosterUrl(path, size, fallback);
  }

  private normalizePath(path: string | null | undefined): string | null {
    const trimmed = path?.trim();
    if (!trimmed || trimmed.includes('..') || !SAFE_TMDB_PATH_PATTERN.test(trimmed)) {
      return null;
    }

    return trimmed.startsWith('/') ? trimmed : `/${trimmed}`;
  }
}
