import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RatingsSummary } from './ratings-summary';

describe('RatingsSummary', () => {
  let component: RatingsSummary;
  let fixture: ComponentFixture<RatingsSummary>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RatingsSummary],
    }).compileComponents();

    fixture = TestBed.createComponent(RatingsSummary);
    fixture.componentRef.setInput('tmdbScore', 8.4);
    fixture.componentRef.setInput('watchNetStats', { average: 8.8, count: 3 });
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render WatchNet, IMDb, Rotten Tomatoes, Metascore, and TMDB pills', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.rating-pill--watchnet')).toBeTruthy();
    expect(el.querySelector('.rating-pill--imdb')).toBeTruthy();
    expect(el.querySelector('.rating-pill--rt')).toBeTruthy();
    expect(el.querySelector('.rating-pill--meta')).toBeTruthy();
    expect(el.querySelector('.rating-pill--tmdb')).toBeTruthy();
  });
});
