import { Component, signal, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'wn-profile',
  styleUrl: './profile.css',
  templateUrl: './profile.html',
})
export class UserProfile {
  username = input.required<string>();
}
