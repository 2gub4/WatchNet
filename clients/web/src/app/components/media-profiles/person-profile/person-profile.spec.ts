import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { computed, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '@env/environment';
import { Gender, PersonProfileDto, UserType } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { PersonProfile } from './person-profile';

const MOCK_PERSON_PROFILE: PersonProfileDto = {
  details: {
    id: 17419,
    imdb_id: 'nm0186505',
    name: 'Bryan Cranston',
    gender: Gender.Male,
    birthday: '1956-03-07',
    deathday: null,
    profile_path: '/7Jahy5LZX2Fo8fGJltMreAI49hC.jpg',
    biography: 'Amerykański aktor filmowy, telewizyjny oraz reżyser i producent.',
    known_for_department: 'Acting',
    place_of_birth: 'Hollywood, Los Angeles, California, USA',
    popularity: 44.8,
    combined_credits: {
      cast: [
        ...Array.from({ length: 12 }, (_, idx) => ({
          id: 1000 + idx,
          credit_id: `movie-cast-${idx}`,
          media_type: 'movie' as const,
          title: `Film ${idx + 1}`,
          character: `Bohater ${idx + 1}`,
          poster_path: '/6FfCtAuVAW8XJjZ7eWeLibRLWTw.jpg',
          backdrop_path: '/2w4xG178RpB4MDAIfTkqAuSJzec.jpg',
          release_date: '2015-10-10',
          popularity: 30 - idx,
        })),
        ...Array.from({ length: 11 }, (_, idx) => ({
          id: 2000 + idx,
          credit_id: `tv-cast-${idx}`,
          media_type: 'tv' as const,
          name: `Serial ${idx + 1}`,
          character: `Postać ${idx + 1}`,
          poster_path: '/ggFHVNu6YYI5L9pCfOacjizRGt.jpg',
          backdrop_path: null,
          first_air_date: '2008-01-20',
          popularity: 25 - idx,
          episode_count: 10 + idx,
        })),
      ],
      crew: Array.from({ length: 7 }, (_, idx) => ({
        id: 3000 + idx,
        credit_id: `crew-prod-${idx}`,
        media_type: idx % 2 === 0 ? ('movie' as const) : ('tv' as const),
        title: idx % 2 === 0 ? `Produkcja ${idx + 1}` : undefined,
        name: idx % 2 !== 0 ? `Serial prod. ${idx + 1}` : undefined,
        department: idx % 2 === 0 ? 'Directing' : 'Production',
        job: idx % 2 === 0 ? 'Director' : 'Executive Producer',
        poster_path: '/6FfCtAuVAW8XJjZ7eWeLibRLWTw.jpg',
        backdrop_path: null,
        release_date: '2019-05-01',
        popularity: 20 - idx,
      })),
    },
  },
  containingLists: [],
};

describe('PersonProfile', () => {
  let component: PersonProfile;
  let fixture: ComponentFixture<PersonProfile>;
  let httpTesting: HttpTestingController;
  const mockUserType = signal<UserType>('confirmed');
  const mockUserId = signal<string | null>('user-1');
  const mockCurrentUser = {
    userId: mockUserId,
    userType: mockUserType,
    isVisitor: computed(() => mockUserType() === 'visitor'),
    isLimited: computed(() => mockUserType() === 'limited'),
    isConfirmed: computed(() => mockUserType() === 'confirmed'),
  };

  beforeEach(async () => {
    mockUserType.set('confirmed');
    mockUserId.set('user-1');

    await TestBed.configureTestingModule({
      imports: [PersonProfile],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: CurrentUserService, useValue: mockCurrentUser },
        { provide: PRECONNECT_CHECK_BLOCKLIST, useValue: ['https://image.tmdb.org'] },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(PersonProfile);
    fixture.componentRef.setInput('id', 17419);
    component = fixture.componentInstance;
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/person/17419`);
    req.flush(MOCK_PERSON_PROFILE);
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should render person bio, personal details, follow button, and 10/10/5 categorized credits with inline expansion', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.hero-title')?.textContent?.trim()).toBe('Bryan Cranston');
    expect(component.portraitUrl()).toContain('/h632/');

    const followBtn = el.querySelector<HTMLButtonElement>('.person-follow-btn');
    expect(followBtn).toBeTruthy();
    expect(component.isFollowedCreator()).toBe(false);
    followBtn?.click();
    await fixture.whenStable();
    expect(component.isFollowedCreator()).toBe(true);

    expect(component.knownForCredits().length).toBe(5);

    expect(component.creditSections().map((s) => s.kind)).toEqual([
      'movies',
      'tv',
      'productions',
    ]);

    expect(component.visibleMovieCredits().length).toBe(10);
    expect(component.visibleTvCredits().length).toBe(10);
    expect(component.visibleProductionCredits().length).toBe(5);

    component.toggleMoviesExpanded();
    component.toggleTvExpanded();
    component.toggleProductionsExpanded();
    await fixture.whenStable();

    expect(component.visibleMovieCredits().length).toBe(12);
    expect(component.visibleTvCredits().length).toBe(11);
    expect(component.visibleProductionCredits().length).toBe(7);
  });

  it('should place directed/produced credits first when known_for_department is Directing', async () => {
    fixture.componentRef.setInput('id', 525);
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/person/525`);
    req.flush({
      ...MOCK_PERSON_PROFILE,
      details: {
        ...MOCK_PERSON_PROFILE.details,
        id: 525,
        name: 'Christopher Nolan',
        known_for_department: 'Directing',
      },
    });
    await fixture.whenStable();

    expect(component.creditSections().map((s) => s.kind)).toEqual([
      'productions',
      'movies',
      'tv',
    ]);
    expect(component.knownForCredits()[0]?.key).toContain('known-for-');
  });

  it('should sort filmography chronologically from newest by default, exclude TV programs while keeping non-TV self appearances, and render aliases and homepage', async () => {
    fixture.componentRef.setInput('id', 21127);
    TestBed.tick();

    const manyMovies = Array.from({ length: 34 }, (_, idx) => ({
      id: 5000 + idx,
      credit_id: `bobby-movie-${idx}`,
      order: idx % 5,
      media_type: 'movie' as const,
      title: `Film pełnometrażowy ${idx + 1}`,
      character: `Rola ${idx + 1}`,
      genre_ids: [18],
      poster_path: '/6FfCtAuVAW8XJjZ7eWeLibRLWTw.jpg',
      backdrop_path: null,
      release_date: `${1993 + idx}-06-15`,
      popularity: 10 + (idx % 7),
      vote_average: 7.2,
      vote_count: 800,
    }));

    const newestLowPopularityMovie = {
      id: 9999,
      credit_id: 'bobby-newest',
      order: 1,
      media_type: 'movie' as const,
      title: 'Najnowsza Premiera 2027',
      character: 'Główny Bohater',
      genre_ids: [18, 53],
      poster_path: '/6FfCtAuVAW8XJjZ7eWeLibRLWTw.jpg',
      backdrop_path: null,
      release_date: '2027-02-10',
      popularity: 1.4,
      vote_average: 0,
      vote_count: 0,
    };

    const documentarySelfAppearance = {
      id: 9998,
      credit_id: 'bobby-doc-self',
      order: 2,
      media_type: 'movie' as const,
      title: 'Dokument o kinie',
      character: 'Self',
      genre_ids: [99],
      poster_path: '/6FfCtAuVAW8XJjZ7eWeLibRLWTw.jpg',
      backdrop_path: null,
      release_date: '2026-06-01',
      popularity: 12,
      vote_average: 7.5,
      vote_count: 150,
    };

    const talkShowAppearance = {
      id: 8888,
      credit_id: 'bobby-talk-show',
      media_type: 'tv' as const,
      name: 'The Tonight Show',
      character: 'Self - Guest',
      genre_ids: [10767],
      poster_path: '/ggFHVNu6YYI5L9pCfOacjizRGt.jpg',
      backdrop_path: null,
      first_air_date: '2027-03-01',
      popularity: 420,
      vote_average: 6.5,
      vote_count: 300,
      episode_count: 4,
    };

    const realityShowAppearance = {
      id: 8887,
      credit_id: 'bobby-reality',
      media_type: 'tv' as const,
      name: 'Celebrity Reality',
      character: 'Self',
      genre_ids: [10764],
      poster_path: '/ggFHVNu6YYI5L9pCfOacjizRGt.jpg',
      backdrop_path: null,
      first_air_date: '2026-09-01',
      popularity: 210,
      vote_average: 6.0,
      vote_count: 100,
      episode_count: 2,
    };

    const scriptedSeries = {
      id: 7777,
      credit_id: 'bobby-series',
      media_type: 'tv' as const,
      name: 'Boardwalk Empire',
      character: 'Gyp Rosetti',
      genre_ids: [18, 80],
      poster_path: '/ggFHVNu6YYI5L9pCfOacjizRGt.jpg',
      backdrop_path: null,
      first_air_date: '2010-09-19',
      popularity: 85,
      vote_average: 8.4,
      vote_count: 2400,
      episode_count: 12,
    };

    const req = httpTesting.expectOne(`${environment.apiUrl}/person/21127`);
    req.flush({
      details: {
        ...MOCK_PERSON_PROFILE.details,
        id: 21127,
        name: 'Bobby Cannavale',
        also_known_as: ['Robert Cannavale', 'Robert Michael Cannavale'],
        homepage: 'https://example.com/bobby',
        combined_credits: {
          cast: [
            ...manyMovies,
            newestLowPopularityMovie,
            documentarySelfAppearance,
            talkShowAppearance,
            realityShowAppearance,
            scriptedSeries,
          ],
          crew: [],
        },
      },
      containingLists: [],
    });
    await fixture.whenStable();

    expect(component.knownForCredits().some((c) => c.id === 8888 || c.id === 8887)).toBe(false);
    expect(component.movieCastCredits().length).toBe(36);
    expect(component.movieCastCredits()[0]?.title).toBe('Najnowsza Premiera 2027');
    expect(component.movieCastCredits().some((c) => c.id === 9998)).toBe(true);

    expect(component.tvCastCredits().length).toBe(1);
    expect(component.tvCastCredits()[0]?.id).toBe(7777);

    const factLabels = component.personFacts().map((f) => f.label);
    expect(factLabels).toContain('Znany także jako');
    expect(factLabels).toContain('Strona oficjalna');

    component.toggleMoviesExpanded();
    await fixture.whenStable();
    expect(component.visibleMovieCredits().length).toBe(36);
  });

  it('should hide follow action for visitor and lock it for limited accounts', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.person-follow-btn')).toBeTruthy();

    mockUserType.set('visitor');
    await fixture.whenStable();
    expect(el.querySelector('.hero-side-actions')).toBeNull();

    mockUserType.set('limited');
    await fixture.whenStable();
    const followBtn = el.querySelector<HTMLButtonElement>('.person-follow-btn');
    expect(followBtn?.disabled).toBe(true);
    expect(el.querySelector('.hero-side-actions')?.getAttribute('data-tooltip')).toContain(
      'Potwierdź adres e-mail',
    );
  });
});
