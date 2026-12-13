export interface OmdbExternalRatingDto {
  readonly Source: string;
  readonly Value: string;
}

export interface OmdbRatingsDto {
  readonly Type: string;
  readonly imdbRating: string;
  readonly imdbVotes: string;
  readonly Metascore: string;
  readonly Ratings: readonly OmdbExternalRatingDto[];
}
