import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';

export interface HealthStatus {
  status: string;
}

@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);

  live() {
    return this.http.get<HealthStatus>('/api/health/live');
  }

  ready() {
    return this.http.get<HealthStatus>('/api/health/ready');
  }
}
