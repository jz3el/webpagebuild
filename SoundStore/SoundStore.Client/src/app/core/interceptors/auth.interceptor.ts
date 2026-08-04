import { HttpInterceptorFn, HttpRequest, HttpHandlerFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Subject, catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { AuthResponse } from '../../models/user.model';

let isRefreshing = false;
let refreshSubject: Subject<AuthResponse | null> | null = null;

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  const authService = inject(AuthService);
  const token = authService.token();

  if (token && !req.url.includes('/auth/')) {
    req = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && token && !req.url.includes('/auth/refresh') && !req.url.includes('/auth/login')) {
        return handle401(authService, req, next);
      }
      return throwError(() => error);
    })
  );
};

function handle401(
  authService: AuthService,
  req: HttpRequest<unknown>,
  next: HttpHandlerFn
) {
  const accessToken = authService.token();
  const refreshToken = authService.refreshToken();

  if (!accessToken || !refreshToken) {
    authService.logout();
    return throwError(() => new HttpErrorResponse({ status: 401, statusText: 'Unauthorized' }));
  }

  if (!isRefreshing) {
    isRefreshing = true;
    refreshSubject = new Subject<AuthResponse | null>();

    authService.refreshSession(accessToken, refreshToken).subscribe({
      next: (res) => {
        isRefreshing = false;
        refreshSubject?.next(res.data);
        refreshSubject?.complete();
      },
      error: () => {
        isRefreshing = false;
        refreshSubject?.next(null);
        refreshSubject?.complete();
      }
    });
  }

  return refreshSubject!.pipe(
    switchMap((auth) => {
      if (auth) {
        const newReq = req.clone({
          setHeaders: { Authorization: `Bearer ${auth.token}` }
        });
        return next(newReq);
      }
      authService.logout();
      return throwError(() => new HttpErrorResponse({ status: 401, statusText: 'Unauthorized' }));
    })
  );
}
