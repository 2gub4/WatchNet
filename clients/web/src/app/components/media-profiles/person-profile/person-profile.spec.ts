import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '@env/environment';
import { Gender, PersonProfileDto } from '@models';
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

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PersonProfile],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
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
  });
});
