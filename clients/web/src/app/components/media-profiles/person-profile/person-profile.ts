import { Component, input, numberAttribute } from '@angular/core';
import { MediaType } from '@models';

@Component({
  imports: [],
  selector: 'wn-person-profile',
  styleUrl: './person-profile.css',
  templateUrl: './person-profile.html',
})
export class PersonProfile {
  readonly id = input<number, unknown>(0, { transform: numberAttribute });
  readonly mediaType = input<MediaType>(MediaType.Person);
}
