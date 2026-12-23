import { Gender } from './enums.models';

export interface TmdbResultsPageDto {
  readonly page: number;
  readonly results: readonly (TmdbMediaPreviewDto | null)[];
  readonly total_pages: number;
  readonly total_results: number;
}

export interface TmdbMediaPreviewDto {
  readonly id: number;
  readonly title?: string;
  readonly name?: string;
  readonly original_title?: string;
  readonly original_name?: string;
  readonly original_language?: string;
  readonly known_for_department?: string;
  readonly genre_ids?: readonly number[];
  readonly poster_path?: string;
  readonly profile_path?: string;
  readonly backdrop_path?: string;
  readonly media_type?: 'movie' | 'tv' | 'person' | string;
  readonly release_date?: string;
  readonly first_air_date?: string;
  readonly popularity: number;
  readonly vote_average?: number;
  readonly vote_count?: number;
}

export interface TmdbGenreDto {
  readonly id: number;
  readonly name: string;
}

export interface TmdbProductionCompanyDto {
  readonly id: number;
  readonly name: string | null;
  readonly logo_path: string | null;
  readonly origin_country: string | null;
}

export interface TmdbNetworkDto {
  readonly id: number;
  readonly name: string;
  readonly logo_path: string | null;
  readonly homepage: string | null;
  readonly origin_country: string | null;
  readonly headquarters: string | null;
}

export interface TmdbProviderDto {
  readonly provider_id: number;
  readonly provider_name: string;
  readonly logo_path: string | null;
  readonly display_priority: number;
}

export interface TmdbCountryProvidersDto {
  readonly link?: string | null;
  readonly flatrate: readonly TmdbProviderDto[] | null;
  readonly free?: readonly TmdbProviderDto[] | null;
  readonly ads?: readonly TmdbProviderDto[] | null;
  readonly rent: readonly TmdbProviderDto[] | null;
  readonly buy: readonly TmdbProviderDto[] | null;
}

export interface TmdbCreditRolesDto {
  readonly credit_id: string;
  readonly character: string;
  readonly episode_count: number;
}

export interface TmdbCreditJobsDto {
  readonly credit_id: string;
  readonly job: string;
  readonly episode_count: number;
}

export interface TmdbCastMemberDto {
  readonly id: number;
  readonly cast_id?: number;
  readonly order: number;
  readonly name: string;
  readonly gender: Gender;
  readonly profile_path: string | null;
  readonly character: string | null;
  readonly roles?: readonly (TmdbCreditRolesDto | null)[];
  readonly total_episode_count?: number;
  readonly popularity: number;
  readonly known_for_department: string | null;
  readonly credit_id: string;
}

export interface TmdbCrewMemberDto {
  readonly id: number;
  readonly name: string;
  readonly gender: Gender;
  readonly profile_path: string | null;
  readonly popularity: number;
  readonly known_for_department: string | null;
  readonly department: string;
  readonly job: string | null;
  readonly jobs?: readonly (TmdbCreditJobsDto | null)[];
  readonly total_episode_count?: number;
  readonly credit_id: string;
}

export interface TmdbCreatedByDto {
  readonly id: number;
  readonly name: string;
  readonly gender: Gender;
  readonly profile_path: string | null;
  readonly credit_id: string;
}

export interface TmdbCreditsDto {
  readonly id?: number;
  readonly cast: readonly TmdbCastMemberDto[];
  readonly crew: readonly TmdbCrewMemberDto[];
}

export interface TmdbMovieDto {
  readonly id: number;
  readonly imdb_id: string | null;
  readonly title: string;
  readonly original_title: string;
  readonly tagline?: string | null;
  readonly release_date: string | null;
  readonly polishReleaseDate: string | null;
  readonly runtime: number | null;
  readonly status: string | null;
  readonly vote_average: number;
  readonly vote_count?: number;
  readonly popularity?: number;
  readonly budget?: number;
  readonly revenue?: number;
  readonly poster_path: string | null;
  readonly backdrop_path: string | null;
  readonly overview: string | null;
  readonly original_language: string | null;
  readonly homepage: string | null;
  readonly origin_country: readonly (string | null)[];
  readonly production_companies: readonly TmdbProductionCompanyDto[] | null;
  readonly credits: TmdbCreditsDto | null;
  readonly genres: readonly TmdbGenreDto[];
  readonly watchProviders: TmdbCountryProvidersDto | null;
}

