
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { FormDefinition } from '../models/form.models';

@Injectable({
  providedIn: 'root'
})
export class FormApiService {

  private http = inject(HttpClient);

  private apiUrl = 'http://localhost:5024/api/forms';

  getForm(formId: string): Observable<FormDefinition> {
    return this.http.get<FormDefinition>(
      `${this.apiUrl}/${formId}`
    );
  }
  submitForm(formId: string, answers: any): Observable<any> {
    return this.http.post(
      `${this.apiUrl}/${formId}/submissions`,
      { answers: answers }
    );
  }

  submitFormWithFiles(
    formId: string,
    answers: any,
    files: { [key: string]: File }
  ): Observable<any> {

    const formData = new FormData();

    formData.append('Answers', JSON.stringify(answers));

    if (files['profilePhoto']) {
      formData.append('ProfilePhoto', files['profilePhoto']);
    }

    if (files['introVideo']) {
      formData.append('IntroVideo', files['introVideo']);
    }

    return this.http.post(
      `${this.apiUrl}/${formId}/submissions/upload`,
      formData
    );
  }
}
