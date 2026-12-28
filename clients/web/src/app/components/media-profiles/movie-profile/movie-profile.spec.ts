import { PRECONNECT_CHECK_BLOCKLIST } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { computed, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '@env/environment';
import { RatingCriterion, UserType } from '@models';
import { CurrentUserService } from '@shared/current-user.service';
import { MovieProfile } from './movie-profile';
import { MOCK_MOVIE_PROFILE_RESPONSE } from './movie-profile.mock';

describe('MovieProfile', () => {
  let component: MovieProfile;
  let fixture: ComponentFixture<MovieProfile>;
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
      imports: [MovieProfile],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: CurrentUserService, useValue: mockCurrentUser },
        { provide: PRECONNECT_CHECK_BLOCKLIST, useValue: ['https://image.tmdb.org'] },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(MovieProfile);
    fixture.componentRef.setInput('id', 11);
    component = fixture.componentInstance;
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/movie/11`);
    req.flush(MOCK_MOVIE_PROFILE_RESPONSE);
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should display movie data from profileData httpResource and render subcomponents', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.hero-title')?.textContent?.trim()).toBe(
      'Gwiezdne wojny: Część IV – Nowa nadzieja',
    );
    expect(el.querySelector('.hero-original-title')?.textContent).toContain('Star Wars');
    expect(el.querySelector('.hero-original-title')?.textContent).toContain('1977');
    expect(el.querySelector('.media-tagline')?.textContent).toContain(
      'Dawno, dawno temu w odległej galaktyce...',
    );
    const factLabels = component.productionFacts().map((f) => f.label);
    expect(factLabels).toContain('Budżet');
    expect(factLabels).toContain('Przychód (Box office)');
    expect(factLabels).toContain('Głosy TMDB');
    expect(factLabels).toContain('Popularność TMDB');
    expect(el.querySelector('wn-creators')).toBeTruthy();
    expect(el.querySelectorAll('wn-creators wn-creator-tile').length).toBeGreaterThan(0);
    expect(el.querySelector('wn-ratings-summary .rating-pill--rt')).toBeTruthy();
    expect(el.querySelector('wn-ratings-summary .rating-pill--meta')).toBeTruthy();
    expect(el.querySelector('wn-ratings-summary .rating-pill--tmdb')).toBeTruthy();
    expect(el.querySelectorAll('wn-production-details .company-logo-tile').length).toBe(2);
    expect(el.querySelectorAll('wn-cast-member-tile').length).toBe(
      MOCK_MOVIE_PROFILE_RESPONSE.details.credits?.cast.length,
    );
    expect(el.querySelector('wn-watch-providers')).toBeTruthy();
  });

  it('should hide side actions and opinion box for visitor and lock them with tooltip for limited', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.hero-side-actions')).toBeTruthy();

    mockUserType.set('visitor');
    await fixture.whenStable();
    expect(el.querySelector('.hero-side-actions')).toBeNull();
    expect(el.querySelector('.opinion-box')).toBeNull();

    mockUserType.set('limited');
    await fixture.whenStable();
    const heroActions = el.querySelector('.hero-side-actions');
    const opinionBox = el.querySelector('.opinion-box');
    expect(heroActions?.getAttribute('data-tooltip')).toContain('Potwierdź adres e-mail');
    expect(opinionBox?.classList.contains('opinion-box--locked')).toBe(true);
  });

  it('should render wn-rating-display with dates and update rating with edit timestamp on save', async () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('wn-rating')).toBeNull();

    const editBtn = el.querySelector<HTMLButtonElement>('.review-edit-btn');
    expect(editBtn).toBeTruthy();
    editBtn?.click();
    await fixture.whenStable();
    expect(el.querySelector('wn-rating')).toBeTruthy();

    component.onRatingSaved({
      overallScore: 9.5,
      comment: 'Rewelacja!',
      subscores: [{ criterion: RatingCriterion.Music, value: 10 }],
    });
    await fixture.whenStable();

    expect(component.userRating()?.overallScore).toBe(9.5);
    expect(component.userRating()?.updatedAt).toBeTruthy();
    expect(el.querySelector('wn-rating-display .review-card__dates')?.textContent).toContain(
      'edytowano',
    );
  });

  it('should cap cast preview at 10 items and expand/collapse in place when cast exceeds 10', async () => {
    const baseCast = MOCK_MOVIE_PROFILE_RESPONSE.details.credits!.cast[0];
    const largeCast = Array.from({ length: 14 }, (_, idx) => ({
      ...baseCast,
      id: 100 + idx,
      credit_id: `credit-${idx}`,
      name: `Aktor ${idx + 1}`,
      order: idx,
    }));

    fixture.componentRef.setInput('id', 12);
    TestBed.tick();

    const req = httpTesting.expectOne(`${environment.apiUrl}/movie/12`);
    req.flush({
      ...MOCK_MOVIE_PROFILE_RESPONSE,
      details: {
        ...MOCK_MOVIE_PROFILE_RESPONSE.details,
        id: 12,
        credits: {
          cast: largeCast,
          crew: MOCK_MOVIE_PROFILE_RESPONSE.details.credits?.crew ?? [],
        },
      },
    });
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('wn-cast-member-tile').length).toBe(10);

    const toggleBtn = el.querySelector<HTMLButtonElement>('.expand-toggle-btn');
    expect(toggleBtn?.textContent).toContain('14');
    toggleBtn?.click();
    await fixture.whenStable();

    expect(el.querySelectorAll('wn-cast-member-tile').length).toBe(14);
  });

  it('should refetch profileData when currentUser.userId changes', async () => {
    mockUserId.set('user-2');
    TestBed.tick();

    const refetchReq = httpTesting.expectOne(`${environment.apiUrl}/movie/11`);
    refetchReq.flush(MOCK_MOVIE_PROFILE_RESPONSE);
    await fixture.whenStable();

    expect(component.profileData.hasValue()).toBe(true);
  });
});
