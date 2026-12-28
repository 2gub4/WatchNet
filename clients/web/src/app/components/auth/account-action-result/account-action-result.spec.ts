import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { CurrentUserService } from '@shared/current-user.service';
import { LocalStorageService } from '@shared/storage/local-storage.service';
import { AccountActionResult } from './account-action-result';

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

describe('AccountActionResult', () => {
  let fixture: ComponentFixture<AccountActionResult>;
  let modalService: AuthModalService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountActionResult],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: LocalStorageService, useValue: createLocalStorageMock() },
        {
          provide: CurrentUserService,
          useValue: {
            email: signal<string | null>('other-logged-in@example.com').asReadonly(),
          },
        },
      ],
    }).compileComponents();

    modalService = TestBed.inject(AuthModalService);
    modalService.close();
    fixture = TestBed.createComponent(AccountActionResult);
    await fixture.whenStable();
  });

  it('should render email-confirmed state', async () => {
    modalService.openEmailActivationResult('success', { isAuthenticated: false });
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.activation-icon--success')).toBeTruthy();
    expect(el.querySelector('.auth-title')?.textContent?.trim()).toBe('Konto zostało aktywowane!');
  });

  it('should render oauth-failed state with mapped Polish message and switch back to login', async () => {
    modalService.openOAuthError('account-locked');
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('.activation-icon--error')).toBeTruthy();
    expect(el.querySelector('.auth-subtitle')?.textContent).toContain('tymczasowo zablokowane');

    const loginBtn = el.querySelector('.submit-btn') as HTMLButtonElement;
    loginBtn.click();
    await fixture.whenStable();

    expect(modalService.mode()).toBe('login');
  });

  it('should NOT leak CurrentUserService email when requesting new password reset link unauthenticated', async () => {
    modalService.openPasswordResetResult('failed', {
      isAuthenticated: false,
      email: null,
    });
    await fixture.whenStable();

    const ctaBtn = fixture.nativeElement.querySelector('.submit-btn') as HTMLButtonElement;
    ctaBtn.click();
    await fixture.whenStable();

    expect(modalService.mode()).toBe('forgot-password');
    expect(modalService.prefilledEmail()).toBe('');
  });

  it('should populate resend activation email strictly from modalService.prefilledEmail', async () => {
    modalService.openEmailActivationResult('failed', {
      isAuthenticated: false,
      email: null,
    });
    await fixture.whenStable();

    let input = fixture.nativeElement.querySelector(
      '#wn-resend-activation-email',
    ) as HTMLInputElement;
    expect(input.value).toBe('');

    modalService.openEmailActivationResult('failed', {
      isAuthenticated: true,
      email: 'requester@example.com',
    });
    await fixture.whenStable();

    input = fixture.nativeElement.querySelector(
      '#wn-resend-activation-email',
    ) as HTMLInputElement;
    expect(input.value).toBe('requester@example.com');
  });
});
