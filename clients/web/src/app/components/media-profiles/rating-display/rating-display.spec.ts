import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RatingCriterion } from '@models';
import { RatingDisplay } from './rating-display';

describe('RatingDisplay', () => {
  let component: RatingDisplay;
  let fixture: ComponentFixture<RatingDisplay>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RatingDisplay],
    }).compileComponents();

    fixture = TestBed.createComponent(RatingDisplay);
    fixture.componentRef.setInput('rating', {
      id: 1,
      userName: 'jakub_dev',
      overallScore: 8.5,
      comment: 'Świetny seans.',
      createdAt: '2026-11-12T19:40:00Z',
      updatedAt: '2026-12-20T10:15:00Z',
      subscores: [{ criterion: RatingCriterion.Music, value: 10 }],
    });
    fixture.componentRef.setInput('isOwn', true);
    fixture.componentRef.setInput('showEditButton', true);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render publication and last edit dates for own rating and show subscores without star icon', () => {
    const el: HTMLElement = fixture.nativeElement;
    const datesText = el.querySelector('.review-card__dates')?.textContent ?? '';
    expect(datesText).toContain('12.11.2026');
    expect(datesText).toContain('•');
    expect(datesText).toContain('edytowano 20.12.2026');

    const chipVal = el.querySelector('.subscore-chip__val')?.textContent?.trim();
    expect(chipVal).toBe('10/10');
    expect(chipVal).not.toContain('★');
  });
});
