import { RatingCriterion } from './enums.models';

export interface RatingSubscoreDto {
  readonly criterion: RatingCriterion;
  readonly value: number;
}

export interface RatingDto {
  readonly id: number;
  readonly userName: string | null;
  readonly overallScore: number;
  readonly comment: string | null;
  readonly createdAt: string;
  readonly updatedAt: string | null;
  readonly subscores: readonly RatingSubscoreDto[];
}

export interface CreateRatingDto {
  readonly overallScore: number;
  readonly comment?: string | null;
  readonly subscores?: readonly RatingSubscoreDto[] | null;
}

export interface UpdateRatingDto {
  readonly overallScore: number;
  readonly comment?: string | null;
  readonly subscores?: readonly RatingSubscoreDto[] | null;
}
