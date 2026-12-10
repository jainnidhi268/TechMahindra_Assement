
import { Injectable, inject } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpEvent,
  HttpErrorResponse
} from '@angular/common/http';

import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

import { ErrorLoggerService } from '../services/logging/error-logger.service';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {

  private errorLogger = inject(ErrorLoggerService);

  intercept(
    request: HttpRequest<unknown>,
    next: HttpHandler
  ): Observable<HttpEvent<unknown>> {

    return next.handle(request).pipe(

      catchError((error: HttpErrorResponse) => {

        this.errorLogger.logError(
          'HTTP request failed.',
          {
            url: request.url,
            method: request.method,
            status: error.status,
            statusText: error.statusText,
            message: error.message
          }
        );

        return throwError(() => error);
      })

    );
  }
}
