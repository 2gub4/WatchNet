import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TvProfile } from './tv-profile';

describe('TvProfile', () => {
  let component: TvProfile;
  let fixture: ComponentFixture<TvProfile>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TvProfile]
    })
      .compileComponents();

    fixture = TestBed.createComponent(TvProfile);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
