import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthService } from '@core/auth/auth.service';
import { environment } from '@env/environment';
import { MediaType } from '@models';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { NavigationContextService } from '@shared/navigation-context.service';
import { NavBar } from './nav-bar';

const createLocalStorageMock = () => {
  const store = new Map<string, unknown>();
  return {
    getItem: <T>(key: string): T | null => (store.has(key) ? (store.get(key) as T) : null),
    setItem: <T>(key: string, value: T): void => {
      store.set(key, value);
    },
    removeItem: (key: string): void => {
      store.delete(key);
    },
    clear: (): void => {
      store.clear();
    },
  };
};

function createTestJwt(payload: Record<string, unknown>): string {
  const encode = (obj: Record<string, unknown>) =>
    btoa(JSON.stringify(obj)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
  return `${encode({ alg: 'HS256', typ: 'JWT' })}.${encode(payload)}.signature`;
}

describe('NavBar', () => {
  let component: NavBar;
  let fixture: ComponentFixture<NavBar>;
  let router: Router;
  let navContext: NavigationContextService;
  let authService: AuthService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NavBar],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([
          { path: 'movies', component: NavBar, data: { mediaType: MediaType.Movie, isFeedPage: true } },
          { path: 'tv', component: NavBar, data: { mediaType: MediaType.TvSeries, isFeedPage: true } },
          { path: 'movie/:id', component: NavBar, data: { mediaType: MediaType.Movie, isProfilePage: true } },
          { path: 'user/:username', component: NavBar },
          { path: 'lists', component: NavBar },
          { path: 'settings', component: NavBar },
        ]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    router = TestBed.inject(Router);
    navContext = TestBed.inject(NavigationContextService);
    authService = TestBed.inject(AuthService);
    navContext.setScrolled(false);

    fixture = TestBed.createComponent(NavBar);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should map movie upcoming <-> tv on_the_air and now_playing <-> airing_today', async () => {
    await router.navigate(['/movies'], { queryParams: { category: 'upcoming' } });
    await fixture.whenStable();
    expect(navContext.getMediaSwitchQueryParams(MediaType.TvSeries)).toEqual({
      category: 'on_the_air',
    });

    await router.navigate(['/movies'], { queryParams: { category: 'now_playing' } });
    await fixture.whenStable();
    expect(navContext.getMediaSwitchQueryParams(MediaType.TvSeries)).toEqual({
      category: 'airing_today',
    });

    await router.navigate(['/tv'], { queryParams: { category: 'on_the_air' } });
    await fixture.whenStable();
    expect(navContext.getMediaSwitchQueryParams(MediaType.Movie)).toEqual({
      category: 'upcoming',
    });

    await router.navigate(['/tv'], { queryParams: { category: 'airing_today' } });
    await fixture.whenStable();
    expect(navContext.getMediaSwitchQueryParams(MediaType.Movie)).toEqual({
      category: 'now_playing',
    });
  });

  it('should slide navbar up on scroll down and reveal on minimal scroll up on profile pages without pill mode', async () => {
    await router.navigate(['/movie', 11]);
    await fixture.whenStable();

    const headerEl: HTMLElement = fixture.nativeElement.querySelector('.nav-header');

    Object.defineProperty(window, 'scrollY', { value: 140, configurable: true });
    component.onWindowScroll();
    await fixture.whenStable();

    expect(headerEl.classList.contains('is-hidden')).toBe(true);
    expect(headerEl.classList.contains('scrolled')).toBe(false);

    Object.defineProperty(window, 'scrollY', { value: 136, configurable: true });
    component.onWindowScroll();
    await fixture.whenStable();

    expect(headerEl.classList.contains('is-hidden')).toBe(false);
    expect(headerEl.classList.contains('scrolled')).toBe(false);

    Object.defineProperty(window, 'scrollY', { value: 0, configurable: true });
  });

  it('should show avatar dropdown for authenticated user and log out cleanly', async () => {
    const httpTesting = TestBed.inject(HttpTestingController);

    authService.setSession({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_dev' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
    fixture.detectChanges();

    const meReq = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReq.flush({
      userInfo: {
        id: 'user-1',
        userName: 'jakub_dev',
        email: 'jakub@example.com',
        emailConfirmed: true,
        hasPassword: true,
        fullName: 'Jakub Dev',
        birthYear: 2002,
        profilePicturePath: null,
        gender: 0,
        preferredLanguage: 0,
        isProfilePublic: false,
        subscribesNewsletter: false,
      },
      stats: {
        registrationDate: '2026-01-01T00:00:00Z',
        totalSignIns: 1,
        sharedRatings: 0,
        listsCount: 3,
        totalFavourites: 0,
        moviesWatched: 0,
        tvSeriesWatched: 0,
      },
    });
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('.nav-auth-btn')).toBeNull();
    expect(fixture.nativeElement.querySelector('.nav-hamburger')).toBeNull();

    const profileLink: HTMLAnchorElement = fixture.nativeElement.querySelector('.nav-avatar-link');
    expect(profileLink).toBeTruthy();
    expect(profileLink.getAttribute('href')).toBe('/user/jakub_dev');

    const toggleBtn: HTMLButtonElement = fixture.nativeElement.querySelector('.nav-avatar-toggle');
    expect(toggleBtn).toBeTruthy();

    toggleBtn.click();
    await fixture.whenStable();

    const dropdown: HTMLElement = fixture.nativeElement.querySelector('.user-dropdown');
    expect(dropdown).toBeTruthy();

    const hrefs = Array.from(dropdown.querySelectorAll('a.user-dropdown__item--account')).map((a) =>
      a.getAttribute('href'),
    );
    expect(hrefs).toEqual(['/user/jakub_dev', '/lists', '/settings']);

    const logoutBtn: HTMLButtonElement = dropdown.querySelector('.user-dropdown__item--danger')!;
    logoutBtn.click();
    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(authService.isAuthenticated()).toBe(false);
    expect(fixture.nativeElement.querySelector('.nav-auth-btn')).toBeTruthy();
    expect(fixture.nativeElement.querySelector('.nav-hamburger')).toBeTruthy();
  });

  it('should redirect to /movies when logging out from /settings or own private profile', async () => {
    const httpTesting = TestBed.inject(HttpTestingController);

    authService.setSession({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_dev' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
    fixture.detectChanges();

    const meReq = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReq.flush({
      userInfo: {
        id: 'user-1',
        userName: 'jakub_dev',
        email: 'jakub@example.com',
        emailConfirmed: true,
        hasPassword: true,
        fullName: 'Jakub Dev',
        birthYear: 2002,
        profilePicturePath: null,
        gender: 0,
        preferredLanguage: 0,
        isProfilePublic: false,
        subscribesNewsletter: false,
      },
      stats: {
        registrationDate: '2026-01-01T00:00:00Z',
        totalSignIns: 1,
        sharedRatings: 0,
        listsCount: 3,
        totalFavourites: 0,
        moviesWatched: 0,
        tvSeriesWatched: 0,
      },
    });
    await fixture.whenStable();

    await router.navigate(['/settings']);
    await fixture.whenStable();
    component.logout();
    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();
    expect(router.url).toBe('/movies');

    authService.setSession({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_dev' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
    fixture.detectChanges();
    const meReq2 = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReq2.flush({
      userInfo: {
        id: 'user-1',
        userName: 'jakub_dev',
        email: 'jakub@example.com',
        emailConfirmed: true,
        hasPassword: true,
        fullName: 'Jakub Dev',
        birthYear: 2002,
        profilePicturePath: null,
        gender: 0,
        preferredLanguage: 0,
        isProfilePublic: false,
        subscribesNewsletter: false,
      },
      stats: {
        registrationDate: '2026-01-01T00:00:00Z',
        totalSignIns: 1,
        sharedRatings: 0,
        listsCount: 3,
        totalFavourites: 0,
        moviesWatched: 0,
        tvSeriesWatched: 0,
      },
    });
    await fixture.whenStable();

    await router.navigate(['/user', 'jakub_dev']);
    await fixture.whenStable();
    component.logout();
    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();
    expect(router.url).toBe('/movies');
  });
});
