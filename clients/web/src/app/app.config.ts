import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withComponentInputBinding, withViewTransitions, withInMemoryScrolling } from '@angular/router';
import { routes } from './app.routes';
import { authInterceptor } from '@core/auth/auth.interceptor';
import { errorInterceptor } from '@core/http/interceptors/error.interceptor';
import { langInterceptor } from '@core/http/interceptors/lang.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideRouter(
      routes, 
      withComponentInputBinding(), 
      withViewTransitions(),
      withInMemoryScrolling(
        { scrollPositionRestoration: 'enabled' }
      ),
    ),
    provideHttpClient(
      withInterceptors([authInterceptor, langInterceptor, errorInterceptor]),
    ),
  ],
};
