import { Component, signal } from '@angular/core';
import { environment } from '@env/environment';

@Component({
  imports: [],
  selector: 'wn-footer',
  styleUrl: './footer.css',
  templateUrl: './footer.html',
})
export class Footer {
  protected annoDomini = signal<string>(String(new Date().getFullYear()));
  protected gitHubUsername = signal<string>(environment.gitHubUsername);
  protected gitHubProfileUrl = signal<string>(environment.gitHubProfileUrl);
  protected tmdbAttribution = signal<string>("This product uses the TMDB API but is not endorsed or certified by TMDB.");
}
