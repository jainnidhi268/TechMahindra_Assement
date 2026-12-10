
import { Routes } from '@angular/router';
import { DynamicForm } from './components/dynamic-form/dynamic-form';

export const routes: Routes = [
  {
    path: 'forms/:formId',
    component: DynamicForm
  },
  {
    path: '',
    redirectTo: 'forms/employee-onboarding',
    pathMatch: 'full'
  }
];
