import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { DEFAULT_POSTER_FALLBACK } from '@shared/tmdb-image.service';
import { CreatorTile, CreatorTileItem } from './creator-tile';

describe('CreatorTile', () => {
  let component: CreatorTile;
  let fixture: ComponentFixture<CreatorTile>;

  const baseCreator: CreatorTileItem = {
    id: 1,
    name: 'George Lucas',
    jobs: 'Director, Writer',
    profile_path: '/WCSZzWdtPmdRxH9LUCVi2JPCSJ.jpg',
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreatorTile],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(CreatorTile);
    fixture.componentRef.setInput('creator', baseCreator);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render creator photo, name, and jobs', () => {
    const el: HTMLElement = fixture.nativeElement;
    const img = el.querySelector<HTMLImageElement>('.creator-tile__photo');
    const link = el.querySelector<HTMLAnchorElement>('.creator-tile__link');

    expect(component).toBeTruthy();
    expect(img?.getAttribute('src')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.profileSmall}${baseCreator.profile_path}`,
    );
    expect(img?.getAttribute('alt')).toBe('George Lucas');
    expect(link?.getAttribute('href')).toBe('/person/1');
    expect(el.querySelector('.creator-tile__name')?.textContent?.trim()).toBe('George Lucas');
    expect(el.querySelector('.creator-tile__jobs')?.textContent?.trim()).toBe('Director, Writer');
  });

  it('should use fallback image when profile_path is null and omit jobs when empty', async () => {
    fixture.componentRef.setInput('creator', {
      ...baseCreator,
      profile_path: null,
      jobs: '',
    });
    await fixture.whenStable();

    const el: HTMLElement = fixture.nativeElement;
    expect(component.profilePicUrl()).toBe(DEFAULT_POSTER_FALLBACK);
    expect(el.querySelector('.creator-tile__jobs')).toBeNull();
  });
});
