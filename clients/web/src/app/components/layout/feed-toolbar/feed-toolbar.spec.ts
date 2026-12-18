import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { MediaType } from '@models';
import { NavigationContextService } from '@shared/navigation-context.service';
import { FeedToolbar } from './feed-toolbar';

describe('FeedToolbar', () => {
  let component: FeedToolbar;
  let fixture: ComponentFixture<FeedToolbar>;
  let navContext: NavigationContextService;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FeedToolbar],
      providers: [provideRouter([])],
    }).compileComponents();

    navContext = TestBed.inject(NavigationContextService);
    navContext.closeSearch();

    fixture = TestBed.createComponent(FeedToolbar);
    fixture.componentRef.setInput('mediaType', MediaType.Movie);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create and render movie categories', () => {
    expect(component).toBeTruthy();
    const labels = Array.from(
      fixture.nativeElement.querySelectorAll('.toolbar-pill'),
    ).map((el) => (el as HTMLElement).textContent?.trim());

    expect(labels).toEqual([
      'Odkrywaj',
      'Popularne',
      'Najwyżej oceniane',
      'Teraz w kinach',
      'Nadchodzące',
    ]);
  });

  it('should expand and collapse search input on button click and Escape', async () => {
    const searchBtn = fixture.nativeElement.querySelector('.toolbar-search-btn') as HTMLButtonElement;
    searchBtn.click();
    await fixture.whenStable();

    expect(navContext.searchExpanded()).toBe(true);
    const container = fixture.nativeElement.querySelector('.feed-toolbar') as HTMLElement;
    expect(container.classList.contains('is-search-open')).toBe(true);

    const input = fixture.nativeElement.querySelector('.toolbar-search-input') as HTMLInputElement;
    input.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    await fixture.whenStable();

    expect(navContext.searchExpanded()).toBe(false);
  });
});
