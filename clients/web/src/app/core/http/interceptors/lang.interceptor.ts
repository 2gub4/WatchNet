import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

export const langInterceptor: HttpInterceptorFn = (req, next) => {
  
  if (req.headers.has('Accept-Language')) return next(req);

  const availableLangs: string[] = ["en-US", "pl-PL"];
  let lang = "pl-PL"; //inject(UserService).getLang() // z serwisu związanego z użytkowniekim lub innego miejsca pobrać informacje o języku na froncie
  
  const newReq = req.clone({
    headers: req.headers.append(
      'Accept-Language', availableLangs.includes(lang) ? lang : availableLangs[0]
    ),
  });

  return next(newReq);
};


