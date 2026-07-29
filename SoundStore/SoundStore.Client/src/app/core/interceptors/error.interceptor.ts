import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ToastrService } from 'ngx-toastr';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toastr = inject(ToastrService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let message = 'An error occurred';

      if (error.error?.message) {
        message = error.error.message;
      } else if (error.error?.errors?.length) {
        message = error.error.errors.join(', ');
      } else if (error.status === 0) {
        message = 'Cannot connect to server';
      } else if (error.status === 404) {
        message = 'Resource not found';
      } else if (error.status === 500) {
        message = 'Server error occurred';
      }

      toastr.error(message, 'Error');
      return throwError(() => error);
    })
  );
};
