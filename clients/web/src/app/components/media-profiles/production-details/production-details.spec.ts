import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProductionDetails } from './production-details';

describe('ProductionDetails', () => {
  let component: ProductionDetails;
  let fixture: ComponentFixture<ProductionDetails>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductionDetails],
    }).compileComponents();

    fixture = TestBed.createComponent(ProductionDetails);
    fixture.componentRef.setInput('facts', [
      { label: 'Status', value: 'Wydany' },
      { label: 'IMDb ID', value: 'tt0076759', href: 'https://www.imdb.com/title/tt0076759' },
    ]);
    fixture.componentRef.setInput('companies', [
      {
        id: 1,
        name: 'Lucasfilm Ltd.',
        logo_path: '/o86DbpburjxrqAzEDhXZcyE8pDb.png',
        origin_country: 'US',
      },
      {
        id: 99,
        name: 'Indie Studio',
        logo_path: null,
        origin_country: 'PL',
      },
    ]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should render facts, company logo tiles, and styled tiles for companies without logos', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('.facts-list > div').length).toBe(2);
    expect(el.querySelectorAll('.company-logo-tile').length).toBe(1);
    expect(el.querySelectorAll('.company-text-tile').length).toBe(1);
    expect(el.querySelector('.company-text-tile__monogram')?.textContent?.trim()).toBe('IS');
    expect(el.querySelector('.company-text-tile__country')?.textContent?.trim()).toBe('PL');
  });
});
