import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Gender } from '@models';
import { Creators } from './creators';

describe('Creators', () => {
  let component: Creators;
  let fixture: ComponentFixture<Creators>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Creators],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(Creators);
    fixture.componentRef.setInput('crew', [
      {
        id: 1,
        name: 'George Lucas',
        gender: Gender.Male,
        profile_path: null,
        popularity: 30,
        known_for_department: 'Directing',
        department: 'Directing',
        job: 'Director',
        credit_id: 'c1',
      },
      {
        id: 1,
        name: 'George Lucas',
        gender: Gender.Male,
        profile_path: null,
        popularity: 30,
        known_for_department: 'Writing',
        department: 'Writing',
        job: 'Writer',
        credit_id: 'c2',
      },
    ]);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should merge multiple jobs for the same person and render wn-creator-tile', () => {
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelectorAll('wn-creator-tile').length).toBe(1);
    expect(el.querySelector('.creator-tile__jobs')?.textContent?.trim()).toBe('Director, Writer');
  });
});
