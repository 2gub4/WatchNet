import { provideHttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AuthModalService } from '@core/auth/auth-modal.service';
import { AuthModal } from './auth-modal';

describe('AuthModal', () => {
  let component: AuthModal;
  let fixture: ComponentFixture<AuthModal>;
  let modalService: AuthModalService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AuthModal],
      providers: [provideHttpClient()],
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
});
