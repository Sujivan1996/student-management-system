import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { AuthService } from '../../core/services/auth.service';

@Component({
  imports: [
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    ReactiveFormsModule,
    RouterLink,
  ],
  templateUrl: './register.page.html',
  styleUrl: './register.page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RegisterPage {
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);

  protected readonly form = this.formBuilder.nonNullable.group({
    displayName: ['', [Validators.required, Validators.maxLength(120)]],
    username: [
      '',
      [Validators.required, Validators.maxLength(128), Validators.pattern(/^[A-Za-z0-9._-]+$/)],
    ],
    password: ['', [Validators.required, Validators.minLength(12), Validators.maxLength(256)]],
  });
  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.errorMessage.set(null);
    this.isSubmitting.set(true);

    this.authService
      .register(this.form.getRawValue())
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => void this.router.navigateByUrl('/dashboard'),
        error: (response: HttpErrorResponse) =>
          this.errorMessage.set(this.registrationErrorMessage(response)),
      });
  }

  private registrationErrorMessage(response: HttpErrorResponse): string {
    if (response.status === 409) {
      return 'That username is already in use. Choose another one.';
    }

    if (response.status === 404) {
      return 'Registration is unavailable. Ensure the updated backend is running, then try again.';
    }

    if (response.status === 0) {
      return 'Cannot reach the backend. Start the API, then try again.';
    }

    return 'Registration failed. Please try again.';
  }
}
