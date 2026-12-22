import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { Gender, TmdbCastMemberDto } from '@models';
import { DEFAULT_POSTER_FALLBACK } from '@shared/tmdb-image.service';
import { CastMemberTile } from './cast-member-tile';

describe('CastMemberTile', () => {
  let component: CastMemberTile;
  let fixture: ComponentFixture<CastMemberTile>;

  const baseActor: TmdbCastMemberDto = {
    id: 2,
    cast_id: 3,
    order: 0,
    name: 'Mark Hamill',
    gender: Gender.Male,
    profile_path: '/2ZulC2Ccq1yv3pemusks6Zlfy2s.jpg',
    character: 'Luke Skywalker',
    popularity: 38.4,
    known_for_department: 'Acting',
    credit_id: '52fe420dc3a36847f8000441',
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CastMemberTile],
    }).compileComponents();

    fixture = TestBed.createComponent(CastMemberTile);
    fixture.componentRef.setInput('actor', baseActor);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render actor photo, name, and character role', () => {
    const el: HTMLElement = fixture.nativeElement;
    const img = el.querySelector<HTMLImageElement>('.cast-member__photo');

    expect(component).toBeTruthy();
    expect(img?.getAttribute('src')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.profileSmall}${baseActor.profile_path}`,
    );
    expect(img?.getAttribute('alt')).toBe('Mark Hamill');
    expect(el.querySelector('.cast-member__name')?.textContent?.trim()).toBe('Mark Hamill');
    expect(el.querySelector('.cast-member__role')?.textContent?.trim()).toBe('Luke Skywalker');
  });

  it('should use fallback image when profile_path is null and omit role when character is null', async () => {
    fixture.componentRef.setInput('actor', {
      ...baseActor,
      profile_path: null,
      character: null,
    });
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(component.profilePicUrl()).toBe(DEFAULT_POSTER_FALLBACK);
    expect(el.querySelector('.cast-member__role')).toBeNull();
  });
});
