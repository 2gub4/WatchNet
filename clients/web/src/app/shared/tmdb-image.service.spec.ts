import { TestBed } from '@angular/core/testing';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { MediaType } from '@models';
import { DEFAULT_POSTER_FALLBACK, TmdbImageService } from './tmdb-image.service';

describe('TmdbImageService', () => {
  let service: TmdbImageService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TmdbImageService);
  });

  it('should build poster URL with default and custom size', () => {
    expect(service.getPosterUrl('/abc123.jpg')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterMedium}/abc123.jpg`,
    );
    expect(service.getPosterUrl('abc123.jpg', 'posterLarge')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterLarge}/abc123.jpg`,
    );
  });

  it('should return poster fallback for empty or invalid paths', () => {
    expect(service.getPosterUrl(null)).toBe(DEFAULT_POSTER_FALLBACK);
    expect(service.getPosterUrl('   ')).toBe(DEFAULT_POSTER_FALLBACK);
    expect(service.getPosterUrl('https://evil.example/img.jpg')).toBe(DEFAULT_POSTER_FALLBACK);
    expect(service.getPosterUrl('../secret.jpg')).toBe(DEFAULT_POSTER_FALLBACK);
  });

  it('should build backdrop URL and return null by default when missing', () => {
    expect(service.getBackdropUrl('/bg.jpg')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.backdropLarge}/bg.jpg`,
    );
    expect(service.getBackdropUrl('/bg.jpg', 'backdropMedium')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.backdropMedium}/bg.jpg`,
    );
    expect(service.getBackdropUrl(null)).toBeNull();
  });

  it('should select profile_path for Person and poster_path for Movie/TvSeries in previews', () => {
    expect(
      service.getMediaPreviewUrl(
        { poster_path: '/poster.jpg', profile_path: '/person.jpg' },
        MediaType.Person,
      ),
    ).toBe(`${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterMedium}/person.jpg`);

    expect(
      service.getMediaPreviewUrl(
        { poster_path: '/poster.jpg', profile_path: '/person.jpg' },
        MediaType.Movie,
      ),
    ).toBe(`${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterMedium}/poster.jpg`);
  });

  it('should build profileLarge and stillMedium URLs safely', () => {
    expect(service.getProfileUrl('/actor.jpg', 'profileLarge')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.profileLarge}/actor.jpg`,
    );
    expect(service.getStillUrl('/ep1.jpg')).toBe(
      `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.stillMedium}/ep1.jpg`,
    );
    expect(service.getStillUrl(null)).toBeNull();
  });
});
