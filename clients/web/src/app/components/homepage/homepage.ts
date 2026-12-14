import { Component, signal, computed, input } from '@angular/core';
import { MediaTile } from '@components/media-tile/media-tile';

@Component({
  selector: 'wn-homepage',
  imports: [ MediaTile ],
  templateUrl: './homepage.html',
  styleUrl: './homepage.css',
})
export class Homepage {
  readonly mediaType = input<'movie' | 'tv'>('movie');

  mediaId = signal<number>(2312428);
}
