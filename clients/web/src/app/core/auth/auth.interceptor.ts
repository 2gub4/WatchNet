import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { environment } from '@env/environment';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const jwtToken = inject(AuthService)?.getJwtToken();
  const isApiRequest = req.url.startsWith(environment.apiUrl);

  if (!jwtToken || !isApiRequest) return next(req);

  const authenticatedReq = req.clone({
    setHeaders: {
      Authorization: `Bearer ${jwtToken}`,
    },
  });

  return next(authenticatedReq);
};
