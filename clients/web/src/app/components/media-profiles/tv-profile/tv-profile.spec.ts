import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { computed, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '@env/environment';
import { Gender, TvSeriesProfileDto, UserType } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { TvProfile } from './tv-profile';

const MOCK_TV_PROFILE: TvSeriesProfileDto = {
  details: {
    id: 1396,
    imdbId: 'tt0903747',
    name: 'Breaking Bad',
    original_name: 'Breaking Bad',
    tagline: 'Remember my name.',
    type: 'Scripted',
    in_production: false,
    poster_path: '/ggFHVNu6YYI5L9pCfOacjizRGt.jpg',
    backdrop_path: '/tsRy63Mu5cu8etL1X7ZLyf7UP1M.jpg',
    first_air_date: '2008-01-20',
    last_air_date: '2013-09-29',
    status: 'Ended',
    vote_average: 8.9,
    vote_count: 14500,
    popularity: 280.4,
    number_of_episodes: 62,
    number_of_seasons: 5,
    seasons: [
      {
        id: 3577,
        season_number: 0,
        name: 'Odcinki specjalne',
        overview: 'Materiały dodatkowe.',
        air_date: '2009-02-17',
        episode_count: 9,
        poster_path: null,
        vote_average: 0,
      },
      {
        id: 3572,
        season_number: 1,
        name: 'Sezon 1',
        overview: 'Początek historii Waltera White’a.',
        air_date: '2008-01-20',
        episode_count: 7,
        poster_path: '/1BP4xYv9ZG4ZVHkL7ocOziBbSYH.jpg',
        vote_average: 8.3,
      },
    ],
    overview: 'Nauczyciel chemii podejmuje ryzykowną grę.',
    original_language: 'en',
    homepage: 'https://www.sonypictures.com/tv/breakingbad',
    created_by: [
      {
        id: 66633,
        name: 'Vince Gilligan',
        gender: Gender.Male,
        profile_path: '/z3E0DhBg1V1PZVEtS9vfFPzOWYB.jpg',
        credit_id: '52542286760ee31328001a7b',
      },
    ],
    origin_country: ['US'],
    production_companies: [],
    aggregate_credits: {
      cast: [
        {
          id: 17419,
          order: 0,
          name: 'Bryan Cranston',
          gender: Gender.Male,
          profile_path: '/7Jahy5LZX2Fo8fGJltMreAI49hC.jpg',
          character: 'Walter White',
          total_episode_count: 62,
          popularity: 42.1,
          known_for_department: 'Acting',
          credit_id: '52542282760ee313280017f9',
        },
      ],
      crew: [],
    },
    genres: [{ id: 18, name: 'Dramat' }],
    watchProviders: null,
    last_episode_to_air: null,
    next_episode_to_air: null,
    networks: [
      {
        id: 174,
        name: 'AMC',
        logo_path: '/pmvRmATOCaDykE6JrVoeYxlFHw3.png',
        homepage: null,
        origin_country: 'US',
        headquarters: null,
      },
    ],
  },
  containingLists: [1],
  watchNetRatings: [],
};

describe('TvProfile', () => {
  let component: TvProfile;
  let fixture: ComponentFixture<TvProfile>;
  let httpTesting: HttpTestingController;
  const mockUserType = signal<UserType>('confirmed');
  const mockUserId = signal<string | null>('user-1');
  const mockCurrentUser = {
    userId: mockUserId,
    userType: mockUserType,
    isVisitor: computed(() => mockUserType() === 'visitor'),
    isLimited: computed(() => mockUserType() === 'limited'),
    isConfirmed: computed(() => mockUserType() === 'confirmed'),
    username: signal<string | null>('jakub_dev'),
  };

  beforeEach(async () => {
    mockUserType.set('confirmed');
    mockUserId.set('user-1');

    await TestBed.configureTestingModule({
      imports: [TvProfile],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: CurrentUserService, useValue: mockCurrentUser },
        { provide: PRECONNECT_CHECK_BLOCKLIST, useValue: ['https://image.tmdb.org'] },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(TvProfile);
    fixture.componentRef.setInput('id', 1396);
    component = fixture.componentInstance;
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/tv-series/1396`);
    req.flush(MOCK_TV_PROFILE);
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should render TV series details, season tiles linking to season profile, and cast', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.hero-title')?.textContent?.trim()).toBe('Breaking Bad');
    expect(el.querySelector('.hero-year')?.textContent).toContain('2008–2013');
    expect(el.querySelector('.media-tagline')?.textContent).toContain('Remember my name.');

    const factLabels = component.productionFacts().map((f) => f.label);
    expect(factLabels).toContain('Typ serialu');
    expect(factLabels).toContain('W produkcji');
    expect(factLabels).toContain('Głosy TMDB');
    expect(factLabels).toContain('Popularność TMDB');

    const seasonLinks = el.querySelectorAll<HTMLAnchorElement>('.season-tile-link');
    expect(seasonLinks.length).toBe(2);
    expect(seasonLinks[0].getAttribute('href')).toBe('/tv/1396/season/1');
    expect(seasonLinks[1].getAttribute('href')).toBe('/tv/1396/season/0');

    expect(el.querySelectorAll('wn-tv-season-tile').length).toBe(2);
    expect(el.querySelectorAll('wn-cast-member-tile').length).toBe(1);
    expect(component.isFavorite()).toBe(true);
  });

  it('should adapt actions and opinion box visibility to CurrentUserService userType', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.hero-side-actions')).toBeTruthy();

    mockUserType.set('visitor');
    await fixture.whenStable();
    expect(el.querySelector('.hero-side-actions')).toBeNull();
    expect(el.querySelector('wn-rating')).toBeNull();

    mockUserType.set('limited');
    await fixture.whenStable();
    expect(el.querySelector('.hero-side-actions')?.getAttribute('data-tooltip')).toContain(
      'Potwierdź adres e-mail',
    );
    expect(el.querySelector('.opinion-box')?.classList.contains('opinion-box--locked')).toBe(true);
  });
});
