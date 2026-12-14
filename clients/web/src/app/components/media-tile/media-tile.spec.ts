import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MediaTile } from './media-tile';

describe('MediaTile', () => {
  let component: MediaTile;
  let fixture: ComponentFixture<MediaTile>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MediaTile],
    }).compileComponents();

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
});
