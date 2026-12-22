import { ComponentFixture, TestBed } from '@angular/core/testing';
import { WatchProviders } from './watch-providers';

describe('WatchProviders', () => {
  let component: WatchProviders;
  let fixture: ComponentFixture<WatchProviders>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WatchProviders],
    }).compileComponents();

    fixture = TestBed.createComponent(WatchProviders);
    fixture.componentRef.setInput('providers', {
      flatrate: [
        {
          provider_id: 337,
          provider_name: 'Disney Plus',
          logo_path: '/97yvRBw1GzX7fXprcF80er19ot.jpg',
          display_priority: 1,
        },
      ],
      rent: null,
      buy: null,
    });
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render available VOD provider groups', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('.provider-group').length).toBe(1);
    expect(el.querySelector('.provider-pill')?.textContent).toContain('Disney Plus');
  });
});
