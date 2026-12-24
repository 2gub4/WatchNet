import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { MediaType } from '@models';
import { MediaTile } from './media-tile';

describe('MediaTile', () => {
  let component: MediaTile;
  let fixture: ComponentFixture<MediaTile>;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MediaTile],
      providers: [provideRouter([])],
    }).compileComponents();

    router = TestBed.inject(Router);
    fixture = TestBed.createComponent(MediaTile);
    fixture.componentRef.setInput('media', {
      id: 27205,
      title: 'Incepcja',
      poster_path: '/oYuLEt3zVCKq57qu2F8dT7NIa6f.jpg',
      media_type: 'movie',
      popularity: 100,
    });
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should navigate to the right profile route based on MediaType enum', async () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    fixture.componentRef.setInput('mediaType', MediaType.Movie);
    component.goToProfile();
    expect(navigateSpy).toHaveBeenLastCalledWith(['/movie', 27205]);

    fixture.componentRef.setInput('mediaType', MediaType.TvSeries);
    component.goToProfile();
    expect(navigateSpy).toHaveBeenLastCalledWith(['/tv', 27205]);

    fixture.componentRef.setInput('mediaType', MediaType.Person);
    fixture.componentRef.setInput('media', {
      id: 287,
      name: 'Brad Pitt',
      profile_path: '/cckcYc2v0yh1tc9QjRelptcOBko.jpg',
      popularity: 80,
    });
    await fixture.whenStable();

    expect(component.posterUrl()).toContain('/cckcYc2v0yh1tc9QjRelptcOBko.jpg');
    component.goToProfile();
    expect(navigateSpy).toHaveBeenLastCalledWith(['/person', 287]);
  });

  it('should emit watchlistToggle without navigating when clicking the watchlist button', async () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const toggleSpy = vi.fn();
    component.watchlistToggle.subscribe(toggleSpy);

    fixture.componentRef.setInput('showWatchlistAction', true);
    fixture.componentRef.setInput('inWatchlist', false);
    await fixture.whenStable();

    const btn: HTMLButtonElement = fixture.nativeElement.querySelector('.media-tile__watchlist-btn');
    expect(btn).toBeTruthy();

    btn.click();
    expect(toggleSpy).toHaveBeenCalledTimes(1);
    expect(navigateSpy).not.toHaveBeenCalled();
  });
});
