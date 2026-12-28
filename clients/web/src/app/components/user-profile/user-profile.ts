import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'wn-user-profile',
  styleUrl: './user-profile.css',
  templateUrl: './user-profile.html',
})
export class UserProfile {
   username = input.required<string>();
}
