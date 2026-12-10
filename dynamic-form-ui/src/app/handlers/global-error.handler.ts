
import { ErrorHandler, Injectable, inject } from '@angular/core';
import { ErrorLoggerService } from '../services/logging/error-logger.service';

@Injectable()
export class GlobalErrorHandler implements ErrorHandler {

  private errorLogger = inject(ErrorLoggerService);

  handleError(error: unknown): void {

    this.errorLogger.logError(
      'Unhandled Angular application error.',
      error
    );

    // Also print the original error for debugging.
    console.error('Global Angular Error:', error);
  }
}
