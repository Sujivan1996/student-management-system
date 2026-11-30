import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { API_CONFIG, ApiConfig } from '../config/api.config';
import { ApiStatusResponse } from '../models/api-status.model';

@Injectable({ providedIn: 'root' })
export class ApiStatusService {
  private readonly http = inject(HttpClient);
  private readonly apiConfig = inject<ApiConfig>(API_CONFIG);

  getStatus(): Observable<ApiStatusResponse> {
    return this.http.get<ApiStatusResponse>(`${this.apiConfig.baseUrl}/status`);
  }
}
