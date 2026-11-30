import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute, RouterLink } from '@angular/router';

interface FeatureUnavailableData {
  readonly title: string;
  readonly description: string;
  readonly requiredEndpoints: readonly string[];
}

@Component({
  imports: [MatButtonModule, MatCardModule, MatIconModule, RouterLink],
  templateUrl: './feature-unavailable.page.html',
  styleUrl: './feature-unavailable.page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FeatureUnavailablePage {
  private readonly route = inject(ActivatedRoute);

  protected readonly page = this.route.snapshot.data as FeatureUnavailableData;
}
