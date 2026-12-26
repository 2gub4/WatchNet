import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from '@core/auth/auth.service';
import { errorInterceptor } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { Settings } from './settings';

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

function createCurrentUserResponse() {
  return {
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
  };
}

describe('Settings', () => {
  let component: Settings;
  let fixture: ComponentFixture<Settings>;
  let httpTesting: HttpTestingController;
  let authService: AuthService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Settings],
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
    fixture = TestBed.createComponent(Settings);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should create and render settings heading', () => {
    expect(component).toBeTruthy();
    const heading: HTMLElement = fixture.nativeElement.querySelector('#settings-heading');
    expect(heading.textContent?.trim()).toBe('Ustawienia konta');
  });

  it('should save profile via AuthService.completeRegistration and mark usernameTaken on 409', async () => {
    authService.setSession({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_dev' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
    fixture.detectChanges();

    const meReq = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReq.flush(createCurrentUserResponse());
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    const usernameInput = el.querySelector('#wn-settings-username') as HTMLInputElement;
    usernameInput.value = 'taken_name';
    usernameInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    const profileForm = el.querySelectorAll('form')[0] as HTMLFormElement;
    profileForm.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const patchReq = httpTesting.expectOne(`${environment.apiUrl}/auth/complete-registration`);
    expect(patchReq.request.method).toBe('PATCH');
    patchReq.flush('Username already in use', { status: 409, statusText: 'Conflict' });

    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(el.textContent).toContain('Ta nazwa użytkownika jest już zajęta.');

    usernameInput.value = 'jakub_new';
    usernameInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();
    profileForm.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const patchReq2 = httpTesting.expectOne(`${environment.apiUrl}/auth/complete-registration`);
    patchReq2.flush({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_new' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });

    await new Promise((resolve) => setTimeout(resolve, 350));
    fixture.detectChanges();

    const meReloadReq = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReloadReq.flush({
      ...createCurrentUserResponse(),
      userInfo: { ...createCurrentUserResponse().userInfo, userName: 'jakub_new' },
    });
    await fixture.whenStable();

    expect(authService.username()).toBe('jakub_new');
  });

  it('should change password via AuthService.changePassword', async () => {
    authService.setSession({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'jakub_dev' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });
    fixture.detectChanges();

    const meReq = httpTesting.expectOne(`${environment.apiUrl}/me`);
    meReq.flush(createCurrentUserResponse());
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    const currentInput = el.querySelector('#wn-settings-current-password') as HTMLInputElement;
    const newInput = el.querySelector('#wn-settings-new-password') as HTMLInputElement;
    const confirmInput = el.querySelector('#wn-settings-confirm-password') as HTMLInputElement;

    currentInput.value = 'OldPass1!';
    currentInput.dispatchEvent(new Event('input', { bubbles: true }));
    newInput.value = 'NewPass1!';
    newInput.dispatchEvent(new Event('input', { bubbles: true }));
    confirmInput.value = 'NewPass1!';
    confirmInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    const passwordForm = el.querySelectorAll('form')[1] as HTMLFormElement;
    passwordForm.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/password/change`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({
      currentPassword: 'OldPass1!',
      newPassword: 'NewPass1!',
      confirmPassword: 'NewPass1!',
    });
    req.flush('Password has been changed successfully.');

    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(currentInput.value).toBe('');
  });
});
