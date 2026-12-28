import { afterNextRender, Component } from '@angular/core';
import { GoogleOAuthBroadcastMessage } from '@core/models';
import { environment } from '@env/environment';

@Component({
  imports: [],
  selector: 'wn-oauth-callback',
  styleUrl: './oauth-callback.css',
  templateUrl: './oauth-callback.html',
})
export class OauthCallback {
  constructor() {
    afterNextRender(() => {
      this.broadcastData();
    });
  }

  broadcastData() {
    const broadcast = new BroadcastChannel(
      `${environment.oauthBroadcastChannel}`
    );

    const params = new URLSearchParams(window.location.hash.slice(1));

    const err = params.get('error');

    if (err) {
      broadcast.postMessage({ error: err } satisfies GoogleOAuthBroadcastMessage);
    } else {
      broadcast.postMessage({
        token: params.get('token') ?? '',
        tokenExpiration: params.get('tokenExpiration') ?? '',
        firstSignIn: params.get('firstSignIn') === 'true'
      } satisfies GoogleOAuthBroadcastMessage);
    }

    broadcast.close();
    window.close();
  }
}