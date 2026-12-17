import { Component, input, numberAttribute } from '@angular/core';
import { MediaType } from '@models';

@Component({
  imports: [],
  selector: 'wn-tv-profile',
  styleUrl: './tv-profile.css',
  templateUrl: './tv-profile.html',
})
export class TvProfile {
  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.TvSeries);
}
