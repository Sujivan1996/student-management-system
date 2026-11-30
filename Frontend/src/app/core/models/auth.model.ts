export interface LoginRequest {
  readonly username: string;
  readonly password: string;
}

export interface RegisterRequest {
  readonly username: string;
  readonly displayName: string;
  readonly password: string;
}

export interface AuthenticatedUser {
  readonly username: string;
  readonly displayName: string;
  readonly roles: readonly string[];
}

export interface LoginResponse {
  readonly accessToken: string;
  readonly expiresAt: string;
  readonly user: AuthenticatedUser;
}
