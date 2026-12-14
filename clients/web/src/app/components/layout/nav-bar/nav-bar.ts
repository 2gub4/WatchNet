import { Component, inject, signal, computed } from '@angular/core';
import { CurrentUserService } from '@shared/current-user.service';
import { RouterLink } from '@angular/router';
import { AuthModalService } from '@core/auth/auth-modal.service';

@Component({
  imports: [RouterLink],
  selector: 'wn-nav-bar',
  styleUrl: './nav-bar.css',
  templateUrl: './nav-bar.html',
})
export class NavBar {
  private readonly userService = inject(CurrentUserService);
  private readonly modalService = inject(AuthModalService);

  readonly username = this.userService.username;

  readonly accountButton = signal<string>('Zaloguj się');

  openLoginModal() {
    this.modalService.open();
  }
}
