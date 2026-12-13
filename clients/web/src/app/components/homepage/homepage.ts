import { Component, input } from '@angular/core';

@Component({
  selector: 'wn-homepage',
  imports: [],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {
  readonly mediaType = input<'movie' | 'tv'>('movie');
}
