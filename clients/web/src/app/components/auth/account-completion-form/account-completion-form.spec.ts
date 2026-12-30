import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { errorInterceptor } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { AccountCompletionForm } from './account-completion-form';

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

describe('AccountCompletionForm', () => {
  let component: AccountCompletionForm;
  let fixture: ComponentFixture<AccountCompletionForm>;
  let httpTesting: HttpTestingController;
  let modalService: AuthModalService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountCompletionForm],
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    modalService = TestBed.inject(AuthModalService);
    modalService.open('account-completion');

    fixture = TestBed.createComponent(AccountCompletionForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should show usernameTaken error on 409 Conflict and close modal on success', async () => {
    const el: HTMLElement = fixture.nativeElement;
    const usernameInput = el.querySelector('#wn-complete-username') as HTMLInputElement;
    const form = el.querySelector('form') as HTMLFormElement;

    usernameInput.value = 'taken_user';
    usernameInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const conflictReq = httpTesting.expectOne(`${environment.apiUrl}/auth/complete-registration`);
    expect(conflictReq.request.method).toBe('PATCH');
    conflictReq.flush('Username already in use', { status: 409, statusText: 'Conflict' });

    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(el.querySelector('.auth-form-error')?.textContent).toContain(
      'Ta nazwa użytkownika jest już zajęta.',
    );

    usernameInput.value = 'fresh_user';
    usernameInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const okReq = httpTesting.expectOne(`${environment.apiUrl}/auth/complete-registration`);
    okReq.flush({
      tokenValue: createTestJwt({ sub: 'user-1', nickname: 'fresh_user' }),
      expirationTime: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
    });

    await new Promise((resolve) => setTimeout(resolve, 350));
    fixture.detectChanges();

    const meReq = httpTesting.match(`${environment.apiUrl}/user/me`);
    meReq.forEach((req) => req.flush(null));
    await fixture.whenStable();

    expect(modalService.isOpen()).toBe(false);
  });
});
