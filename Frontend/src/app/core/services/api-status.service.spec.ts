import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { API_CONFIG } from '../config/api.config';
import { ApiStatusResponse } from '../models/api-status.model';
import { ApiStatusService } from './api-status.service';

describe('ApiStatusService', () => {
  let service: ApiStatusService;
  let httpTesting: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        ApiStatusService,
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_CONFIG, useValue: { baseUrl: '/api' } },
      ],
    });

    service = TestBed.inject(ApiStatusService);
    httpTesting = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTesting.verify();
  });

  it('requests the verified status endpoint', () => {
    let response: ApiStatusResponse | undefined;

    service.getStatus().subscribe((result) => {
      response = result;
    });

    const request = httpTesting.expectOne('/api/status');
    expect(request.request.method).toBe('GET');
    request.flush({ message: 'Student Management API is running.' });

    expect(response).toEqual({ message: 'Student Management API is running.' });
  });
});
