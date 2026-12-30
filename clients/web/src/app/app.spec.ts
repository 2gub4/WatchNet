import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { App } from './app';

@Component({ template: '' })
class DummyRouteComponent {}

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

function createFakeJwt(claims: Record<string, unknown>): string {
  const encode = (value: unknown) =>
    btoa(JSON.stringify(value)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/g, '');
  return `${encode({ alg: 'HS256', typ: 'JWT' })}.${encode(claims)}.signature`;
}

describe('App external auth link handling', () => {
  let fixture: ComponentFixture<App>;
  let router: Router;
  let authService: AuthService;
  let authModal: AuthModalService;
  let httpTesting: HttpTestingController;

  const setSessionForUser = (sub: string, email: string) => {
    authService.setSession({
      tokenValue: createFakeJwt({ sub, email, nickname: sub }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([{ path: '**', component: DummyRouteComponent }]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    router = TestBed.inject(Router);
    authService = TestBed.inject(AuthService);
    authModal = TestBed.inject(AuthModalService);
    httpTesting = TestBed.inject(HttpTestingController);

    authModal.close();
    fixture = TestBed.createComponent(App);
    fixture.detectChanges();
  });

  afterEach(() => {
    httpTesting
      .match(() => true)
      .filter((req) => !req.cancelled)
      .forEach((req) => req.flush(null));
    authService.logout();
    authModal.close();
  });

  it('logs out mismatched user and clears prefilled email on failed email activation redirect', async () => {
    setSessionForUser('user-b', 'b@example.com');
    expect(authService.isAuthenticated()).toBe(true);

    await router.navigateByUrl('/?emailActivation=failed#uid=user-a');
    fixture.detectChanges();

    expect(authService.isAuthenticated()).toBe(false);
    expect(authModal.mode()).toBe('email-confirmation-failed');
    expect(authModal.isUserAuthenticated()).toBe(false);
    expect(authModal.prefilledEmail()).toBe('');
  });

  it('logs out mismatched user and clears prefilled email on failed password reset redirect', async () => {
    setSessionForUser('user-b', 'b@example.com');
    expect(authService.isAuthenticated()).toBe(true);

    await router.navigateByUrl('/?passwordReset=failed#uid=user-a');
    fixture.detectChanges();

    expect(authService.isAuthenticated()).toBe(false);
    expect(authModal.mode()).toBe('password-reset-failed');
    expect(authModal.isUserAuthenticated()).toBe(false);
    expect(authModal.prefilledEmail()).toBe('');
  });

  it('keeps matching user logged in and prefills requester email from JWT claim on cold start', async () => {
    setSessionForUser('user-a', 'a@example.com');

    await router.navigateByUrl('/?passwordReset=failed#uid=user-a');
    fixture.detectChanges();

    expect(authService.isAuthenticated()).toBe(true);
    expect(authModal.mode()).toBe('password-reset-failed');
    expect(authModal.isUserAuthenticated()).toBe(true);
    expect(authModal.prefilledEmail()).toBe('a@example.com');
  });

  it('does not treat logged-in user as requester when uid is missing on external link', async () => {
    setSessionForUser('user-b', 'b@example.com');

    await router.navigateByUrl('/?emailActivation=failed');
    fixture.detectChanges();

    expect(authService.isAuthenticated()).toBe(true);
    expect(authModal.mode()).toBe('email-confirmation-failed');
    expect(authModal.isUserAuthenticated()).toBe(false);
    expect(authModal.prefilledEmail()).toBe('');
  });

  it('redirects to /movies on logout from /settings and /user/* routes', async () => {
    for (const protectedPath of ['/settings', '/user/jakub_dev', '/user/jakub_dev/lists']) {
      setSessionForUser('user-1', 'jakub@example.com');
      fixture.detectChanges();

      await router.navigateByUrl(protectedPath);
      authService.logout();
      fixture.detectChanges();
      await fixture.whenStable();

      expect(router.url).toBe('/movies');
    }
  });

  it('stays on public route on logout', async () => {
    setSessionForUser('user-1', 'jakub@example.com');
    fixture.detectChanges();

    await router.navigateByUrl('/movie/11');
    authService.logout();
    fixture.detectChanges();
    await fixture.whenStable();

    expect(router.url).toBe('/movie/11');
  });

});
