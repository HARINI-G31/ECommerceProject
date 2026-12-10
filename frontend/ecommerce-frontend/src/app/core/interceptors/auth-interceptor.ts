
import { inject } from '@angular/core';
import {
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

function isAuthenticationRequest(url: string): boolean {
  return /\/auth\/(?:login|register)(?:\/|$|[?#])/i.test(url);
}

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const token = sessionStorage.getItem('authToken');
  const router = inject(Router);
  const request = token
    ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${token}`
        }
      })
    : req;

  return next(request).pipe(
    catchError((error: unknown) => {
      if (
        error instanceof HttpErrorResponse &&
        error.status === 401 &&
        !isAuthenticationRequest(req.url)
      ) {
        sessionStorage.removeItem('authToken');
        sessionStorage.removeItem('authUser');
        void router.navigate(['/login']);
      }

      return throwError(() => error);
    })
  );
};
