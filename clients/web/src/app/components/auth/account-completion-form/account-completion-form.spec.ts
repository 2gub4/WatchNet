import { provideHttpClient } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AccountCompletionForm } from './account-completion-form';

describe('AccountCompletionForm', () => {
  let component: AccountCompletionForm;
  let fixture: ComponentFixture<AccountCompletionForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountCompletionForm],
      providers: [provideHttpClient()],
    }).compileComponents();

    fixture = TestBed.createComponent(AccountCompletionForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
