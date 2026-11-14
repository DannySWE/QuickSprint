import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError, BehaviorSubject, filter, take } from 'rxjs';
import { AuthService } from './auth.service';

// Global tracking references to handle simultaneous HTTP requests safely
let isRefreshing = false;
const refreshTokenSubject: BehaviorSubject<string | null> = new BehaviorSubject<string | null>(null);

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);

  if(authService.isLoggedIn())
  {
    const clonedReq = req.clone({
      headers: req.headers.set('Authorization', 'Bearer ' + authService.getTokens().accessToken)
    });

    // Catch 401 Unauthorized errors to automatically trigger the refresh flow
    return next(clonedReq).pipe(
      catchError((error) => {
        if (error instanceof HttpErrorResponse && error.status === 401) {
          
          if (!isRefreshing) {
            isRefreshing = true;
            refreshTokenSubject.next(null);

            return authService.refresh().pipe(
              switchMap((tokens) => {
                isRefreshing = false;
                refreshTokenSubject.next(tokens.accessToken);
                
                // Retry the initial request with the brand new access token
                return next(req.clone({
                  headers: req.headers.set('Authorization', 'Bearer ' + tokens.accessToken)
                }));
              }),
              catchError((refreshErr) => {
                isRefreshing = false;
                authService.deleteTokens(); // Clear expired credentials and route to login on failure
                return throwError(() => refreshErr);
              })
            );
          } else {
            // Queue duplicate concurrent requests until the primary refresh finishes
            return refreshTokenSubject.pipe(
              filter(token => token !== null),
              take(1),
              switchMap((newToken) => {
                return next(req.clone({
                  headers: req.headers.set('Authorization', 'Bearer ' + newToken)
                }));
              })
            );
          }

        }
        return throwError(() => error);
      })
    );
  }
  
  return next(req);
};
