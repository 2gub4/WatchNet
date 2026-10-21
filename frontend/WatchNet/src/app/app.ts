import { Component, signal, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { finalize, timeout, debounceTime } from 'rxjs/operators';
import { BackendClientService } from '../services/backend-client.service';

@Component({
  selector: 'wn-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('WatchNet');

  protected readonly apiResponse = signal('');

  private readonly apiService = inject(BackendClientService);

  testConnection() {
    this.apiService.testConnection()
      .pipe(
        timeout(5000),
        finalize(() => console.log('API request completed.'))
      )
      .subscribe({
        next: (data) => this.apiResponse.set(JSON.stringify(data)),
        error: (err) => { 
          console.error(err);
          this.apiResponse.set('ERROR: ' + err.message);
        }
      });
  }
}
