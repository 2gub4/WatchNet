import { DecimalPipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';
import {
  RATING_CONSTRAINTS,
  RatingCriterion,
  RatingDto,
  getRatingCriterionLabel,
} from '@models';

@Component({
  selector: 'wn-rating-display',
  imports: [DecimalPipe],
  templateUrl: './rating-display.html',
  styleUrl: './rating-display.css',
})
export class RatingDisplay {
  readonly rating = input.required<RatingDto>();
  readonly isOwn = input<boolean>(false);
  readonly showEditButton = input<boolean>(false);

  readonly editRequested = output<void>();

  protected readonly constraints = RATING_CONSTRAINTS;

  protected readonly authorHandle = computed<string>(() => {
    const name = this.rating().userName?.trim();
    if (name) return name;
    return this.isOwn() ? 'Ty' : 'użytkownik';
  });

  protected readonly formattedCreatedAt = computed<string>(() =>
    this.formatIsoDate(this.rating().createdAt),
  );

  protected readonly formattedUpdatedAt = computed<string | null>(() => {
    const updated = this.rating().updatedAt;
    if (!updated) return null;
    return this.formatIsoDate(updated);
  });

  protected criterionLabel(criterion: RatingCriterion): string {
    return getRatingCriterionLabel(criterion);
  }

  protected onEditClick(): void {
    this.editRequested.emit();
  }

  private formatIsoDate(iso: string): string {
    const datePart = iso.slice(0, 10);
    const parts = datePart.split('-');
    if (parts.length !== 3) return datePart;
    return `${parts[2]}.${parts[1]}.${parts[0]}`;
  }
}
