import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { errorInterceptor } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { ForgotPasswordForm } from './forgot-password-form';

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

describe('ForgotPasswordForm', () => {
  let component: ForgotPasswordForm;
  let fixture: ComponentFixture<ForgotPasswordForm>;
  let httpTesting: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ForgotPasswordForm],
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    httpTesting = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(ForgotPasswordForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should submit forgot password request and display confirmation banner', async () => {
    const el: HTMLElement = fixture.nativeElement;
    const emailInput = el.querySelector('#wn-forgot-email') as HTMLInputElement;
    const form = el.querySelector('form') as HTMLFormElement;

    emailInput.value = 'jakub@example.com';
    emailInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/password/forgot`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ email: 'jakub@example.com' });
    req.flush('If an account with this email exists, a password reset link has been sent.');

    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(el.querySelector('.auth-success-banner')).toBeTruthy();
  });
});
