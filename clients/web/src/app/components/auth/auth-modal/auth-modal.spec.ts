import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { AuthModal } from './auth-modal';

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

describe('AuthModal', () => {
  let component: AuthModal;
  let fixture: ComponentFixture<AuthModal>;
  let modalService: AuthModalService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthModal],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
      ],
    }).compileComponents();

    modalService = TestBed.inject(AuthModalService);
    modalService.close();

    fixture = TestBed.createComponent(AuthModal);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should close on backdrop click when form has not been modified', async () => {
    modalService.open('login');
    await fixture.whenStable();

    const backdrop = fixture.nativeElement.querySelector('.modal-backdrop') as HTMLElement;
    backdrop.dispatchEvent(new MouseEvent('mousedown', { bubbles: true }));
    backdrop.dispatchEvent(new MouseEvent('click', { bubbles: true }));

    expect(modalService.isOpen()).toBe(false);
  });

  it('should NOT close on backdrop click after user starts filling the form, but still close on Escape and X', async () => {
    modalService.open('login');
    await fixture.whenStable();

    const input = fixture.nativeElement.querySelector('#wn-login-identifier') as HTMLInputElement;
    input.value = 'janek';
    input.dispatchEvent(new Event('input', { bubbles: true }));

    expect(modalService.isDirty()).toBe(true);

    const backdrop = fixture.nativeElement.querySelector('.modal-backdrop') as HTMLElement;
    backdrop.dispatchEvent(new MouseEvent('mousedown', { bubbles: true }));
    backdrop.dispatchEvent(new MouseEvent('click', { bubbles: true }));
    expect(modalService.isOpen()).toBe(true);

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(modalService.isOpen()).toBe(false);

    modalService.open('register');
    await fixture.whenStable();
    modalService.setDirty(true);

    const closeBtn = fixture.nativeElement.querySelector('.close-btn') as HTMLButtonElement;
    closeBtn.click();
    expect(modalService.isOpen()).toBe(false);
    expect(modalService.isDirty()).toBe(false);
  });

  it('should show password-reset-failed view and switch to forgot-password on CTA click', async () => {
    modalService.openPasswordResetResult('failed', {
      email: 'jakub@example.com',
      isAuthenticated: false,
    });
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.activation-icon--error')).toBeTruthy();

    const ctaBtn = el.querySelector('.submit-btn') as HTMLButtonElement;
    expect(ctaBtn.textContent).toContain('Wyślij nowy link resetujący');
    ctaBtn.click();
    await fixture.whenStable();

    expect(modalService.mode()).toBe('forgot-password');
    expect(modalService.prefilledEmail()).toBe('jakub@example.com');
  });

  it('should render AccountActionResult for oauth-failed mode', async () => {
    modalService.openOAuthError('provider-error');
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('wn-account-action-result')).toBeTruthy();
    expect(el.querySelector('.auth-title')?.textContent?.trim()).toBe(
      'Nie udało się zalogować przez Google',
    );
  });
});
