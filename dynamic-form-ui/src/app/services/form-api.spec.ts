import { TestBed } from '@angular/core/testing';
import { FormApi } from './form-api';

describe('FormApi', () => {
  let service: FormApi;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(FormApi);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
