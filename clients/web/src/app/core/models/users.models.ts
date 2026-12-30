import { UserListSummaryDto } from './lists.models';
import { RatingDto } from './ratings.models';

export interface UserStatsDto {
  readonly registrationDate: string;
  readonly totalSignIns: number;
  readonly sharedRatings: number;
  readonly listsCount: number;
  readonly totalFavourites: number;
  readonly moviesWatched: number;
  readonly tvSeriesWatched: number;
}

export interface UserProfileDto {
  readonly userName: string;
  readonly fullName: string | null;
  readonly profilePicturePath: string | null;
  readonly isOwner: boolean;
  readonly isProfilePublic: boolean;
  readonly isPrivateView: boolean;
  readonly stats: UserStatsDto | null;
  readonly latestRatings: readonly RatingDto[] | null;
  readonly lists: readonly UserListSummaryDto[] | null;
}
