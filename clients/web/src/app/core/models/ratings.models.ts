import { RatingCriterion } from './enums.models';
import { MediaItemDto } from './media.models';

export const ALL_RATING_CRITERIA: readonly RatingCriterion[] = [
  RatingCriterion.Plot,
  RatingCriterion.Characters,
  RatingCriterion.Acting,
  RatingCriterion.Music,
  RatingCriterion.Sfx,
];

export const RATING_CRITERION_LABELS: Readonly<Record<RatingCriterion, string>> = {
  [RatingCriterion.Plot]: 'Fabuła',
  [RatingCriterion.Characters]: 'Postacie',
  [RatingCriterion.Acting]: 'Gra aktorska',
  [RatingCriterion.Music]: 'Muzyka',
  [RatingCriterion.Sfx]: 'Efekty / SFX',
};

export function getRatingCriterionLabel(criterion: RatingCriterion): string {
  return RATING_CRITERION_LABELS[criterion] ?? `Kryterium #${criterion}`;
}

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
  readonly media?: MediaItemDto | null;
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
