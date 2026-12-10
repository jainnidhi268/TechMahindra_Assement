
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ErrorLoggerService {

  logError(message: string, error?: unknown): void {
    const timestamp = new Date().toISOString();

    console.error(
      `[ERROR] [${timestamp}] ${message}`,
      error ?? ''
    );
  }
}
