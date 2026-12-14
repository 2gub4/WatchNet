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

    const card = fixture.nativeElement.querySelector('.modal-card') as HTMLElement;
    const mockInput = document.createElement('input');
    card.appendChild(mockInput);
    mockInput.dispatchEvent(new Event('input', { bubbles: true }));

    expect(modalService.isDirty()).toBe(true);

    const backdrop = fixture.nativeElement.querySelector('.modal-backdrop') as HTMLElement;
    backdrop.dispatchEvent(new MouseEvent('mousedown', { bubbles: true }));
    backdrop.dispatchEvent(new MouseEvent('click', { bubbles: true }));
    expect(modalService.isOpen()).toBe(true);

    // Escape nadal zamyka
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(modalService.isOpen()).toBe(false);

    // Ponowne otwarcie resetuje isDirty i X zamyka nawet po edycji
    modalService.open('register');
    await fixture.whenStable();
    modalService.setDirty(true);

    const closeBtn = fixture.nativeElement.querySelector('.close-btn') as HTMLButtonElement;
    closeBtn.click();
    expect(modalService.isOpen()).toBe(false);
    expect(modalService.isDirty()).toBe(false);
  });
});
