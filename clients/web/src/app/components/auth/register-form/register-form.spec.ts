import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthService } from '@core/auth/auth.service';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { of, throwError } from 'rxjs';
import { RegisterForm } from './register-form';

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

describe('RegisterForm', () => {
  let component: RegisterForm;
  let fixture: ComponentFixture<RegisterForm>;
  let authService: AuthService;
  let modalService: AuthModalService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegisterForm],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    authService = TestBed.inject(AuthService);
    modalService = TestBed.inject(AuthModalService);
    modalService.open('register');

    fixture = TestBed.createComponent(RegisterForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should close modal on Google sign-in for existing user and open oauth-failed on error', async () => {
    const googleBtn = fixture.nativeElement.querySelector('.google-btn') as HTMLButtonElement;

    vi.spyOn(authService, 'googleSignIn').mockReturnValueOnce(of({ firstSignIn: false }));
    googleBtn.click();
    await fixture.whenStable();
    expect(modalService.isOpen()).toBe(false);

    modalService.open('register');
    vi.spyOn(authService, 'googleSignIn').mockReturnValueOnce(throwError(() => 'unverified-email'));
    googleBtn.click();
    await fixture.whenStable();
    expect(modalService.mode()).toBe('oauth-failed');
    expect(modalService.oauthErrorCode()).toBe('unverified-email');
  });
});
