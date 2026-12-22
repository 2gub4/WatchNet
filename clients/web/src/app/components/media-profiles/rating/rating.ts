import { DecimalPipe } from '@angular/common';
import {
  Component,
  computed,
  effect,
  input,
  output,
  signal,
  untracked,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import {
  ALL_RATING_CRITERIA,
  CreateRatingDto,
  RATING_CONSTRAINTS,
  RatingCriterion,
  RatingDto,
  RatingSubscoreDto,
  getRatingCriterionLabel,
} from '@models';

type CriterionFormGroup = FormGroup<{
  enabled: FormControl<boolean>;
  value: FormControl<number>;
}>;

type SubscoresFormMap = {
  [K in RatingCriterion]: CriterionFormGroup;
};

const STAR_VALUES: readonly number[] = Array.from(
  {
    length:
      RATING_CONSTRAINTS.maxSubscoreValue - RATING_CONSTRAINTS.minSubscoreValue + 1,
  },
  (_, idx) => RATING_CONSTRAINTS.minSubscoreValue + idx,
);

function halfStepScoreValidator(): ValidatorFn {
  return (control: AbstractControl<number>): ValidationErrors | null => {
    const val = control.value;
    if (typeof val !== 'number' || Number.isNaN(val)) {
      return { invalidScore: true };
    }
    if (
      val < RATING_CONSTRAINTS.minOverallScore ||
      val > RATING_CONSTRAINTS.maxOverallScore
    ) {
      return { scoreOutOfRange: true };
    }
    return Number.isInteger(Math.round(val * 100) / 50) ? null : { invalidHalfStep: true };
  };
}

function createCriterionGroup(): CriterionFormGroup {
  return new FormGroup({
    enabled: new FormControl<boolean>(false, { nonNullable: true }),
    value: new FormControl<number>(0, {
      nonNullable: true,
      validators: [Validators.min(0), Validators.max(RATING_CONSTRAINTS.maxSubscoreValue)],
    }),
  });
}

@Component({
  selector: 'wn-rating',
  imports: [ReactiveFormsModule, DecimalPipe],
  templateUrl: './rating.html',
  styleUrls: ['../media-profiles.shared.css', './rating.css'],
})
export class Rating {
  readonly existingRating = input<RatingDto | null>(null);
  readonly locked = input<boolean>(false);
  readonly lockedTooltip = input<string>(
    'Potwierdź adres e-mail by uzyskać pełen dostęp',
  );

  readonly ratingSaved = output<CreateRatingDto>();
  readonly ratingDeleted = output<void>();
  readonly editCancelled = output<void>();

  protected readonly constraints = RATING_CONSTRAINTS;
  protected readonly allCriteria = ALL_RATING_CRITERIA;
  protected readonly starValues = STAR_VALUES;

  protected readonly ratingForm = new FormGroup({
    overallScore: new FormControl<number>(0, {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.min(RATING_CONSTRAINTS.minOverallScore),
        Validators.max(RATING_CONSTRAINTS.maxOverallScore),
        halfStepScoreValidator(),
      ],
    }),
    comment: new FormControl<string>('', {
      nonNullable: true,
      validators: [Validators.maxLength(RATING_CONSTRAINTS.commentMaxLength)],
    }),
    subscores: new FormGroup<SubscoresFormMap>({
      [RatingCriterion.Plot]: createCriterionGroup(),
      [RatingCriterion.Characters]: createCriterionGroup(),
      [RatingCriterion.Acting]: createCriterionGroup(),
      [RatingCriterion.Music]: createCriterionGroup(),
      [RatingCriterion.Sfx]: createCriterionGroup(),
    }),
  });

  protected readonly overallScore = toSignal(
    this.ratingForm.controls.overallScore.valueChanges,
    { initialValue: this.ratingForm.controls.overallScore.value },
  );

  protected readonly commentValue = toSignal(
    this.ratingForm.controls.comment.valueChanges,
    { initialValue: this.ratingForm.controls.comment.value },
  );

  protected readonly subscoresValue = toSignal(
    this.ratingForm.controls.subscores.valueChanges,
    { initialValue: this.ratingForm.controls.subscores.getRawValue() },
  );

  protected readonly hoveredMainScore = signal<number>(0);
  protected readonly hoveredSubscore = signal<{
    readonly criterion: RatingCriterion;
    readonly star: number;
  } | null>(null);

  protected readonly isEditingExisting = computed<boolean>(
    () => !this.locked() && this.existingRating() !== null,
  );

  protected readonly displayedMainScore = computed<number>(() => {
    if (this.locked()) return 0;
    return this.hoveredMainScore() > 0 ? this.hoveredMainScore() : this.overallScore();
  });

  protected readonly isDetailsExpanded = computed<boolean>(
    () => !this.locked() && this.overallScore() >= RATING_CONSTRAINTS.minOverallScore,
  );

  protected readonly usedCommentChars = computed<number>(() => this.commentValue().length);

  protected readonly remainingCommentChars = computed<number>(() =>
    Math.max(0, RATING_CONSTRAINTS.commentMaxLength - this.usedCommentChars()),
  );

  protected readonly isNearCommentLimit = computed<boolean>(
    () => this.remainingCommentChars() <= 150 && this.remainingCommentChars() > 0,
  );

  protected readonly isAtCommentLimit = computed<boolean>(
    () => this.remainingCommentChars() === 0,
  );

  protected readonly canSubmit = computed<boolean>(
    () =>
      !this.locked() &&
      this.overallScore() >= RATING_CONSTRAINTS.minOverallScore &&
      this.usedCommentChars() <= RATING_CONSTRAINTS.commentMaxLength,
  );

  constructor() {
    effect(() => {
      const rating = this.existingRating();
      const isLocked = this.locked();

      untracked(() => {
        this.syncFormWithRating(rating);
        if (isLocked) {
          this.ratingForm.disable({ emitEvent: false });
        } else {
          this.ratingForm.enable({ emitEvent: false });
        }
      });
    });
  }

  selectMainScore(score: number): void {
    if (this.locked()) return;
    const clamped = this.normalizeMainScore(score);
    this.ratingForm.controls.overallScore.setValue(clamped);
    this.ratingForm.controls.overallScore.markAsDirty();
  }

  protected onCommentInput(event: Event): void {
    if (this.locked()) return;
    const target = event.target as HTMLTextAreaElement;
    if (target.value.length > RATING_CONSTRAINTS.commentMaxLength) {
      const truncated = target.value.slice(0, RATING_CONSTRAINTS.commentMaxLength);
      target.value = truncated;
      this.ratingForm.controls.comment.setValue(truncated);
    }
  }

  protected onMainStarMouseMove(star: number, event: MouseEvent): void {
    if (this.locked()) return;
    this.hoveredMainScore.set(this.resolveMainStarFromPointer(star, event));
  }

  protected clearMainStarHover(): void {
    this.hoveredMainScore.set(0);
  }

  protected onMainStarClick(star: number, event: MouseEvent): void {
    if (this.locked()) return;
    this.selectMainScore(this.resolveMainStarFromPointer(star, event));
  }

  protected onMainStarKeydown(event: KeyboardEvent): void {
    if (this.locked()) return;

    const current = this.overallScore();
    if (event.key === 'ArrowRight' || event.key === 'ArrowUp') {
      event.preventDefault();
      const next =
        current < RATING_CONSTRAINTS.minOverallScore
          ? RATING_CONSTRAINTS.minOverallScore
          : Math.min(RATING_CONSTRAINTS.maxOverallScore, current + 0.5);
      this.selectMainScore(next);
    } else if (event.key === 'ArrowLeft' || event.key === 'ArrowDown') {
      event.preventDefault();
      if (current <= RATING_CONSTRAINTS.minOverallScore) {
        this.selectMainScore(RATING_CONSTRAINTS.minOverallScore);
      } else {
        this.selectMainScore(current - 0.5);
      }
    }
  }

  protected getMainStarState(star: number): 'full' | 'half' | 'empty' {
    if (this.locked()) return 'empty';
    const active = this.displayedMainScore();
    if (active >= star) return 'full';
    if (active >= star - 0.5) return 'half';
    return 'empty';
  }

  protected isCriterionEnabled(criterion: RatingCriterion): boolean {
    return this.subscoresValue()[criterion]?.enabled ?? false;
  }

  protected getCriterionScore(criterion: RatingCriterion): number {
    return this.subscoresValue()[criterion]?.value ?? 0;
  }

  toggleCriterionEnabled(criterion: RatingCriterion): void {
    if (this.locked()) return;
    const group = this.ratingForm.controls.subscores.controls[criterion];
    const nextEnabled = !group.controls.enabled.value;
    group.setValue({
      enabled: nextEnabled,
      value: nextEnabled ? group.controls.value.value : 0,
    });
    group.markAsDirty();
  }

  selectCriterionStar(criterion: RatingCriterion, star: number): void {
    if (this.locked()) return;
    const group = this.ratingForm.controls.subscores.controls[criterion];
    if (!group.controls.enabled.value) return;
    group.controls.value.setValue(star);
    group.controls.value.markAsDirty();
  }

  protected setHoveredCriterionStar(criterion: RatingCriterion, star: number): void {
    if (this.locked() || !this.isCriterionEnabled(criterion)) return;
    this.hoveredSubscore.set(star > 0 ? { criterion, star } : null);
  }

  protected isCriterionStarFilled(criterion: RatingCriterion, star: number): boolean {
    if (this.locked() || !this.isCriterionEnabled(criterion)) return false;
    const hovered = this.hoveredSubscore();
    const active =
      hovered && hovered.criterion === criterion
        ? hovered.star
        : this.getCriterionScore(criterion);
    return star <= active;
  }

  protected criterionLabel(criterion: RatingCriterion): string {
    return getRatingCriterionLabel(criterion);
  }

  onCancel(): void {
    if (this.locked()) return;
    this.hoveredMainScore.set(0);
    this.hoveredSubscore.set(null);

    const existing = this.existingRating();
    if (existing !== null) {
      this.syncFormWithRating(existing);
      this.editCancelled.emit();
      return;
    }

    this.syncFormWithRating(null);
  }

  onDelete(): void {
    if (this.locked() || !this.isEditingExisting()) return;
    this.hoveredMainScore.set(0);
    this.hoveredSubscore.set(null);
    this.ratingDeleted.emit();
  }

  onSubmit(): void {
    if (this.locked()) return;
    if (this.ratingForm.invalid || !this.canSubmit()) {
      this.ratingForm.markAllAsTouched();
      return;
    }

    const raw = this.ratingForm.getRawValue();
    const subscores: RatingSubscoreDto[] = [];

    for (const criterion of ALL_RATING_CRITERIA) {
      const entry = raw.subscores[criterion];
      if (entry.enabled && entry.value >= RATING_CONSTRAINTS.minSubscoreValue) {
        subscores.push({ criterion, value: entry.value });
      }
    }

    const trimmedComment = raw.comment.slice(0, RATING_CONSTRAINTS.commentMaxLength).trim();
    this.ratingSaved.emit({
      overallScore: raw.overallScore,
      comment: trimmedComment.length > 0 ? trimmedComment : null,
      subscores,
    });
  }

  private syncFormWithRating(rating: RatingDto | null): void {
    this.hoveredMainScore.set(0);
    this.hoveredSubscore.set(null);

    const byCriterion = new Map<RatingCriterion, number>();
    for (const sub of rating?.subscores ?? []) {
      byCriterion.set(sub.criterion, sub.value);
    }

    this.ratingForm.controls.overallScore.setValue(
      rating ? this.normalizeMainScore(rating.overallScore) : 0,
    );
    this.ratingForm.controls.comment.setValue(
      (rating?.comment ?? '').slice(0, RATING_CONSTRAINTS.commentMaxLength),
    );

    for (const criterion of ALL_RATING_CRITERIA) {
      const subVal = byCriterion.get(criterion);
      const group = this.ratingForm.controls.subscores.controls[criterion];
      group.setValue({
        enabled: typeof subVal === 'number' && subVal >= RATING_CONSTRAINTS.minSubscoreValue,
        value: subVal ?? 0,
      });
    }

    this.ratingForm.markAsPristine();
    this.ratingForm.markAsUntouched();
  }

  private resolveMainStarFromPointer(star: number, event: MouseEvent): number {
    if (star <= RATING_CONSTRAINTS.minOverallScore) {
      return RATING_CONSTRAINTS.minOverallScore;
    }

    const target = event.currentTarget as HTMLElement | null;
    if (!target) {
      return star;
    }

    const rect = target.getBoundingClientRect();
    if (rect.width <= 0) {
      return star;
    }

    const offsetX = event.clientX - rect.left;
    return offsetX < rect.width / 2 ? star - 0.5 : star;
  }

  private normalizeMainScore(score: number): number {
    const snapped = Math.round(score * 2) / 2;
    return Math.min(
      RATING_CONSTRAINTS.maxOverallScore,
      Math.max(RATING_CONSTRAINTS.minOverallScore, snapped),
    );
  }
}
