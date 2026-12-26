import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { errorInterceptor } from '@core/http/interceptors/error.interceptor';
import { environment } from '@env/environment';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { ResetPasswordForm } from './reset-password-form';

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

describe('ResetPasswordForm', () => {
  let component: ResetPasswordForm;
  let fixture: ComponentFixture<ResetPasswordForm>;
  let modalService: AuthModalService;
  let httpTesting: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResetPasswordForm],
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    modalService = TestBed.inject(AuthModalService);
    httpTesting = TestBed.inject(HttpTestingController);
    modalService.openPasswordResetResult('valid', {
      context: { userId: 'user-1', token: 'encoded-token' },
    });

    fixture = TestBed.createComponent(ResetPasswordForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should submit reset password request and switch modal to password-reset-success', async () => {
    const el: HTMLElement = fixture.nativeElement;
    const newPasswordInput = el.querySelector('#wn-reset-new-password') as HTMLInputElement;
    const confirmInput = el.querySelector('#wn-reset-confirm-password') as HTMLInputElement;
    const form = el.querySelector('form') as HTMLFormElement;

    newPasswordInput.value = 'StrongPass1!';
    newPasswordInput.dispatchEvent(new Event('input', { bubbles: true }));
    confirmInput.value = 'StrongPass1!';
    confirmInput.dispatchEvent(new Event('input', { bubbles: true }));
    await fixture.whenStable();

    form.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));

    const req = httpTesting.expectOne(`${environment.apiUrl}/auth/password/reset`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({
      userId: 'user-1',
      token: 'encoded-token',
      newPassword: 'StrongPass1!',
      confirmPassword: 'StrongPass1!',
    });
    req.flush('Password has been reset successfully.');

    await new Promise((resolve) => setTimeout(resolve, 350));
    await fixture.whenStable();

    expect(modalService.mode()).toBe('password-reset-success');
  });
});
