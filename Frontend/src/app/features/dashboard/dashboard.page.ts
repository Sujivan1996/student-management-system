import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { catchError, map, of, startWith } from 'rxjs';

import { ApiStatusService } from '../../core/services/api-status.service';

interface ApiConnectionState {
  readonly state: 'loading' | 'connected' | 'unavailable';
  readonly message: string;
}

@Component({
  imports: [MatCardModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './dashboard.page.html',
  styleUrl: './dashboard.page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DashboardPage {
  private readonly apiStatusService = inject(ApiStatusService);

  protected readonly apiConnection = toSignal(
    this.apiStatusService.getStatus().pipe(
      map((response): ApiConnectionState => ({ state: 'connected', message: response.message })),
      catchError(() =>
        of<ApiConnectionState>({
          state: 'unavailable',
          message:
            'The Student Management API is unavailable. Start the backend and trust its development certificate.',
        }),
      ),
      startWith<ApiConnectionState>({
        state: 'loading',
        message: 'Checking the Student Management API…',
      }),
    ),
    { initialValue: { state: 'loading', message: 'Checking the Student Management API…' } },
  );
}