export interface TmdbTvEpisodeDto {
  readonly id: number;
  readonly season_number: number;
  readonly episode_number: number;
  readonly name: string;
  readonly air_date: string | null;
  readonly runtime: number | null;
  readonly overview: string | null;
  readonly still_path: string | null;
  readonly vote_average: number;
  readonly vote_count?: number;
  readonly guest_stars?: readonly TmdbCastMemberDto[];
}

export interface TmdbTvSeasonSummaryDto {
  readonly id: number;
  readonly season_number: number;
  readonly name: string;
  readonly overview: string | null;
  readonly air_date: string | null;
  readonly episode_count: number;
  readonly poster_path: string | null;
  readonly vote_average: number;
}

export interface TmdbTvSeasonDto {
  readonly id: number;
  readonly season_number: number;
  readonly name: string;
  readonly overview: string | null;
  readonly air_date: string | null;
  readonly poster_path: string | null;
  readonly vote_average: number;
  readonly episodes: readonly TmdbTvEpisodeDto[];
  readonly credits: TmdbCreditsDto | null;
}

export interface TmdbTvSeriesDto {
  readonly id: number;
  readonly imdbId: string | null;
  readonly name: string;
  readonly original_name: string;
  readonly tagline?: string | null;
  readonly type?: string | null;
  readonly in_production?: boolean;
  readonly poster_path: string | null;
  readonly backdrop_path: string | null;
  readonly first_air_date: string | null;
  readonly last_air_date: string | null;
  readonly status: string | null;
  readonly vote_average: number;
  readonly vote_count?: number;
  readonly popularity?: number;
  readonly number_of_episodes: number;
  readonly number_of_seasons: number;
  readonly seasons: readonly TmdbTvSeasonSummaryDto[];
  readonly overview: string | null;
  readonly original_language: string | null;
  readonly homepage: string | null;
  readonly created_by: readonly (TmdbCreatedByDto | null)[];
  readonly origin_country: readonly (string | null)[];
  readonly production_companies: readonly TmdbProductionCompanyDto[] | null;
  readonly aggregate_credits: TmdbCreditsDto | null;
  readonly genres: readonly TmdbGenreDto[];
  readonly watchProviders: TmdbCountryProvidersDto | null;
  readonly last_episode_to_air: TmdbTvEpisodeDto | null;
  readonly next_episode_to_air: TmdbTvEpisodeDto | null;
  readonly networks: readonly (TmdbNetworkDto | null)[];
}

export interface TmdbPersonCastCreditDto {
  readonly id: number;
  readonly credit_id: string;
  readonly order?: number;
  readonly media_type: 'movie' | 'tv' | string;
  readonly title?: string;
  readonly name?: string;
  readonly original_title?: string;
  readonly original_name?: string;
  readonly character: string | null;
  readonly genre_ids?: readonly number[];
  readonly poster_path: string | null;
  readonly backdrop_path: string | null;
  readonly release_date?: string;
  readonly first_air_date?: string;
  readonly popularity: number;
  readonly vote_average?: number;
  readonly vote_count?: number;
  readonly episode_count?: number;
}

export interface TmdbPersonCrewCreditDto {
  readonly id: number;
  readonly credit_id: string;
  readonly media_type: 'movie' | 'tv' | string;
  readonly title?: string;
  readonly name?: string;
  readonly original_title?: string;
  readonly original_name?: string;
  readonly department: string;
  readonly job: string;
  readonly genre_ids?: readonly number[];
  readonly poster_path: string | null;
  readonly backdrop_path: string | null;
  readonly release_date?: string;
  readonly first_air_date?: string;
  readonly popularity: number;
  readonly vote_average?: number;
  readonly vote_count?: number;
  readonly episode_count?: number;
}

export interface TmdbPersonCombinedCreditsDto {
  readonly id?: number;
  readonly cast: readonly TmdbPersonCastCreditDto[];
  readonly crew: readonly TmdbPersonCrewCreditDto[];
}

export interface TmdbPersonDto {
  readonly id: number;
  readonly imdb_id: string | null;
  readonly name: string | null;
  readonly also_known_as?: readonly string[];
  readonly gender: Gender | null;
  readonly birthday: string | null;
  readonly deathday: string | null;
  readonly profile_path: string | null;
  readonly biography: string | null;
  readonly known_for_department: string | null;
  readonly place_of_birth: string | null;
  readonly homepage?: string | null;
  readonly adult?: boolean;
  readonly popularity: number;
  readonly combined_credits: TmdbPersonCombinedCreditsDto | null;
}
