export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAtUtc: string; // ISO
  refreshToken: string;
  refreshTokenExpiresAtUtc: string; // ISO
}