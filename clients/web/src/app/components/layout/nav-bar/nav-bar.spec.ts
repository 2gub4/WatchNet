import { provideHttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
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

describe('NavBar', () => {
  let component: NavBar;
  let fixture: ComponentFixture<NavBar>;
  let router: Router;
  let navContext: NavigationContextService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NavBar],
      providers: [
        provideHttpClient(),
        provideRouter([
          { path: 'movies', component: NavBar, data: { mediaType: MediaType.Movie, isFeedPage: true } },
          { path: 'tv', component: NavBar, data: { mediaType: MediaType.TvSeries, isFeedPage: true } },
          { path: 'movie/:id', component: NavBar, data: { mediaType: MediaType.Movie, isProfilePage: true } },
        ]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    router = TestBed.inject(Router);
    navContext = TestBed.inject(NavigationContextService);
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
});
