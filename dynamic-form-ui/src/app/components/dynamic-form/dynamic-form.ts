
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';

import { FormApiService } from '../../services/form-api';
import { FormDefinition, FormField } from '../../models/form.models';

import { StepLoggerService } from '../../services/logging/step-logger.service';
import { ErrorLoggerService } from '../../services/logging/error-logger.service';

import {
  FormGroup,
  FormControl,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

@Component({
  selector: 'app-dynamic-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './dynamic-form.html',
  styleUrl: './dynamic-form.css'
})
export class DynamicForm implements OnInit {

  private route = inject(ActivatedRoute);
  private formApi = inject(FormApiService);
  private cdr = inject(ChangeDetectorRef);

  private stepLogger = inject(StepLoggerService);
  private errorLogger = inject(ErrorLoggerService);

  formGroup: FormGroup = new FormGroup({});

  formDefinition: FormDefinition | null = null;
  loading = true;
  errorMessage = '';
  isSubmitting = false;
  submissionMessage = '';
  submissionError = '';
  isSubmitted = false;
  backendErrors: { [key: string]: string[] } = {};
  submissionId = '';

  formId = '';

  selectedFiles: { [key: string]: File } = {};
  fileErrors: { [key: string]: string } = {};

  // Load form when component initializes
  ngOnInit(): void {

    this.stepLogger.log('Dynamic form component initialized.');

    const formId = this.route.snapshot.paramMap.get('formId');

    if (formId) {
      this.formId = formId;
    }

    if (!formId) {
      this.errorMessage = 'Form ID is missing.';
      this.loading = false;

      this.errorLogger.logError('Form ID is missing from route.');

      this.cdr.detectChanges();
      return;
    }

    this.stepLogger.log('Form loading started.', { formId });

    this.formApi.getForm(formId).subscribe({

      next: (response: FormDefinition) => {

        this.stepLogger.log('Form loaded successfully.', { formId });

        this.formDefinition = response;

        this.buildForm(response.fields);

        this.loading = false;
        this.cdr.detectChanges();
      },

      error: (error: HttpErrorResponse) => {

        this.errorLogger.logError(
          'Unable to load form from API.',
          {
            status: error.status,
            statusText: error.statusText
          }
        );

        this.errorMessage = 'Unable to load form.';
        this.loading = false;
        this.cdr.detectChanges();
      }

    });
  }

  // Build Reactive Form dynamically from API fields
  buildForm(fields: FormField[]): void {

    this.stepLogger.log('Dynamic form control creation started.', {
      fieldCount: fields.length
    });

    const controls: { [key: string]: FormControl } = {};

    fields.forEach(field => {

      const validators = [];

      if (field.required) {
        validators.push(Validators.required);
      }

      if (field.minLength) {
        validators.push(Validators.minLength(field.minLength));
      }

      if (field.maxLength) {
        validators.push(Validators.maxLength(field.maxLength));
      }

      if (field.pattern) {
        validators.push(Validators.pattern(field.pattern));
      }

      if (field.type === 'checkbox') {

        controls[field.name] = field.required
          ? new FormControl(false, Validators.requiredTrue)
          : new FormControl(false);

      } else if (field.type === 'file' || field.type === 'video') {

        controls[field.name] = new FormControl(null);

      } else if (field.type === 'dropdown' && field.multiple) {

        if (field.maxSelections) {
          validators.push(Validators.maxLength(field.maxSelections));
        }

        controls[field.name] = new FormControl([], validators);

      } else {

        controls[field.name] = new FormControl('', validators);

      }

    });

    this.formGroup = new FormGroup(controls);

    this.stepLogger.log('Dynamic form controls created successfully.', {
      controlCount: Object.keys(controls).length
    });
  }

  // Handle file selection
  onFileSelected(event: Event, field: FormField): void {

    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    this.stepLogger.log('File selection started.', {
      fieldName: field.name
    });

    // Check file extension
    const extension = '.' + file.name.split('.').pop()?.toLowerCase();

    const allowedTypes = field.acceptedFileTypes || [];

    if (!allowedTypes.map(x => x.toLowerCase()).includes(extension)) {

      this.fileErrors[field.name] = 'File type is not allowed.';
      delete this.selectedFiles[field.name];
      input.value = '';

      this.errorLogger.logError('File extension validation failed.', {
        fieldName: field.name,
        extension
      });

      return;
    }

    // Check maximum file size
    if (field.maxFileSizeMB &&
      file.size > field.maxFileSizeMB * 1024 * 1024) {

      this.fileErrors[field.name] =
        `Maximum file size is ${field.maxFileSizeMB} MB.`;

      delete this.selectedFiles[field.name];
      input.value = '';

      this.errorLogger.logError('File size validation failed.', {
        fieldName: field.name,
        maximumSizeMB: field.maxFileSizeMB
      });

      return;
    }

    this.selectedFiles[field.name] = file;
    this.fileErrors[field.name] = '';

    this.stepLogger.log('File selected and validated successfully.', {
      fieldName: field.name,
      fileSize: file.size
    });
  }

  // Submit form
  onSubmit(): void {

    if (this.isSubmitting) {
      this.stepLogger.log('Duplicate submission prevented.');
      return;
    }

    this.stepLogger.log('Form submission started.', {
      formId: this.formId
    });

    // Mark all fields as touched
    this.formGroup.markAllAsTouched();

    // Stop if Angular validation fails
    if (this.formGroup.invalid) {

      this.errorLogger.logError('Client-side form validation failed.', {
        invalidFieldCount: Object.values(this.formGroup.controls)
          .filter(control => control.invalid).length
      });

      return;
    }

    // Stop if any selected file has an error
    const hasFileErrors = Object.values(this.fileErrors)
      .some(error => error !== '');

    if (hasFileErrors) {

      this.errorLogger.logError('Form submission stopped due to file validation errors.');

      return;
    }

    const answers = this.formGroup.getRawValue();

    this.isSubmitting = true;
    this.submissionMessage = '';
    this.submissionError = '';
    this.backendErrors = {};

    // Decide whether to call JSON or multipart API
    const hasFiles = Object.keys(this.selectedFiles).length > 0;

    this.stepLogger.log('Submission API request prepared.', {
      formId: this.formId,
      includesFiles: hasFiles
    });

    const request = hasFiles
      ? this.formApi.submitFormWithFiles(
        this.formId,
        answers,
        this.selectedFiles
      )
      : this.formApi.submitForm(this.formId, answers);

    request.subscribe({

      next: (response) => {

        this.stepLogger.log('Form submission completed successfully.', {
          submissionId: response.submissionId
        });

        this.isSubmitting = false;
        this.isSubmitted = true;
        this.submissionId = response.submissionId;
        this.submissionMessage = 'Form submitted successfully!';

        this.formGroup.reset();
        this.selectedFiles = {};
        this.fileErrors = {};

      },

      error: (error: HttpErrorResponse) => {

        this.errorLogger.logError('Form submission API request failed.', {
          status: error.status,
          statusText: error.statusText
        });

        this.isSubmitting = false;

        if (error.error?.errors) {
          this.backendErrors = error.error.errors;
        } else {
          this.submissionError =
            error.error?.message || 'Unable to submit form. Please try again.';
        }
      }

    });
  }

  // Clear backend validation error when user edits a field
  clearBackendError(fieldName: string): void {
    delete this.backendErrors[fieldName];
  }

  // Allow user to submit another response
  submitAnotherResponse(): void {

    this.stepLogger.log('User started another form response.');

    this.isSubmitted = false;
    this.submissionMessage = '';
    this.submissionError = '';
    this.submissionId = '';
    this.backendErrors = {};
    this.fileErrors = {};
    this.selectedFiles = {};

    this.formGroup.reset();
  }

}
