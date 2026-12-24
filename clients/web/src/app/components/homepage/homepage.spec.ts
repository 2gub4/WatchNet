import { provideHttpClient } from '@angular/common/http';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { MediaType } from '@models';
import { MediaFeedService } from '@shared/media-feed-service';
import { WatchlistService } from '@shared/watchlist.service';
import { Homepage } from './homepage';

describe('Homepage', () => {
  let component: Homepage;
  let fixture: ComponentFixture<Homepage>;

  beforeEach(async () => {
    const feedMock = {
      getFeed: () => ({ items: [], page: 0, totalPages: 1, isLoading: false, error: null }),
      initialLoading: vi.fn().mockResolvedValue(undefined),
      loadNextPage: vi.fn().mockResolvedValue(undefined),
    };

    const watchlistMock = {
      canUseWatchlist: signal(false),
      isInWatchlist: vi.fn().mockReturnValue(false),
      isPending: vi.fn().mockReturnValue(false),
      toggle: vi.fn().mockResolvedValue(undefined),
    };

    await TestBed.configureTestingModule({
      imports: [Homepage],
      providers: [
        provideHttpClient(),
        provideRouter([]),
        { provide: MediaFeedService, useValue: feedMock },
        { provide: WatchlistService, useValue: watchlistMock },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(Homepage);
    fixture.componentRef.setInput('mediaType', MediaType.Movie);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create and resolve endpoints for Movie, TvSeries and Person', async () => {
    expect(component).toBeTruthy();
    expect(component.endpoint()).toBe('discover/movie');

    fixture.componentRef.setInput('mediaType', MediaType.TvSeries);
    await fixture.whenStable();
    expect(component.endpoint()).toBe('discover/tv');

    fixture.componentRef.setInput('mediaType', MediaType.Person);
    await fixture.whenStable();
    expect(component.endpoint()).toBe('people/popular');
  });
});
