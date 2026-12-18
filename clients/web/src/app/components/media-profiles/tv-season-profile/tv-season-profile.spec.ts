import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TvSeasonProfile } from './tv-season-profile';

describe('TvSeasonProfile', () => {
  let component: TvSeasonProfile;
  let fixture: ComponentFixture<TvSeasonProfile>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TvSeasonProfile]
    })
      .compileComponents();

    fixture = TestBed.createComponent(TvSeasonProfile);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
