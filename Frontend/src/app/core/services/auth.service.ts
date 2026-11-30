import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { API_CONFIG, ApiConfig } from '../config/api.config';
import {
  AuthenticatedUser,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
} from '../models/auth.model';

const sessionStorageKey = 'student-management.auth-session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiConfig = inject<ApiConfig>(API_CONFIG);
  private readonly session = signal<LoginResponse | null>(this.readStoredSession());

  readonly currentUser = computed<AuthenticatedUser | null>(() => this.session()?.user ?? null);
  readonly isAuthenticated = computed(() => this.session() !== null);
  readonly accessToken = computed(() => this.session()?.accessToken ?? null);

  login(credentials: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiConfig.baseUrl}/auth/login`, credentials)
      .pipe(tap((response) => this.saveSession(response)));
  }

  register(details: RegisterRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiConfig.baseUrl}/auth/register`, details)
      .pipe(tap((response) => this.saveSession(response)));
  }

  logout(): void {
    this.session.set(null);
    this.removeStoredSession();
  }

  hasRole(role: string): boolean {
    return this.currentUser()?.roles.some((userRole) => userRole === role) ?? false;
  }

  private saveSession(response: LoginResponse): void {
    this.session.set(response);

    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.setItem(sessionStorageKey, JSON.stringify(response));
    }
  }

  private readStoredSession(): LoginResponse | null {
    if (typeof sessionStorage === 'undefined') {
      return null;
    }

    const storedSession = sessionStorage.getItem(sessionStorageKey);
    if (!storedSession) {
      return null;
    }

    try {
      const session = JSON.parse(storedSession) as LoginResponse;
      if (!session.accessToken || !session.user || Date.parse(session.expiresAt) <= Date.now()) {
        this.removeStoredSession();
        return null;
      }

      return session;
    } catch {
      this.removeStoredSession();
      return null;
    }
  }

  private removeStoredSession(): void {
    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.removeItem(sessionStorageKey);
    }
  }
}
