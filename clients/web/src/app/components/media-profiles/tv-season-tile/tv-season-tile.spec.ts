import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TvSeasonTile } from './tv-season-tile';

describe('TvSeasonTile', () => {
  let component: TvSeasonTile;
  let fixture: ComponentFixture<TvSeasonTile>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TvSeasonTile],
      providers: [
        { provide: PRECONNECT_CHECK_BLOCKLIST, useValue: ['https://image.tmdb.org'] },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(TvSeasonTile);
    fixture.componentRef.setInput('season', {
      id: 3572,
      season_number: 1,
      name: 'Początek drogi',
      overview: 'Opis pierwszego sezonu.',
      air_date: '2008-01-20',
      episode_count: 7,
      poster_path: '/1BP4xYv9ZG4ZVHkL7ocOziBbSYH.jpg',
      vote_average: 8.4,
    });
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render season title, badge, episode count, year, and rating', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(component).toBeTruthy();
    expect(el.querySelector('.season-tile__badge')?.textContent?.trim()).toBe('Sezon 1');
    expect(el.querySelector('.season-tile__title')?.textContent?.trim()).toBe('Początek drogi');
    expect(el.querySelector('.season-tile__meta')?.textContent).toContain('2008');
    expect(el.querySelector('.season-tile__meta')?.textContent).toContain('7 odcinków');
    expect(el.querySelector('.season-tile__score')?.textContent).toContain('8.4');
  });
});
