import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CreateRatingDto, RATING_CONSTRAINTS, RatingCriterion } from '@models';
import { Rating } from './rating';

describe('Rating (wn-rating)', () => {
  let component: Rating;
  let fixture: ComponentFixture<Rating>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Rating],
    }).compileComponents();

    fixture = TestBed.createComponent(Rating);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should hide subscores, comment textarea, and buttons before main stars are selected', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('.star-rating-row > .star-btn').length).toBe(10);
    expect(el.querySelector('.subscores-editor')).toBeNull();
    expect(el.querySelector('.opinion-textarea')).toBeNull();
    expect(el.querySelector('.opinion-box__actions')).toBeNull();
  });

  it('should reveal subscores, comment, and Cancel/Submit buttons upon picking half-star score, and collapse on Cancel', async () => {
    const el: HTMLElement = fixture.nativeElement;
    const eighthStar = el.querySelectorAll<HTMLButtonElement>('.star-rating-row > .star-btn')[7];

    vi.spyOn(eighthStar, 'getBoundingClientRect').mockReturnValue({
      left: 0,
      width: 26,
      top: 0,
      right: 26,
      bottom: 26,
      height: 26,
      x: 0,
      y: 0,
      toJSON: () => ({}),
    });

    eighthStar.dispatchEvent(new MouseEvent('click', { bubbles: true, clientX: 6 }));
    await fixture.whenStable();

    expect(eighthStar.classList.contains('is-half')).toBe(true);
    expect(el.querySelector('.subscores-editor')).toBeTruthy();
    expect(el.querySelector('.opinion-textarea')).toBeTruthy();

    const cancelBtn = el.querySelector<HTMLButtonElement>('.opinion-cancel-btn');
    expect(cancelBtn).toBeTruthy();

    cancelBtn?.click();
    await fixture.whenStable();

    expect(el.querySelector('.subscores-editor')).toBeNull();
    expect(el.querySelector('.opinion-textarea')).toBeNull();
    expect(el.querySelector('.opinion-cancel-btn')).toBeNull();
  });

  it('should enforce character limiter from RATING_CONSTRAINTS and submit Reactive Form', async () => {
    const savedPayloads: CreateRatingDto[] = [];
    component.ratingSaved.subscribe((dto) => savedPayloads.push(dto));

    component.selectMainScore(8.5);
    component.toggleCriterionEnabled(RatingCriterion.Music);
    component.selectCriterionStar(RatingCriterion.Music, 10);
    await fixture.whenStable();

    const textarea = fixture.nativeElement.querySelector(
      '.opinion-textarea',
    ) as HTMLTextAreaElement;
    const overlong = 'a'.repeat(RATING_CONSTRAINTS.commentMaxLength + 25);
    textarea.value = overlong;
    textarea.dispatchEvent(new Event('input'));
    await fixture.whenStable();

    expect(textarea.value.length).toBe(RATING_CONSTRAINTS.commentMaxLength);
    expect(
      fixture.nativeElement.querySelector('.opinion-char-counter')?.textContent?.trim(),
    ).toBe(`${RATING_CONSTRAINTS.commentMaxLength} / ${RATING_CONSTRAINTS.commentMaxLength}`);

    textarea.value = '  Genialna ścieżka dźwiękowa!  ';
    textarea.dispatchEvent(new Event('input'));
    await fixture.whenStable();

    const form = fixture.nativeElement.querySelector('form') as HTMLFormElement;
    form.dispatchEvent(new Event('submit'));
    await fixture.whenStable();

    expect(savedPayloads).toEqual([
      {
        overallScore: 8.5,
        comment: 'Genialna ścieżka dźwiękowa!',
        subscores: [{ criterion: RatingCriterion.Music, value: 10 }],
      },
    ]);
  });
});
