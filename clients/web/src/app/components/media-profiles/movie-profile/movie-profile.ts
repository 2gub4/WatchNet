import { Component, input, numberAttribute } from '@angular/core';
import { MediaType } from '@models';

@Component({
  imports: [],
  selector: 'wn-movie-profile',
  styleUrl: './movie-profile.css',
  templateUrl: './movie-profile.html',
})
export class MovieProfile {
  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.Movie);
}
