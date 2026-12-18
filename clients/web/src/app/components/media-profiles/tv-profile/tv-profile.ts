import { Component, input, numberAttribute } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MediaType } from '@models';

@Component({
  imports: [RouterOutlet],
  selector: 'wn-tv-profile',
  styleUrl: './tv-profile.css',
  templateUrl: './tv-profile.html',
})
export class TvProfile {
  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.TvSeries);
}
