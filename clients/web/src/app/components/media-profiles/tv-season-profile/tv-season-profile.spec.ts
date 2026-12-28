import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { computed, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '@env/environment';
import { TmdbTvSeasonDto, TvSeasonProfileDto, UserType } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { TvSeasonProfile } from './tv-season-profile';

const MOCK_SEASON: TmdbTvSeasonDto = {
  id: 3572,
  season_number: 1,
  name: 'Sezon 1',
  overview: 'Pierwszy sezon serialu.',
  air_date: '2008-01-20',
  poster_path: '/1BP4xYv9ZG4ZVHkL7ocOziBbSYH.jpg',
  vote_average: 8.3,
  episodes: [
    {
      id: 62085,
      season_number: 1,
      episode_number: 1,
      name: 'Pilot',
      air_date: '2008-01-20',
      runtime: 58,
      overview: 'Walter dowiaduje się o diagnozie.',
      still_path: '/ydlY3iPfeOAvu8gVqrxPoMvzNCn.jpg',
      vote_average: 8.5,
    },
    {
      id: 62086,
      season_number: 1,
      episode_number: 2,
      name: 'Cat’s in the Bag...',
      air_date: '2008-01-27',
      runtime: 48,
      overview: null,
      still_path: null,
      vote_average: 8.2,
    },
  ],
  credits: {
    cast: [],
    crew: [],
  },
};

const MOCK_SEASON_PROFILE: TvSeasonProfileDto = {
  details: MOCK_SEASON,
  streamingLink: 'https://example.com/tv/1396-breaking-bad?streaming=true',
};

describe('TvSeasonProfile', () => {
  let component: TvSeasonProfile;
  let fixture: ComponentFixture<TvSeasonProfile>;
  let httpTesting: HttpTestingController;
  const mockUserType = signal<UserType>('visitor');
  const mockUserId = signal<string | null>(null);
  const mockCurrentUser = {
    userId: mockUserId,
    userType: mockUserType,
    isVisitor: computed(() => mockUserType() === 'visitor'),
    isLimited: computed(() => mockUserType() === 'limited'),
    isConfirmed: computed(() => mockUserType() === 'confirmed'),
  };

  beforeEach(async () => {
    mockUserType.set('visitor');
    mockUserId.set(null);

    await TestBed.configureTestingModule({
      imports: [TvSeasonProfile],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: CurrentUserService, useValue: mockCurrentUser },
        { provide: PRECONNECT_CHECK_BLOCKLIST, useValue: ['https://image.tmdb.org'] },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(TvSeasonProfile);
    fixture.componentRef.setInput('id', 1396);
    fixture.componentRef.setInput('seasonNumber', 1);
    component = fixture.componentInstance;
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/tv-series/1396/seasons/1`);
    req.flush(MOCK_SEASON_PROFILE);
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should render season preview, hide watch button for visitors, and show watch link for confirmed users', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(component).toBeTruthy();
    expect(el.querySelector('.hero-title')?.textContent?.trim()).toBe('Sezon 1');
    expect(el.querySelector('.season-back-link')?.getAttribute('href')).toBe('/tv/1396');
    expect(el.querySelectorAll('.episode-card').length).toBe(2);

    expect(el.querySelector('wn-rating')).toBeNull();
    expect(el.querySelector('.play-source-btn')).toBeNull();

    mockUserType.set('confirmed');
    await fixture.whenStable();

    const watchLink = el.querySelector<HTMLAnchorElement>('a.play-source-btn');
    expect(watchLink).toBeTruthy();
    expect(watchLink?.getAttribute('href')).toBe(MOCK_SEASON_PROFILE.streamingLink);
  });
});
