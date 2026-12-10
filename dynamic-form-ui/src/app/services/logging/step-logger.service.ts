
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class StepLoggerService {

  log(message: string, data?: unknown): void {
    const timestamp = new Date().toISOString();

    console.log(
      `[STEP] [${timestamp}] ${message}`,
      data ?? ''
    );
  }
}
