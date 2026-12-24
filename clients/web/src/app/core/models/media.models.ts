import { MediaType } from './enums.models';
import { OmdbRatingsDto } from './omdb.models';
import { RatingDto } from './ratings.models';
import { TmdbMovieDto, TmdbPersonDto, TmdbTvSeasonDto, TmdbTvSeriesDto } from './tmdb.models';

export interface MediaItemDto {
  readonly tmdbId: number;
  readonly title: string;
  readonly mediaType: MediaType;
  readonly imdbId?: string | null;
  readonly originalTitle?: string | null;
  readonly posterPath?: string | null;
  readonly backdropPath?: string | null;
  readonly releaseDate?: string | null;
}

export interface MediaProfileDto<TDetails> {
  readonly details: TDetails;
  readonly omdbRatings?: OmdbRatingsDto;
  readonly userRating?: RatingDto;
  readonly watchNetRatings?: readonly RatingDto[];
  readonly containingLists?: readonly number[];
  readonly streamingLink?: string;
}

export type MovieProfileDto = MediaProfileDto<TmdbMovieDto>;
export type TvSeriesProfileDto = MediaProfileDto<TmdbTvSeriesDto>;
export type TvSeasonProfileDto = MediaProfileDto<TmdbTvSeasonDto>;
export type PersonProfileDto = MediaProfileDto<TmdbPersonDto>;
